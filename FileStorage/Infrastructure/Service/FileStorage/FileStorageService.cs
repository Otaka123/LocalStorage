using Common.Application.Contracts.interfaces;
using FileStorage.Application.Common.Class;
using FileStorage.Application.Common.Extensions;
using FileStorage.Application.Contracts;
using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Contracts.Extensions;
using FileStorage.Application.Contracts.Interfaces;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Domain;
using FileStorage.Infrastructure.Persistence;
using FileStorage.Infrastructure.Service.Helper;
using FileStorage.Infrastructure.Settings.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using static System.Net.WebRequestMethods;

namespace FileStorage.Infrastructure.Service.FileStorage
{
    public class FileStorageService : IFileStorageService
    {
        private readonly FileStorageSettings _settings;
        //private readonly IFileMetadataExtractor _metadataExtractor;
        private readonly IFileSecurityScanner _securityScanner;
        private readonly IAppLogger<FileStorageService> _logger;
        private readonly IStoredFileRepository _repository;
        private readonly IFileSignatureValidator _fileSignatureValidator;
        //private readonly FileDbContext _dbContext;
        public FileStorageService(
            FileDbContext dbContext,
            IFileSignatureValidator fileSignatureValidator,
            IOptions<FileStorageSettings> settings,
            IFileMetadataExtractor metadataExtractor,
            IFileSecurityScanner securityScanner,
            IAppLogger<FileStorageService> logger,
            IStoredFileRepository repository)
        {
            //_dbContext=dbContext;
            _fileSignatureValidator = fileSignatureValidator ?? throw new ArgumentNullException(nameof(fileSignatureValidator));
            _settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
            //_metadataExtractor = metadataExtractor ?? throw new ArgumentNullException(nameof(metadataExtractor));
            _securityScanner = securityScanner ?? throw new ArgumentNullException(nameof(securityScanner));
            _logger = logger;
            _repository = repository;
        }
        public string GenerateSafeFileName(string originalFileName)
        {
            var extension = Path.GetExtension(originalFileName);
            return $"{Guid.NewGuid()}{extension}";
        }

        //    public async Task<RequestResponse<FileUpdateResult>> UpdateFileAsync(
        //string fileId,
        //Stream newFileStream,
        //string newFileName,
        //Dictionary<string, object>? metadata = null)
        //    {
        //        try
        //        {
        //            // 1. التحقق من وجود الملف
        //            var existingFile = await _repository.GetByFileIdAsync(fileId);
        //            if (existingFile == null)
        //                return RequestResponse<FileUpdateResult>.NotFound("File not found");

        //            if (newFileStream == null || !newFileStream.CanRead || newFileStream.Length == 0)
        //                return RequestResponse<FileUpdateResult>.BadRequest("New file content is required");

        //            if (newFileStream.Length > _settings.MaxFileSize)
        //                return RequestResponse<FileUpdateResult>.BadRequest($"File size exceeds maximum limit of {_settings.MaxFileSize} bytes");

        //            if (string.IsNullOrWhiteSpace(newFileName))
        //                return RequestResponse<FileUpdateResult>.BadRequest("New file name is required");

        //            // 2. الامتداد القديم من اسم الملف المحفوظ
        //            var oldExtension = Path.GetExtension(existingFile.SafeFileName);
        //            if (string.IsNullOrWhiteSpace(oldExtension))
        //                return RequestResponse<FileUpdateResult>.Fail("Cannot determine old file extension");

        //            // 3. محاولة اكتشاف الامتداد الجديد من التوقيع
        //            if (newFileStream.CanSeek)
        //                newFileStream.Position = 0;

        //            var newExtension = _fileSignatureValidator.DetectExtension(newFileStream);
        //            if (string.IsNullOrWhiteSpace(newExtension))
        //                return RequestResponse<FileUpdateResult>.Fail("Unable to detect file type from new file");

        //            // 4. التأكد من تطابق الامتداد
        //            if (!string.Equals(newExtension, oldExtension, StringComparison.OrdinalIgnoreCase))
        //                return RequestResponse<FileUpdateResult>.Fail($"File type mismatch. Expected {oldExtension}, but detected {newExtension}");

        //            // 5. فحص أمان الملف الجديد
        //            if (newFileStream.CanSeek)
        //                newFileStream.Position = 0;

        //            await _securityScanner.ScanAsync(newFileStream);

        //            // 6. إنشاء اسم ومسار جديد للملف
        //            var safeFileName = FileHelpers.GenerateSafeFileName(newFileName, fileId);
        //            var newFullPath = FileHelpers.BuildFinalPath(
        //                _settings.RootPath,
        //                fileId,
        //                safeFileName);


        //            // 7. حفظ الملف الجديد
        //            if (newFileStream.CanSeek)
        //                newFileStream.Position = 0;

        //            await SaveFileWithRetryAsync(newFileStream, newFullPath);

        //            // 8. دمج الميتاداتا
        //            //var mergedMetadata = MergeMetadata(existingFile.Metadata, metadata);
        //            //mergedMetadata["LastModified"] = DateTime.UtcNow;

        //            // 9. تحديث خصائص الكيان
        //                existingFile.UpdateBasicInfo(
        //                 newOriginalFileName: newFileName,
        //                 null,
        //                   newFileSize: newFileStream.Length,
        //                 modifiedBy: "System" // أو اسم المستخدم الحالي إن توفر
        //             );

        //            bool updated = await _repository.UpdateAsync(existingFile);
        //            if (!updated)
        //            {
        //                _logger.LogError("Failed to update file metadata for {FileId}", fileId);
        //                return RequestResponse<FileUpdateResult>.Fail("Failed to update file record");
        //            }

        //            // 10. حذف الملف القديم إذا تغيّر المسار
        //            var oldFullPath = GetFullPath(existingFile.);
        //            if (!string.Equals(oldFullPath, newFullPath, StringComparison.OrdinalIgnoreCase))
        //                CleanupFailedUpload(oldFullPath);

        //            // 11. إرجاع النتيجة
        //            return RequestResponse<FileUpdateResult>.Success(new FileUpdateResult
        //            {
        //                FileId = fileId,
        //                OriginalFileName = newFileName,
        //                StoredFileName = existingFile.SafeFileName,
        //                FilePath = newRelativePath,
        //                ContentType = existingFile.ContentType,
        //                FileSize = newFileStream.Length,
        //                //Metadata = mergedMetadata
        //            });
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError(ex, "Error updating file {FileId}", fileId);
        //            return RequestResponse<FileUpdateResult>.InternalServerError("Failed to update file");
        //        }
        //    }
        public async Task<RequestResponse<FileUpdateResult>> UpdateFileAsync(
        Guid fileId,
        Stream newFileStream,
        string newFileName
      )
        {
            try
            {
                // 1. تحقق من الكيان
                var existingFile = await _repository.GetByFileIdAsync(fileId);
                if (existingFile == null)
                    return RequestResponse<FileUpdateResult>.NotFound("File not found");

                if (newFileStream == null || !newFileStream.CanRead || newFileStream.Length == 0)
                    return RequestResponse<FileUpdateResult>.BadRequest("New file content is required");

                if (newFileStream.Length > _settings.MaxFileSize)
                    return RequestResponse<FileUpdateResult>.BadRequest($"File size exceeds maximum limit of {_settings.MaxFileSize} bytes");

                if (string.IsNullOrWhiteSpace(newFileName))
                    return RequestResponse<FileUpdateResult>.BadRequest("New file name is required");

                // 2. استخراج الامتداد القديم
                var oldExtension = Path.GetExtension(existingFile.SafeFileName);
                if (string.IsNullOrWhiteSpace(oldExtension))
                    return RequestResponse<FileUpdateResult>.Fail("Cannot determine old file extension");

                // 3. اكتشاف الامتداد الجديد
                ResetStream(newFileStream);
                var newExtension = _fileSignatureValidator.DetectExtension(newFileStream);
                if (string.IsNullOrWhiteSpace(newExtension))
                    return RequestResponse<FileUpdateResult>.Fail("Unable to detect file type from new file");

                // 4. التأكد من تطابق الامتداد
                if (!string.Equals(newExtension, oldExtension, StringComparison.OrdinalIgnoreCase))
                    return RequestResponse<FileUpdateResult>.Fail($"File type mismatch. Expected {oldExtension}, but detected {newExtension}");

                // 5. فحص الأمان
                ResetStream(newFileStream);
                await _securityScanner.ScanAsync(newFileStream);

                // 6. إنشاء اسم ومسار جديد
                var safeFileName = FileHelpers.GenerateSafeFileName(newFileName);
                var newFullPath = FileHelpers.BuildFinalPath(_settings.RootPath, existingFile.FolderId, existingFile.Category, existingFile.FileId.ToString(), safeFileName);
                //var newRelativePath = FileHelpers.BuildRelativePath(fileId, safeFileName);

                // 7. حفظ الملف الجديد
                ResetStream(newFileStream);
                await SaveFileWithRetryAsync(newFileStream, newFullPath);

                // 8. دمج الميتاداتا (اختياري)
                // var mergedMetadata = MergeMetadata(existingFile.Metadata, metadata);
                // mergedMetadata["LastModified"] = DateTime.UtcNow;

                // 9. تحديث بيانات الكيان
                var oldFullPath = FileHelpers.BuildFinalPath(_settings.RootPath, existingFile.FolderId, existingFile.Category, existingFile.FileId.ToString(), existingFile.SafeFileName);
                ResetStream(newFileStream);
                var type = _fileSignatureValidator.DetectFileType(newFileStream);
                if(type == null)
                    return RequestResponse<FileUpdateResult>.Fail("Failed to detect file type from new file stream");
                existingFile.UpdateBasicInfo(
                    newOriginalFileName: newFileName,
                    newContentType: type.MimeType,
                    newFileSize: type.FileSize,
                    modifiedBy: "System" // يمكنك تغييره للمستخدم الحالي إن توفر
                );

                // existingFile.Metadata = mergedMetadata;

                var updated = await _repository.UpdateAsync(existingFile);
                if (!updated)
                {
                    _logger.LogError("Failed to update file metadata for {FileId}", fileId);
                    return RequestResponse<FileUpdateResult>.Fail("Failed to update file record");
                }

                // 10. حذف الملف القديم إذا تغيّر المسار
                if (!string.Equals(oldFullPath, newFullPath, StringComparison.OrdinalIgnoreCase))
                    CleanupFailedUpload(oldFullPath);
            
                // 11. إرجاع النتيجة
                return RequestResponse<FileUpdateResult>.Success(new FileUpdateResult
                {
                    FileId = fileId.ToString(),
                    OriginalFileName = newFileName,
                    StoredFileName = safeFileName,
                    FilePath = newFullPath,
                    ContentType = existingFile.ContentType,
                    FileSize = newFileStream.Length,
                    // Metadata = mergedMetadata
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating file {FileId}", fileId);
                return RequestResponse<FileUpdateResult>.InternalServerError("Failed to update file");
            }
        }

        private void ResetStream(Stream stream)
        {
            if (stream.CanSeek)
                stream.Position = 0;
        }

        //    public async Task<RequestResponse<bool>> UpdateMetadataAsync(
        //string fileId,
        //Dictionary<string, string> metadata,
        //CancellationToken cancellationToken = default)
        //    {
        //        try
        //        {
        //            // Validate inputs
        //            if (string.IsNullOrWhiteSpace(fileId))
        //                return RequestResponse<bool>.BadRequest("File ID is required");

        //            if (metadata == null || !metadata.Any())
        //                return RequestResponse<bool>.BadRequest("Metadata cannot be empty");

        //            // Get the video file
        //            var videoFile = await _dbContext.VideoFiles
        //                .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

        //            if (videoFile == null)
        //                return RequestResponse<bool>.NotFound("Video file not found");

        //            // Validate metadata keys (example validation)
        //            var invalidKeys = metadata.Keys
        //                .Where(k => k.Length > 50 || string.IsNullOrWhiteSpace(k))
        //                .ToList();

        //            if (invalidKeys.Any())
        //            {
        //                return RequestResponse<bool>.BadRequest(
        //                    $"Invalid metadata keys: {string.Join(", ", invalidKeys)}");
        //            }

        //            // Update or add metadata
        //            foreach (var item in metadata)
        //            {
        //                var existingMeta = await _dbContext.FileMetadata
        //                    .FirstOrDefaultAsync(m =>
        //                        m.FileId == fileId &&
        //                        m.Key == item.Key,
        //                        cancellationToken);

        //                if (existingMeta != null)
        //                {
        //                    existingMeta.Value = item.Value;
        //                    existingMeta.UpdatedAt = DateTime.UtcNow;
        //                }
        //                else
        //                {
        //                    await _dbContext.FileMetadata.AddAsync(new FileMetadata
        //                    {
        //                        MetadataId = Guid.NewGuid().ToString("N"),
        //                        FileId = fileId,
        //                        Key = item.Key,
        //                        Value = item.Value,
        //                        CreatedAt = DateTime.UtcNow,
        //                        UpdatedAt = DateTime.UtcNow
        //                    }, cancellationToken);
        //                }
        //            }

        //            // Update file modification time
        //            videoFile.UpdatedAt = DateTime.UtcNow;
        //            await _dbContext.SaveChangesAsync(cancellationToken);

        //            return RequestResponse<bool>.Success(true, "Metadata updated successfully");
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError(ex, "Error updating metadata for file {FileId}", fileId);
        //            return RequestResponse<bool>.InternalServerError("Failed to update metadata");
        //        }
        //    }

        //public async Task<RequestResponse<bool>> UpdateMetadataAsync(string fileId, Dictionary<string, object> metadata, string updateBy)
        //{
        //    try
        //    {
        //        // 1. التحقق من وجود الملف
        //        var existingFile = await _repository.GetByFileIdAsync(fileId);
        //        if (existingFile is null)
        //            return RequestResponse<bool>.NotFound("File not found.");

        //        // 2. دمج البيانات الوصفية الحالية مع الجديدة
        //        var updatedMetadata = MergeMetadata(metadata, existingFile.Metadata);
        //        updatedMetadata["LastModified"] = DateTime.UtcNow;

        //        // 3. تحديث الملف
        //        existingFile.UpdateMetadata(updatedMetadata.Keys.ToString(), updatedMetadata.Values, updateBy);

        //        bool updateSuccess = await _repository.UpdateAsync(existingFile);
        //        if (!updateSuccess)
        //        {
        //            _logger.LogError("Failed to update metadata for file {FileId}", fileId);
        //            return RequestResponse<bool>.Fail("Failed to update file metadata.");
        //        }

        //        return RequestResponse<bool>.Success(true);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error updating metadata for file {FileId}", fileId);
        //        return RequestResponse<bool>.InternalServerError("An error occurred while updating metadata.");
        //    }
        //}

        //   public async Task<FileUploadResult> UploadAsync(
        //Stream fileStream,
        //string fileName,
        //string contentType,
        //string relativePath,
        //FileCategory Category,
        //Dictionary<string, object>? metadata = null)
        //   {
        //       // 1. التحقق من المدخلات
        //       ValidateInputs(fileStream, fileName, contentType);

        //       // 2. إنشاء مسار التخزين
        //       var fullPath = GetFullPath(relativePath);

        //       // 3. فحص أمان الملف
        //       await _securityScanner.ScanAsync(fileStream);

        //       // 4. حفظ الملف
        //       await SaveFileAsync(fileStream, fullPath);

        //       // 5. استخراج البيانات الوصفية
        //       var extractedMetadata = await _metadataExtractor.ExtractAsync(fullPath, contentType);
        //       var mergedMetadata = MergeMetadata(metadata, extractedMetadata);

        //       // 6. تجهيز القيم الإضافية المطلوبة
        //       var safeFileName = Path.GetFileName(relativePath); // مثل ad0a4903.jpg
        //       var fileType = new FileTypeSystem(Path.GetExtension(fileName), contentType);
        //       var fileSize = new FileInfo(fullPath).Length;
        //       var fileId = Guid.NewGuid().ToString(); // توليد FileId

        //       // 7. إنشاء نتيجة رفع مبدئية (فقط لتوفير FileId)
        //       var uploadResult = new FileUploadResult
        //       {
        //           FileId = fileId
        //       };
        //       var storedFile = new StoredFile
        //       {
        //           FileId = fileId,
        //           OriginalFileName = fileName,
        //           StoredFileName = safeFileName,
        //           FilePath = relativePath,
        //           ContentType = contentType,
        //           FileSize = fileSize,
        //           UploadDate = DateTime.UtcNow,
        //           Category = Category,
        //           MediaType = fileType.MediaType.Name,
        //           IsPreviewable = fileType.Category.IsPreviewable(),
        //           Metadata = mergedMetadata
        //       };

        //     bool issuccess=  await _repository.AddAsync(storedFile);
        //       if (!issuccess)
        //       {
        //           _logger.LogError("Failed to save file metadata for {FileName}", fileName);
        //       }
        //       // 8. إنشاء النتيجة النهائية
        //       return CreateUploadResult(
        //           uploadResult: uploadResult,
        //           originalFileName: fileName,
        //           safeFileName: safeFileName,
        //           relativePath: relativePath,
        //           contentType: contentType,
        //           fileSize: fileSize,
        //           category: Category, // مرر التصنيف المناسب هنا
        //           metadata: mergedMetadata,
        //           fileType: fileType
        //       );
        //   }

        //return CreateUploadResult(fileName, contentType, relativePath, fullPath, fileStream.Length, mergedMetadata);
        public async Task<FileUploadResult> UploadAsync(
    Stream fileStream,
    string FileName,
    FileCategory category,
    Guid FolderId
    )
        {
            // التحقق من صحة المدخلات الأساسية
            if (fileStream == null)
                throw new ArgumentNullException(nameof(fileStream), "File stream cannot be null");
            if (FolderId == Guid.Empty)
                throw new ArgumentNullException(nameof(FolderId), "File Id cannot be Empty");

            if (string.IsNullOrWhiteSpace(FileName))
                throw new ArgumentException("File name cannot be empty", nameof(FileName));


            //if (string.IsNullOrWhiteSpace(relativePath))
            //    throw new ArgumentException("Relative path cannot be empty", nameof(relativePath));
            if (fileStream.Length == 0)
                throw new InvalidOperationException("File stream is empty");

            string fullPath = string.Empty;
            StoredFile? storedFile = null;

            try
            {
                ResetStream(fileStream);
                 var type = _fileSignatureValidator.DetectFileType(fileStream);
                if (type == null)
                    throw new DataException("Failed to Get file Type");

                if (string.IsNullOrWhiteSpace(type.Extension))
                    throw new InvalidOperationException("File must have an extension");

                // 2. إنشاء مسار التخزين

                // 3. فحص أمان الملف (مع التعامل مع الوقت الزائد)
                using var scanTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                await _securityScanner.ScanAsync(fileStream);

                //// 4. حفظ الملف مع التحقق من تكرار الكتابة


                ResetStream(fileStream);


                // 6. إنشاء كائن الملف المخزن
                var safeFileName = pathBuilder.GenerateSafeFileName(FileName);
               

               storedFile = new StoredFile(FolderId, FileName, type.MimeType, type.FileSize, safeFileName, type.Extension, category);






                // 7. حفظ البيانات في قاعدة البيانات مع التعامل مع التكرار
                bool isSaved = await _repository.AddAsync(storedFile);
                if (!isSaved)
                    throw new DataException("Failed to save file metadata after multiple retries");

                fullPath = pathBuilder.BuildFinalPath(_settings.RootPath, FolderId, category, storedFile.FileId.ToString(), safeFileName);
                if (System.IO.File.Exists(fullPath))
                    throw new InvalidOperationException($"File already exists at path: {fullPath}");

                await SaveFileWithRetryAsync(fileStream, fullPath);
                // 8. تسجيل نجاح العملية
                _logger.LogInformation("File {FileName} uploaded successfully with ID {FileId}", storedFile.OriginalFileName, storedFile.FileId);

                // 9. إرجاع النتيجة
                return CreateUploadResult(
                    uploadResult: new FileUploadResult { FileId = storedFile.FileId.ToString() },
                    originalFileName: storedFile.OriginalFileName,
                    safeFileName: safeFileName,
                    relativePath: fullPath,
                    contentType: storedFile.ContentType,
                    fileSize: storedFile.FileSize,
                    category: storedFile.Category,
                    fileType: new(storedFile.Extension)
                );
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogError(ex, "File scanning or metadata extraction timed out for {FileName}", FileName);
                CleanupFailedUpload(fullPath);
                throw new TimeoutException("File processing timed out", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Access denied when saving file {FileName}", FileName);
                CleanupFailedUpload(fullPath);
                throw new InvalidOperationException("Access denied while saving file", ex);
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "IO error occurred while processing file {FileName}", FileName);
                CleanupFailedUpload(fullPath);
                throw new InvalidOperationException("File storage error occurred", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error uploading file {FileName}", FileName);
                CleanupFailedUpload(fullPath);

                if (storedFile is not null)
                {
                    try { await _repository.DeleteAsync(storedFile.FileId); }
                    catch { /* تجاهل أخطاء الحذف */ }
                }

                throw;
            }
        }

        // ===== الدوال المساعدة =====

        private void EnsureDirectoryExists(string fullPath)
        {
            var directory = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        private async Task SaveFileWithRetryAsync(Stream fileStream, string fullPath, int maxRetries = 3)
        {
            int attempt = 0;
            while (true)
            {
                try
                {
                    fileStream.Position = 0; // إعادة تعيين الموضع للقراءة من البداية
                    using var file = System.IO.File.Create(fullPath);
                    await fileStream.CopyToAsync(file);
                    return;
                }
                catch (IOException) when (attempt < maxRetries)
                {
                    attempt++;
                    await Task.Delay(100 * attempt); // تأخير متزايد
                }
            }
        }

        private void CleanupFailedUpload(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
            {
                try { System.IO.File.Delete(filePath); }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to cleanup file after failed upload: {FilePath}", filePath);
                }
            }
        }
        public async Task<FileInfoDto> GetFileInfoAsync(string relativePath)
        {

            if (!System.IO.File.Exists(relativePath))
                throw new FileNotFoundException("File not found", relativePath);

            var fileInfo = new FileInfo(relativePath);

            return new FileInfoDto
            {
                FileId = Path.GetFileNameWithoutExtension(relativePath),
                OriginalFileName = Path.GetFileName(relativePath),
                StoredFileName = Path.GetFileName(relativePath),
                RelativePath = relativePath,
                ContentType = GetContentType(relativePath),
                FileSizeInBytes = fileInfo.Length,
                CreatedAt = fileInfo.CreationTimeUtc,
                LastModified = fileInfo.LastWriteTimeUtc,
                DownloadUrl = GenerateFileUrl(relativePath),
                Status = FileStatus.Processed
            };
        }



        public async Task<Stream> GetFileStreamAsync(string relativePath)
        {
            var fullPath = Path.Combine(_settings.RootPath, relativePath);
            return System.IO.File.OpenRead(fullPath);
        }

               public async Task<string> GeneratePreSignedUrlAsync(
    string relativePath,
    DateTime expiration,
    string contentType
   )
        {
            // 1. إنشاء رابط موقّع بنفس طريقة الدالة القديمة
            var signature = GenerateSignature(relativePath, expiration.Ticks);

            // 2. بناء الرابط الأساسي
            var url = new StringBuilder()
                .Append($"{_settings.BaseUrl.TrimEnd('/')}/{relativePath.Replace("\\", "/")}")
                .Append($"?expiry={expiration.Ticks}")
                .Append($"&signature={Uri.EscapeDataString(signature)}")
                .Append($"&contentType={Uri.EscapeDataString(contentType ?? "")}");

            // 3. إضافة Metadata كمعلمات query
            //foreach (var meta in additionalMetadata)
            //{
            //    url.Append($"&meta_{Uri.EscapeDataString(meta.Key)}={Uri.EscapeDataString(meta.Value)}");
            //}

            // 4. التحقق من صلاحية التوقيع (اختياري)
            if (!ValidateSignature(url.ToString()))
            {
                throw new SecurityException("Failed to validate URL signature");
            }

            return url.ToString();
        }

     


        public async Task<bool> ExistsAsync(string relativePath)
        {
            var fullPath = Path.Combine(_settings.RootPath, relativePath);
            return System.IO.File.Exists(fullPath);
        }


        private void ValidateInputs(Stream fileStream, string fileName, string contentType)
        {
            if (fileStream == null || fileStream.Length == 0)
                throw new ArgumentException("File stream cannot be empty");

            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("File name is required");

            if (string.IsNullOrWhiteSpace(contentType))
                throw new ArgumentException("Content type is required");
        }

        private string GetFullPath(string relativePath)
        {
            var fullPath = Path.Combine(_settings.RootPath, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            return fullPath;
        }

        private async Task SaveFileAsync(Stream fileStream, string fullPath)
        {
            await using var file = System.IO.File.Create(fullPath);
            fileStream.Position = 0;
            await fileStream.CopyToAsync(file);
        }

        private Dictionary<string, object> MergeMetadata(
            Dictionary<string, object>? userMetadata,
            Dictionary<string, object> extractedMetadata)
        {
            var result = new Dictionary<string, object>();

            if (extractedMetadata != null)
            {
                foreach (var item in extractedMetadata)
                    result[item.Key] = item.Value;
            }

            if (userMetadata != null)
            {
                foreach (var item in userMetadata)
                    result[item.Key] = item.Value;
            }

            return result;
        }

        public async Task<FileUploadResult> SaveFinalFileAsync(
       Stream fileStream,
       string originalFileName,
       string contentType,
       long fileSize,
       Guid courseId,
       FileCategory category,
       Guid fileId)
        {
            // 1. اكتشاف نوع الملف
            //var fileType =  _fileSignatureValidator.DetectFileType(fileStream);

            // 2. توليد اسم آمن للملف
            var safeFileName = FileHelpers.GenerateSafeFileName(originalFileName);

            // 3. تحديد المسار النهائي (CourseId / Category / FileId / SafeFileName)
            var finalPath = FileHelpers.BuildFinalPath(
                _settings.RootPath,
                courseId,
                category,
                fileId.ToString(),
                safeFileName);

            // 4. إنشاء المجلد إذا لم يكن موجودًا
            Directory.CreateDirectory(Path.GetDirectoryName(finalPath)!);

            // 5. إعادة تعيين مؤشر الستريم ثم حفظ الملف
            fileStream.Position = 0;
            await using var fileStreamToSave = new FileStream(finalPath, FileMode.Create, FileAccess.Write);
            await fileStream.CopyToAsync(fileStreamToSave);

            // 6. إنشاء نتيجة الرفع
            return CreateUploadResult(
                new FileUploadResult
                {
                    FileId = fileId.ToString()
                },
                originalFileName: originalFileName,
                safeFileName: safeFileName,
                relativePath: finalPath,
                contentType: contentType,
                fileSize: fileSize,
                category: category
            );
        }
        private FileUploadResult CreateUploadResult(
          FileUploadResult uploadResult,
          string originalFileName,
          string safeFileName,
          string relativePath,
          string contentType,
          long fileSize,
          FileCategory category
      )
        {
            return new FileUploadResult(
                fileId: uploadResult.FileId,
                originalFileName: originalFileName,
                storedFileName: safeFileName,
                filePath: relativePath,
                fileUrl: $"{_settings.BaseUrl.TrimEnd('/')}/{relativePath.Replace("\\", "/")}",
                contentType: contentType,
                fileSizeInBytes: fileSize,
                fileCategory: category,
                uploadDate: DateTime.UtcNow,
                mediatype:contentType,
                isPreviewable: category.IsPreviewable(),
                storagePath: Path.Combine(_settings.RootPath, relativePath)
                );

        }
        private FileUploadResult CreateUploadResult(
            FileUploadResult uploadResult,
            string originalFileName,
            string safeFileName,
            string relativePath,
            string contentType,
            long fileSize,
            FileCategory category,
            FileTypeSystem fileType)
                {
            return new FileUploadResult(
                fileId: uploadResult.FileId,
                originalFileName: originalFileName,
                storedFileName: safeFileName,
                filePath: relativePath,
                fileUrl: $"{_settings.BaseUrl.TrimEnd('/')}/{relativePath.Replace("\\", "/")}",
                contentType: contentType,
                fileSizeInBytes: fileSize,
                fileCategory: category,
                uploadDate: DateTime.UtcNow,
                mediatype: fileType.MediaType.Name,
                isPreviewable: fileType.Category.IsPreviewable(),
                storagePath: Path.Combine(_settings.RootPath, relativePath)
                );
                 
                }

        private string GenerateFileUrl(string relativePath)
        {
            return $"{_settings.BaseUrl.TrimEnd('/')}/{relativePath.Replace("\\", "/")}";
        }

        private string GenerateSignature(string relativePath, long expiryTime)
        {
            // 1. تحضير البيانات للتوقيع بدون تضمين المفتاح السري
            var dataToSign = $"{relativePath}|{expiryTime}";

            // 2. استخدام كود أكثر أماناً لإنشاء التوقيع
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_settings.SecretKey));
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(dataToSign));

            // 3. حساب الهاش بطريقة آمنة ضد التوقيت
            var hashBytes = hmac.ComputeHash(stream);

            // 4. تحويل إلى Base64Url (أكثر أماناً للروابط)
            return Base64UrlEncode(hashBytes);
        }

        // دالة مساعدة لتحويل إلى Base64Url
        private static string Base64UrlEncode(byte[] input)
        {
            var base64 = Convert.ToBase64String(input);
            return base64.Replace('+', '-').Replace('/', '_').TrimEnd('=');
        }
        public bool ValidateSignature(string url)
        {
            try
            {
                // 1. تحليل الرابط بطريقة أكثر قوة
                if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                    return false;

                var query = System.Web.HttpUtility.ParseQueryString(uri.Query);

                // 2. التحقق من وجود جميع المعلمات المطلوبة
                if (string.IsNullOrEmpty(query["signature"]) ||
                    !long.TryParse(query["expiry"], out var expiry))
                    return false;

                // 3. استخراج المسار النسبي
                var relativePath = uri.AbsolutePath.TrimStart('/');
                if (string.IsNullOrEmpty(relativePath))
                    return false;

                // 4. التحقق من انتهاء الصلاحية
                if (DateTime.UtcNow.Ticks > expiry)
                    return false;

                // 5. التحقق من التوقيع بطريقة آمنة ضد هجمات التوقيت
                var signature = query["signature"];
                var expectedSignature = GenerateSignature(relativePath, expiry);

                return SecureCompare(signature, expectedSignature);
            }
            catch
            {
                // 6. تسجيل الخطأ للتحقيق (في بيئة الإنتاج)
                _logger.LogWarning($"Failed to validate signature for URL: {url}");
                return false;
            }
        }

        // مقارنة آمنة ضد هجمات التوقيت
        private static bool SecureCompare(string a, string b)
        {
            if (a.Length != b.Length)
                return false;

            var result = 0;
            for (var i = 0; i < a.Length; i++)
            {
                result |= a[i] ^ b[i];
            }
            return result == 0;
        }
        //public bool ValidateSignature(string url)
        //{
        //    try
        //    {
        //        var uri = new Uri(url);
        //        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);

        //        var signature = query["signature"];
        //        var expiry = long.Parse(query["expiry"]);
        //        var relativePath = uri.AbsolutePath.TrimStart('/');

        //        // التحقق من انتهاء الصلاحية
        //        if (DateTime.UtcNow.Ticks > expiry)
        //            return false;

        //        // إعادة حساب التوقيع والمقارنة
        //        var expectedSignature = GenerateSignature(relativePath, expiry);
        //        return signature == expectedSignature;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}
        private string GetContentType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return extension switch
            {
                // الصور
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".tiff" => "image/tiff",
                ".webp" => "image/webp",
                ".svg" => "image/svg+xml",

                // المستندات
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".txt" => "text/plain",
                ".rtf" => "application/rtf",
                ".csv" => "text/csv",
                ".json" => "application/json",
                ".xml" => "application/xml",

                // الصوت
                ".mp3" => "audio/mpeg",
                ".wav" => "audio/wav",
                ".ogg" => "audio/ogg",
                ".aac" => "audio/aac",

                // الفيديو
                ".mp4" => "video/mp4",
                ".mov" => "video/quicktime",
                ".wmv" => "video/x-ms-wmv",
                ".avi" => "video/x-msvideo",
                ".mkv" => "video/x-matroska",
                ".webm" => "video/webm",

                // الملفات المضغوطة والتنفيذية
                ".zip" => "application/zip",
                ".rar" => "application/vnd.rar",
                ".7z" => "application/x-7z-compressed",
                ".gz" => "application/gzip",
                ".exe" => "application/vnd.microsoft.portable-executable",

                // صفحات الويب
                ".html" or ".htm" => "text/html",
                ".css" => "text/css",
                ".js" => "application/javascript",

                _ => "application/octet-stream"
            };
        }



    }
}

