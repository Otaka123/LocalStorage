

using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts;
using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Chunk;
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Infrastructure.Settings.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Metadata.Profiles.Exif;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Image = SixLabors.ImageSharp.Image;

namespace FileStorage.Infrastructure.Service.Validation
{
    public class FileValidator : IFileValidator
    {
        private readonly FileValidationSettings _settings;
        private readonly ImageValidationSettings _imageSettings;
        private readonly IFileSignatureValidator _signatureValidator;
        private readonly IAppLogger<FileValidator> _logger;
        public long DefaultMaxFileSize { get; set; } = 100 * 1024 * 1024; // 100MB

        public FileValidator(
            IOptions<FileValidationSettings> settings,
            IOptions<ImageValidationSettings> imageValidationSettings,
            IFileSignatureValidator signatureValidator,
            IAppLogger<FileValidator> logger)
        {
            _settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
            _imageSettings = imageValidationSettings.Value?? throw new ArgumentNullException(nameof(imageValidationSettings));
            _signatureValidator = signatureValidator ?? throw new ArgumentNullException(nameof(signatureValidator));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<FileValidationResult> ValidateAsync(IFormFile file, FileTypeSystem fileType)
        {
            var result = new FileValidationResult { DetectedFileType = fileType };

            try
            {
                // 1. التحقق الأساسي من الملف
                if (file == null || file.Length == 0)
                {
                    result.IsValid = false;
                    result.ErrorMessage = "File is empty";
                    return result;
                }

                var categoryName = fileType.Category.ToString();

                // 2. التحقق من وجود التصنيف في الإعدادات
                if (!CategoryExistsInSettings(categoryName))
                {
                    result.IsValid = false;
                    result.ErrorMessage = $"Category '{categoryName}' is not configured in settings";
                    return result;
                }

                // 3. التحقق من الخصائص الأساسية
                ValidateBasicProperties(file, categoryName, result.Errors);
                if (result.Errors.Any())
                {
                    result.IsValid = false;
                    result.ErrorMessage = result.Errors.First();
                    return result;
                }

                // 4. قراءة محتوى الملف مرة واحدة فقط
                byte[] fileBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }

                // 5. التحقق من توقيع الملف
                await using (var signatureStream = new MemoryStream(fileBytes))
                {
                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!_signatureValidator.Validate(signatureStream, extension, file.ContentType))
                    {
                        result.Errors.Add($"File signature mismatch: extension '{extension}', content type '{file.ContentType}'");
                    }
                }

                // 6. التحقق من الصور إذا كان الملف صورة
                if (file.ContentType.StartsWith("image/"))
                {
                    await using var imageStream = new MemoryStream(fileBytes);
                    await ValidateImageAsync(imageStream, result.Errors, result.Message, categoryName);
                }

                result.IsValid = !result.Errors.Any();
                result.Message = result.Errors;

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating file {FileName}", file?.FileName);
                result.Errors.Add("An unexpected error occurred during file validation");
                result.IsValid = false;
                return result;
            }
        }
        /// <summary>
        /// حساب الحجم وعدد القطع الموصى بها للرفع المجزأ بناءً على حجم الملف ونوعه
        /// </summary>
        /// <param name="fileSize">حجم الملف بالبايت</param>
        /// <param name="category">تصنيف الملف</param>
        /// <returns>حجم القطعة وعدد القطع الموصى بها</returns>
        private (int ChunkSize, int ChunkCount) CalculateRecommendedChunks(long fileSize, FileCategory category)
        {
            // 1. تحديد حجم القطعة الأساسي حسب نوع الملف
            int baseChunkSize = category switch
            {
                FileCategory.Video => 10 * 1024 * 1024,       // 10MB للفيديو
                FileCategory.Material => 5 * 1024 * 1024, // 5MB للمستندات الكبيرة
                _ => 2 * 1024 * 1024                          // 2MB لباقي الأنواع
            };

            // 2. حساب عدد القطع الأولي
            int initialChunkCount = (int)Math.Ceiling((double)fileSize / baseChunkSize);

            // 3. ضبط عدد القطع ليكون ضمن الحدود المعقولة
            int adjustedChunkCount = initialChunkCount switch
            {
                < 5 => 5,               // الحد الأدنى 5 قطع
                > 500 => 500,            // الحد الأقصى 500 قطعة
                _ => initialChunkCount   // القيمة المحسوبة إذا كانت ضمن الحدود
            };

            // 4. إعادة حساب حجم القطعة بناءً على العدد المعدل
            int finalChunkSize = (int)Math.Ceiling((double)fileSize / adjustedChunkCount);

            // 5. تقريب حجم القطعة لأقرب 256KB لتحسين الأداء
            finalChunkSize = (int)Math.Ceiling(finalChunkSize / (256 * 1024.0)) * 256 * 1024;

            // 6. التأكد من أن الحجم النهائي لا يقل عن 1MB
            finalChunkSize = Math.Max(finalChunkSize, 1 * 1024 * 1024);

            return (finalChunkSize, adjustedChunkCount);
        }
        public async Task<ChunkedUploadValidationResult> ValidateChunkedUploadAsync(
    StartChunkedUploadRequest request,
    FileTypeSystem fileType)
        {
            var result = new ChunkedUploadValidationResult();

            try
            {
                // 1. التحقق من صحة المدخلات الأساسية
                if (request == null)
                {
                    result.IsValid = false;
                    result.ErrorMessage = "Request cannot be null";
                    return result;
                }

                if (string.IsNullOrWhiteSpace(request.FileName))
                {
                    result.IsValid = false;
                    result.ErrorMessage = "File name is required";
                    return result;
                }

                // 2. التحقق من نوع الملف
                var extension = Path.GetExtension(request.FileName)?.ToLowerInvariant();
                if (string.IsNullOrEmpty(extension))
                {
                    result.IsValid = false;
                    result.ErrorMessage = "File extension is required";
                    return result;
                }

                if (!IsSupportedType(extension, request.Category))
                {
                    result.IsValid = false;
                    result.ErrorMessage = $"File type '{extension}' is not allowed for category '{request.Category}'";
                    return result;
                }

                // 3. التحقق من حجم الملف
                var maxSize = GetMaxFileSizeForCategory(request.Category);
                if (request.TotalFileSize > maxSize)
                {
                    result.IsValid = false;
                    result.ErrorMessage = $"File size exceeds maximum allowed size of {FormatFileSize(maxSize)}";
                    return result;
                }

                // 4. حساب القطع الموصى بها
                var recommendedChunks = CalculateRecommendedChunks(request.TotalFileSize, request.Category);
                result.RecommendedChunkSize = recommendedChunks.ChunkSize;
                result.RecommendedChunkCount = recommendedChunks.ChunkCount;
                result.ValidationData["RecommendedChunkSizeKB"] = recommendedChunks.ChunkSize / 1024;

                // 5. التحقق من عدد القطع
                if (request.totalChunks > recommendedChunks.ChunkCount * 3)
                {
                    result.ValidationData["Warning"] = "Too many chunks for this file size may affect performance";
                    _logger.LogWarning("Too many chunks for file size. File: {FileName}, Size: {Size}, Chunks: {Chunks}",
                        request.FileName, request.TotalFileSize, request.totalChunks);
                }

                // 6. التحقق من أنواع الملفات الخاصة بالرفع المجزأ
                if (fileType.RequiresChunkedValidation)
                {
                    var chunkValidation = await ValidateFileForChunkedUpload(request, fileType);
                    if (!chunkValidation.IsValid)
                    {
                        return chunkValidation;
                    }
                }

                result.IsValid = true;
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating chunked upload for {FileName}", request?.FileName);
                result.IsValid = false;
                result.ErrorMessage = "An error occurred during chunked upload validation";
                return result;
            }
        }
        private bool CategoryExistsInSettings(string categoryName)
        {
            // التحقق من وجود التصنيف في جميع القواميس المطلوبة
            return _settings.MaxFileSizes.ContainsKey(categoryName) &&
                   _settings.AllowedExtensions.ContainsKey(categoryName) &&
                   _settings.AllowedMimeTypes.ContainsKey(categoryName) &&
                   (_imageSettings.PerCategory.ContainsKey(categoryName) || _imageSettings.Default != null);
        }

        private void ValidateBasicProperties(IFormFile file, string categoryName, List<string> errors)
        {
            // التحقق من حجم الملف
            if (_settings.MaxFileSizes.TryGetValue(categoryName, out var maxSize) && file.Length > maxSize)
            {
                errors.Add($"File size exceeds maximum allowed size of {maxSize / (1024 * 1024)}MB");
            }

            // التحقق من امتداد الملف
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (_settings.AllowedExtensions.TryGetValue(categoryName, out var allowedExts) &&
                !allowedExts.Contains(extension, StringComparer.OrdinalIgnoreCase))
            {
                errors.Add($"File extension '{extension}' is not allowed for category '{categoryName}'");
            }

            // التحقق من نوع MIME
            if (_settings.AllowedMimeTypes.TryGetValue(categoryName, out var allowedMimes) &&
                !allowedMimes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
            {
                errors.Add($"Content type '{file.ContentType}' is not allowed for category '{categoryName}'");
            }
        }

        private async Task ValidateImageAsync(
            Stream imageStream,
            List<string> errors,
            List<string> messages,
            string category)
        {
            try
            {
                imageStream.Position = 0;

                using var image = await Image.LoadAsync(imageStream);
                var imgSettings = _imageSettings.PerCategory.TryGetValue(category, out var specificSettings)
                    ? specificSettings
                    : _imageSettings.Default;

                imgSettings.AllowedColorSpaces ??= new List<string>();

                // التحقق من الأبعاد
                var resizeNeeded = image.Width > imgSettings.MaxWidth || image.Height > imgSettings.MaxHeight;
                var aspectRatio = (double)image.Width / image.Height;

                if (resizeNeeded)
                {
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Mode = ResizeMode.Max,
                        Size = new Size(imgSettings.MaxWidth, imgSettings.MaxHeight)
                    }));

                    messages.Add($"Image resized to fit within {imgSettings.MaxWidth}x{imgSettings.MaxHeight}.");
                }

                if (aspectRatio < imgSettings.MinAspectRatio || aspectRatio > imgSettings.MaxAspectRatio)
                {
                    errors.Add($"Image aspect ratio must be between {imgSettings.MinAspectRatio} and {imgSettings.MaxAspectRatio}");
                }

                // التحقق من مساحة اللون
                if (image.Metadata.ExifProfile?.TryGetValue(ExifTag.ColorSpace, out var colorSpaceValue) == true)
                {
                    var colorSpace = colorSpaceValue.ToString();
                    if( string.IsNullOrEmpty(colorSpace))
                     {
                        errors.Add($"Color space '{colorSpace}' is not Exist");

                    }
                    else
                    {
                        if (!imgSettings.AllowedColorSpaces.Contains(colorSpace))
                        {
                            errors.Add($"Color space '{colorSpace}' is not allowed");
                        }
                    }
                  
                }

                // إعادة تعيين الـ stream بعد التصغير/الضغط
                imageStream.SetLength(0);
                imageStream.Position = 0;

                // ضغط الصورة بجودة أقل لتقليل الحجم
                var encoder = new JpegEncoder { Quality = 75 };
                await image.SaveAsJpegAsync(imageStream, encoder);
                imageStream.Position = 0;
            }
            catch (UnknownImageFormatException)
            {
                errors.Add("Unsupported image format");
            }
            catch (Exception ex)
            {
                errors.Add($"Image validation failed: {ex.Message}");
            }
        }
        //private async Task ValidateImageAsync(
        //    Stream imageStream,
        //    List<string> errors,
        //    List<string> messages,
        //    string category)
        //{
        //    try
        //    {
        //        imageStream.Position = 0;

        //        using var image = await Image.LoadAsync(imageStream);
        //        var imgSettings = GetImageSettings(category);

        //        // التحقق من الأبعاد
        //        var resizeNeeded = image.Width > imgSettings.MaxWidth || image.Height > imgSettings.MaxHeight;
        //        var aspectRatio = (double)image.Width / image.Height;

        //        if (resizeNeeded)
        //        {
        //            image.Mutate(x => x.Resize(new ResizeOptions
        //            {
        //                Mode = ResizeMode.Max,
        //                Size = new Size(imgSettings.MaxWidth, imgSettings.MaxHeight)
        //            }));

        //            messages.Add($"Image resized to fit within {imgSettings.MaxWidth}x{imgSettings.MaxHeight}.");
        //        }

        //        if (aspectRatio < imgSettings.MinAspectRatio || aspectRatio > imgSettings.MaxAspectRatio)
        //        {
        //            errors.Add($"Image aspect ratio must be between {imgSettings.MinAspectRatio} and {imgSettings.MaxAspectRatio}");
        //        }

        //        // التحقق من مساحة اللون
        //        if (image.Metadata.ExifProfile?.TryGetValue(ExifTag.ColorSpace, out var colorSpaceValue) == true)
        //        {
        //            var colorSpace = colorSpaceValue.ToString();
        //            if (!imgSettings.AllowedColorSpaces.Contains(colorSpace))
        //            {
        //                errors.Add($"Color space '{colorSpace}' is not allowed");
        //            }
        //        }

        //        // إعادة تعيين الـ stream بعد التصغير/الضغط
        //        imageStream.SetLength(0);
        //        imageStream.Position = 0;

        //        // ضغط الصورة بجودة أقل لتقليل الحجم
        //        var encoder = new JpegEncoder { Quality = 75 };
        //        await image.SaveAsJpegAsync(imageStream, encoder);
        //        imageStream.Position = 0;
        //    }
        //    catch (UnknownImageFormatException)
        //    {
        //        errors.Add("Unsupported image format");
        //    }
        //    catch (Exception ex)
        //    {
        //        errors.Add($"Image validation failed: {ex.Message}");
        //    }
        //}

        //private ImageSettings GetImageSettings(string category)
        //{
        //    if (_imageSettings.PerCategory.TryGetValue(category, out var specificSettings))
        //    {
        //        return specificSettings;
        //    }

        //    if (_imageSettings.Default == null)
        //    {
        //        throw new InvalidOperationException($"No image settings found for category '{category}' and no default settings configured");
        //    }

        //    return _imageSettings.Default;
        //}

        public bool IsSupportedType(FileTypeSystem fileType)
        {
            if (fileType == null)
            {
                _logger.LogWarning("File type object is null");
                return false;
            }

            try
            {
                var extension = NormalizeExtension(fileType.PrimaryMimeType);
                var mimeType = fileType.MediaType.Name.ToLowerInvariant();
                var category = fileType.Category.ToString();

                _logger.LogDebug("Validating: Category={Category}, Ext={Extension}, Mime={MimeType}",
                              category, extension, mimeType);

                // 1. التحقق من وجود التصنيف في الإعدادات
                if (!CategoryExistsInSettings(category))
                {
                    _logger.LogWarning("Category '{Category}' not configured in settings", category);
                    return false;
                }

                // 2. التحقق من دعم الامتداد
                var isExtensionValid = IsExtensionSupported(extension, category);

                // 3. معالجة المرادفات (مثل jpeg -> jpg)
                if (!isExtensionValid && extension == "jpeg")
                {
                    isExtensionValid = _settings.AllowedExtensions[category]
                        .Contains(".jpg", StringComparer.OrdinalIgnoreCase);
                }

                // 4. التحقق من دعم نوع MIME
                var isMimeTypeValid = IsMimeTypeSupported(mimeType, category);

                _logger.LogDebug("Validation result: Ext={ExtensionValid}, Mime={MimeTypeValid}",
                              isExtensionValid, isMimeTypeValid);

                return isExtensionValid && isMimeTypeValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during file type validation");
                return false;
            }
        }

        private bool IsExtensionSupported(string extension, string category)
        {
            var normalizedExt = EnsureDotPrefix(extension.ToLowerInvariant());
            return _settings.AllowedExtensions[category]
                .Contains(normalizedExt, StringComparer.OrdinalIgnoreCase);
        }

        private bool IsMimeTypeSupported(string mimeType, string category)
        {
            return _settings.AllowedMimeTypes[category]
                .Contains(mimeType, StringComparer.OrdinalIgnoreCase);
        }

        public bool IsSupportedType(string fileExtension)
        {
            var extension = NormalizeExtension(fileExtension);
            if (string.IsNullOrEmpty(extension))
                return false;

            return _settings.AllowedExtensions.Values
                .Any(extensions => extensions.Contains(EnsureDotPrefix(extension), StringComparer.OrdinalIgnoreCase));
        }

        public bool IsSupportedType(string fileExtension, FileCategory category)
        {
            var extension = NormalizeExtension(fileExtension);
            if (string.IsNullOrEmpty(extension))
                return false;

            var categoryName = category.ToString();
            if (!_settings.AllowedExtensions.TryGetValue(categoryName, out var allowedExtensions))
                return false;

            return allowedExtensions.Contains(EnsureDotPrefix(extension), StringComparer.OrdinalIgnoreCase);
        }

        private string NormalizeExtension(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // معالجة أنواع MIME (مثل "image/jpeg" -> "jpeg")
            if (input.Contains('/'))
                return input.Split('/').Last().ToLowerInvariant();

            // معالجة امتدادات الملفات (مع أو بدون نقطة)
            return Path.GetExtension(input)
                ?.TrimStart('.')
                ?.ToLowerInvariant() ?? input.ToLowerInvariant();
        }

        private string EnsureDotPrefix(string extension)
        {
            return extension.StartsWith(".") ? extension : $".{extension}";
     
        }
      

        private (int ChunkSize, int ChunkCount) CalculateRecommendedChunks(long fileSize)
        {
            // 5MB لكل قطعة كحجم مثالي (قابل للتعديل في الإعدادات)
            const int idealChunkSize = 5 * 1024 * 1024; // 5MB
            var chunkCount = (int)Math.Ceiling((double)fileSize / idealChunkSize);

            // التأكد من أن عدد القطع لا يقل عن 1 ولا يزيد عن 1000
            chunkCount = Math.Clamp(chunkCount, 1, 1000);

            // حساب حجم القطعة الفعلي
            var actualChunkSize = (int)Math.Ceiling((double)fileSize / chunkCount);

            return (actualChunkSize, chunkCount);
        }

        private async Task<ChunkedUploadValidationResult> ValidateFileForChunkedUpload(
            StartChunkedUploadRequest request,
            FileTypeSystem fileType)
        {
            var result = new ChunkedUploadValidationResult();

            // هنا يمكن إضافة تحققات خاصة بالرفع المجزأ
            // مثل التحقق من أن نوع الملف يدعم الرفع المجزأ

            if (fileType.Category == FileCategory.Video && request.TotalFileSize > 100 * 1024 * 1024) // 100MB
            {
                result.ValidationData["Recommendation"] = "Consider using video streaming instead of chunked upload";
            }

            result.IsValid = true;
            return  result;
        }

        private long GetMaxFileSizeForCategory(FileCategory category)
        {
            var categoryName = category.ToString();
            return _settings.MaxFileSizes.TryGetValue(categoryName, out var size)
                ? size
                : DefaultMaxFileSize;
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            var order = 0;
            double len = bytes;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}