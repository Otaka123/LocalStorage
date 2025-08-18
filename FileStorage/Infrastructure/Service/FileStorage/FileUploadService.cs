////using Common.Application.Contracts.interfaces;
////using FileStorage.Application.Common;
////using FileStorage.Application.Contracts;
////using FileStorage.Application.Contracts.DTOs;
////using FileStorage.Application.Contracts.DTOs.Files;
////using FileStorage.Application.Contracts.Enum;
////using FileStorage.Application.Contracts.Interfaces.Services;
////using FileStorage.Infrastructure.Persistence;
////using FileStorage.Infrastructure.Settings.Storage;
////using Microsoft.AspNetCore.Http;
////using Microsoft.Extensions.Options;
////using System;
////using System.Collections.Concurrent;
////using System.Collections.Generic;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;

////namespace FileStorage.Infrastructure.Service.FileStorage
////{
////    public class FileUploadService: IFileUploadService
////    {

////        private readonly IFileStorageService _storageService;
////        private readonly FileStorageSettings _storageSettings;
////        private readonly IAppLogger<FileUploadService> _logger;
////        private readonly IFileValidator _fileValidator;

////        public FileUploadService(
////            IFileStorageService storageService,
////            IOptions<FileStorageSettings> storageSettings,
////            IAppLogger<FileUploadService> logger,
////            IFileValidator fileValidator
////          )
////        {
////            _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
////            _storageSettings = storageSettings?.Value ?? throw new ArgumentNullException(nameof(storageSettings));
////            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
////            _fileValidator = fileValidator ?? throw new ArgumentNullException(nameof(fileValidator));
////            //_mediator = mdiator ?? throw new ArgumentNullException(nameof(mdiator));

////        }
////        public string GenerateSafeFileName(string originalFileName)
////        {
////            var extension = Path.GetExtension(originalFileName);
////            return $"{Guid.NewGuid()}{extension}";
////        }
////        public string GetFolderPath(FileCategory category)
////        {
////            var folderStructure = _storageSettings.FolderStructure;

////            var folderTemplate = category switch
////            {
////                FileCategory.Image => folderStructure.Images,
////                FileCategory.Video => folderStructure.Videos,
////                FileCategory.Material => folderStructure.Documents,
////                FileCategory.Audio => folderStructure.Audio,
////                FileCategory.Thumbnail => folderStructure.Thumbnails,
////                FileCategory.Archive => folderStructure.Archives,
////                FileCategory.Attachment => folderStructure.Documents, // أو اختر مجلد مناسب
////                _ => throw new ArgumentException($"Category '{category}' is not configured in settings")
////            };

////            return folderTemplate
////                .Replace("{yyyy}", DateTime.Now.ToString("yyyy"))
////                .Replace("{MM}", DateTime.Now.ToString("MM"))
////                .Replace("{dd}", DateTime.Now.ToString("dd"));
////        }
////        private static string SanitizePathSegment(string input)
////        {
////            var invalidChars = Path.GetInvalidFileNameChars();
////            return string.Concat(input.Where(c => !invalidChars.Contains(c))).Trim();
////        }
////        private static string BuildDynamicFolderPath(List<string> segments, string fileCategory)
////        {
////            segments = segments
////                .Where(s => !string.IsNullOrWhiteSpace(s))
////                .Select(SanitizePathSegment)
////                .ToList();

////            segments.Add(fileCategory.ToLower());

////            return Path.Combine(segments.ToArray());
////        }


////        public async Task<RequestResponse<FileUploadResult>> UploadFileAsync(
////     IFormFile file,
////     FolderStracture? info,
////     Dictionary<string, object>? metadata = null)
////        {
////            try
////            {
////                if (file == null || file.Length == 0)
////                    return RequestResponse<FileUploadResult>.BadRequest("File is empty");

////                var fileType = new FileTypeSystem(Path.GetExtension(file.FileName), file.ContentType);
////                var validationResult = await _fileValidator.ValidateAsync(file, fileType);

////                if (!validationResult.IsValid)
////                    return RequestResponse<FileUploadResult>.Unprocessable(validationResult.ErrorMessage);

////                var safeFileName = GenerateSafeFileName(file.FileName);

////                string folderPath = (info?.Segments?.Any() == true)
////                    ? BuildDynamicFolderPath(info.Segments, fileType.Category.ToString())
////                    : GetFolderPath(fileType.Category);

////                var relativePath = Path.Combine(folderPath, safeFileName);

////                await using var stream = file.OpenReadStream();
////                var uploadResult = await _storageService.UploadAsync(
////                    stream,
////                    file.FileName,
////                    file.ContentType,
////                    relativePath,
////                    fileType.Category,
////                    metadata);

////                if (string.IsNullOrEmpty(uploadResult.FileId))
////                    return RequestResponse<FileUploadResult>.Fail("Failed to save file to storage");

////                var result = CreateUploadResult(
////                    uploadResult,
////                    file.FileName,
////                    safeFileName,
////                    relativePath,
////                    file.ContentType,
////                    stream.Length,
////                    fileType.Category,
////                    metadata,
////                    fileType);

////                return RequestResponse<FileUploadResult>.Success(result);
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Error uploading file {FileName}", file?.FileName);
////                return RequestResponse<FileUploadResult>.InternalServerError("Failed to upload file");
////            }
////        }


////        public async Task<RequestResponse<FileUploadResult>> UploadFileAsync(
////       IFormFile file,
////       Dictionary<string, object>? metadata = null)
////        {
////            try
////            {
////                if (file == null || file.Length == 0)
////                    return RequestResponse<FileUploadResult>.BadRequest("File is empty");

////                var fileType = new FileTypeSystem(Path.GetExtension(file.FileName), file.ContentType);
////                var validationResult = await _fileValidator.ValidateAsync(file, fileType);

////                if (!validationResult.IsValid)
////                    return RequestResponse<FileUploadResult>.Unprocessable(validationResult.ErrorMessage);

////                var safeFileName = GenerateSafeFileName(file.FileName);
////                var folderPath = GetFolderPath(fileType.Category);
////                var relativePath = Path.Combine(folderPath, safeFileName);

////                await using var stream = file.OpenReadStream();
////                var uploadResult = await _storageService.UploadAsync(
////                    stream,
////                    file.FileName,
////                    file.ContentType,
////                    relativePath,
////                    FileCategory.Material,
////                    metadata);

////                if (string.IsNullOrEmpty(uploadResult.FileId))
////                    return RequestResponse<FileUploadResult>.Fail("Failed to save file to storage");

////                var result = CreateUploadResult(
////                    uploadResult,
////                    file.FileName,
////                    safeFileName,
////                    relativePath,
////                    file.ContentType,
////                    stream.Length,
////                   FileCategory.Material,
////                    metadata,
////                    fileType);

////                return RequestResponse<FileUploadResult>.Success(result);
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Error uploading file {FileName}", file?.FileName);
////                return RequestResponse<FileUploadResult>.InternalServerError("Failed to upload file");
////            }
////        }
////        public async Task<RequestResponse<FileUploadResult>> UploadFileAsync(
////         IFormFile file,
////         FileCategory category,
////         Dictionary<string, object>? metadata = null)
////        {
////            try
////            {
////                if (file == null || file.Length == 0)
////                    return RequestResponse<FileUploadResult>.BadRequest("File is empty");

////                var fileType = new FileTypeSystem(Path.GetExtension(file.FileName), file.ContentType);
////                var validationResult = await _fileValidator.ValidateAsync(file, fileType);

////                if (!validationResult.IsValid)
////                    return RequestResponse<FileUploadResult>.Unprocessable(validationResult.ErrorMessage);

////                var safeFileName = GenerateSafeFileName(file.FileName);
////                var folderPath = GetFolderPath(category);
////                var relativePath = Path.Combine(folderPath, safeFileName);

////                await using var stream = file.OpenReadStream();
////                var uploadResult = await _storageService.UploadAsync(
////                    stream,
////                    file.FileName,
////                    file.ContentType,
////                    relativePath,
////                    category,
////                    metadata);

////                if (string.IsNullOrEmpty(uploadResult.FileId))
////                    return RequestResponse<FileUploadResult>.Fail("Failed to save file to storage");

////                var result = CreateUploadResult(
////                    uploadResult,
////                    file.FileName,
////                    safeFileName,
////                    relativePath,
////                    file.ContentType,
////                    stream.Length,
////                    category,
////                    metadata,
////                    fileType);

////                return RequestResponse<FileUploadResult>.Success(result);
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Error uploading file {FileName}", file?.FileName);
////                return RequestResponse<FileUploadResult>.InternalServerError("Failed to upload file");
////            }
////        }

////        private FileUploadResult CreateUploadResult(
////           FileUploadResult uploadResult,
////           string originalFileName,
////           string safeFileName,
////           string relativePath,
////           string contentType,
////           long fileSize,
////           FileCategory category,
////           Dictionary<string, object>? metadata,
////           FileTypeSystem fileType)
////        {
////            var fileUrl = $"{_storageSettings.BaseUrl.TrimEnd('/')}/{relativePath.Replace("\\", "/")}";

////            return new FileUploadResult(
////                uploadResult.FileId,
////                originalFileName,
////                safeFileName,
////                relativePath,
////                fileUrl,
////                contentType,
////                fileSize,
////                category,
////                DateTime.UtcNow,
////                metadata ?? new Dictionary<string, object>())
////            {
////                MediaType = fileType.MediaType.Name,
////                IsPreviewable = fileType.Category.IsPreviewable(),
////                StoragePath = Path.Combine(_storageSettings.RootPath, relativePath)
////            };
////        }
////        public async Task<RequestResponse<List<FileUploadResult>>> UploadMultipleFilesAsync(
////    List<IFormFile> files,
////    Dictionary<string, object>? metadata = null)
////        {
////            try
////            {
////                if (files == null || !files.Any())
////                    return RequestResponse<List<FileUploadResult>>.BadRequest("No files provided");

////                var results = new List<FileUploadResult>();
////                var uploadTasks = files.Select(file => UploadFileAsync(file, null, metadata)).ToList();

////                var uploadResponses = await Task.WhenAll(uploadTasks);

////                foreach (var response in uploadResponses)
////                {
////                    if (response.IsSuccess)
////                        results.Add(response.Data!); // نضمن أنه ليس null
////                }

////                return RequestResponse<List<FileUploadResult>>.Success(results);
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Error uploading multiple files");
////                return RequestResponse<List<FileUploadResult>>.InternalServerError("Failed to upload files");
////            }
////        }

////        public async Task<RequestResponse<List<FileUploadResult>>> UploadMultipleFilesAsync(
////    List<IFormFile> files,
////    FolderStracture? info,
////    Dictionary<string, object>? metadata = null)
////        {
////            try
////            {
////                if (files == null || !files.Any())
////                    return RequestResponse<List<FileUploadResult>>.BadRequest("No files provided");

////                var results = new List<FileUploadResult>();
////                var uploadTasks = files.Select(file => UploadFileAsync(file, info, metadata)).ToList();

////                var uploadResults = await Task.WhenAll(uploadTasks);

////                foreach (var result in uploadResults)
////                {
////                    if (result.IsSuccess)
////                        results.Add(result.Data!); // Data هنا من نوع FileUploadResult
////                }

////                return RequestResponse<List<FileUploadResult>>.Success(results);
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Error uploading multiple files");
////                return RequestResponse<List<FileUploadResult>>.InternalServerError("Failed to upload files");
////            }
////        }

////        //    public async Task<RequestResponse<List<FileUploadResult>>> UploadMultipleFilesAsync(
////        //List<IFormFile> files,
////        //Dictionary<string, object>? metadata = null)
////        //    {
////        //        try
////        //        {
////        //            if (files == null || !files.Any())
////        //                return RequestResponse<List<FileUploadResult>>.BadRequest("No files provided");

////        //            var results = new List<FileUploadResult>();
////        //            var uploadTasks = new List<Task<FileUploadResult>>();

////        //            foreach (var file in files)
////        //            {
////        //                uploadTasks.Add(UploadFileAsync(file, metadata));
////        //            }

////        //            await Task.WhenAll(uploadTasks);

////        //            foreach (var task in uploadTasks)
////        //            {
////        //                if (task.IsCompletedSuccessfully)
////        //                {
////        //                    results.Add(task.Result);
////        //                }
////        //            }

////        //            return RequestResponse<List<FileUploadResult>>.Success(results);
////        //        }
////        //        catch (Exception ex)
////        //        {
////        //            _logger.LogError(ex, "Error uploading multiple files");
////        //            return RequestResponse<List<FileUploadResult>>.InternalServerError("Failed to upload files");
////        //        }
////        //    }

////        //private async Task<FileUploadResult> UploadSingleFileAsync(
////        //    IFormFile file,
////        //    Dictionary<string, object>? metadata)
////        //{
////        //    //var safeFileName = GenerateSafeFileName(file.FileName);
////        //    //var folderPath = GetFolderPath(category);
////        //    //var relativePath = Path.Combine(folderPath, safeFileName);
////        //    return await UploadFileAsync(file, metadata);
////        //    //await using var stream = file.OpenReadStream();
////        //    //return await _storageService.UploadAsync(
////        //    //    stream,
////        //    //    file.FileName,
////        //    //    file.ContentType,
////        //    //    relativePath,
////        //    //    metadata);
////        //}
////        public async Task<RequestResponse<ParallelUploadResult>> ParallelUploadAsync(
////    List<FileUploadRequest> files,
////    int maxParallelism = 4,
////    CancellationToken cancellationToken = default)
////        {
////            try
////            {
////                if (files == null || !files.Any())
////                    return RequestResponse<ParallelUploadResult>.BadRequest("No files provided");

////                var result = new ParallelUploadResult
////                {
////                    TotalFiles = files.Count,
////                    StartedAt = DateTime.UtcNow
////                };

////                var parallelOptions = new ParallelOptions
////                {
////                    MaxDegreeOfParallelism = maxParallelism,
////                    CancellationToken = cancellationToken
////                };

////                var uploadTasks = new ConcurrentBag<Task<FileUploadResult>>();
////                var failedUploads = new ConcurrentBag<FailedUpload>();

////                await Parallel.ForEachAsync(files, parallelOptions, async (file, ct) =>
////                {
////                    try
////                    {
////                        var uploadResult = await ProcessSingleFileUpload(file, ct);
////                        if (uploadResult != null)
////                        {
////                            uploadTasks.Add(Task.FromResult(uploadResult));
////                        }
////                    }
////                    catch (Exception ex)
////                    {
////                        failedUploads.Add(new FailedUpload
////                        {
////                            FileName = file.FileName,
////                            ErrorMessage = ex.Message
////                        });
////                        _logger.LogWarning(ex, "Failed to upload file: {FileName}", file.FileName);
////                    }
////                });

////                result.SuccessfulUploads = (await Task.WhenAll(uploadTasks)).ToList();
////                result.FailedUploads = failedUploads.ToList();
////                result.CompletedAt = DateTime.UtcNow;

////                return RequestResponse<ParallelUploadResult>.Success(result);
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Error in parallel upload");
////                return RequestResponse<ParallelUploadResult>.InternalServerError("Failed to upload files in parallel");
////            }
////        }

////        private async Task<FileUploadResult> ProcessSingleFileUpload(
////     FileUploadRequest file,
////     CancellationToken cancellationToken)
////        {
////            var fileType = new FileTypeSystem(Path.GetExtension(file.FileName), file.ContentType);

////            var safeFileName = GenerateSafeFileName(file.FileName);
////            var folderPath = GetFolderPath(fileType.Category);
////            var relativePath = Path.Combine(folderPath, safeFileName);

////            await using var stream = file.FileStream;

////            return await _storageService.UploadAsync(
////                stream,
////                file.FileName,
////                file.ContentType,
////                relativePath,
////                fileType.Category,
////                file.Metadata
////            );
////        }





////    }
////}
//using Common.Application.Contracts.interfaces;
//using Common.Application.Contracts.Interfaces;
//using FileStorage.Application.Common;
//using FileStorage.Application.Contracts;
//using FileStorage.Application.Contracts.DTOs;
//using FileStorage.Application.Contracts.DTOs.Files;
//using FileStorage.Application.Contracts.Enum;
//using FileStorage.Application.Contracts.Interfaces.Services;
//using FileStorage.Infrastructure.Persistence;
//using FileStorage.Infrastructure.Settings.Storage;
//using Microsoft.AspNetCore.Http;
//using Microsoft.Extensions.Options;
//using System;
//using System.Collections.Concurrent;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;

//namespace FileStorage.Infrastructure.Service.FileStorage
//{
//    public class FileUploadService : IFileUploadService
//    {
//        private readonly IFileStorageService _storageService;
//        private readonly FileStorageSettings _storageSettings;
//        private readonly IAppLogger<FileUploadService> _logger;
//        private readonly IFileValidator _fileValidator;

//        public FileUploadService(
//            IFileStorageService storageService,
//            IOptions<FileStorageSettings> storageSettings,
//            IAppLogger<FileUploadService> logger,
//            IFileValidator fileValidator)
//        {
//            _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
//            _storageSettings = storageSettings?.Value ?? throw new ArgumentNullException(nameof(storageSettings));
//            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//            _fileValidator = fileValidator ?? throw new ArgumentNullException(nameof(fileValidator));
//        }

//        public string GenerateSafeFileName(string originalFileName)
//        {
//            var extension = Path.GetExtension(originalFileName);
//            return $"{Guid.NewGuid()}{extension}";
//        }

//        public string GetFolderPath(FileCategory category)
//        {
//            var folderStructure = _storageSettings.FolderStructure;

//            var folderTemplate = category switch
//            {
//                FileCategory.Image => folderStructure.Images,
//                FileCategory.Video => folderStructure.Videos,
//                FileCategory.Material => folderStructure.Documents,
//                FileCategory.Audio => folderStructure.Audio,
//                FileCategory.Thumbnail => folderStructure.Thumbnails,
//                FileCategory.Archive => folderStructure.Archives,
//                FileCategory.Attachment => folderStructure.Documents,
//                _ => throw new ArgumentException($"Category '{category}' is not configured in settings")
//            };

//            return folderTemplate
//                .Replace("{yyyy}", DateTime.Now.ToString("yyyy"))
//                .Replace("{MM}", DateTime.Now.ToString("MM"))
//                .Replace("{dd}", DateTime.Now.ToString("dd"));
//        }

//        private static string SanitizePathSegment(string input)
//        {
//            var invalidChars = Path.GetInvalidFileNameChars();
//            return string.Concat(input.Where(c => !invalidChars.Contains(c))).Trim();
//        }

//        private static string BuildDynamicFolderPath(List<string> segments, string fileCategory)
//        {
//            segments = segments
//                .Where(s => !string.IsNullOrWhiteSpace(s))
//                .Select(SanitizePathSegment)
//                .ToList();

//            segments.Add(fileCategory.ToLower());

//            return Path.Combine(segments.ToArray());
//        }

//        public async Task<FileUploadResult> UploadFileAsync(
//            IFormFile file,
//            FolderStracture? info = null,
//            Dictionary<string, object>? metadata = null,
//            CancellationToken cancellationToken = default)
//        {
//            if (file == null || file.Length == 0)
//                throw new ArgumentException("File is empty");

//            var fileType = new FileTypeSystem(Path.GetExtension(file.FileName), file.ContentType);
//            var validationResult = await _fileValidator.ValidateAsync(file, fileType);

//            if (!validationResult.IsValid)
//                throw new InvalidOperationException(validationResult.ErrorMessage);

//            var safeFileName = GenerateSafeFileName(file.FileName);
//            var actualCategory = fileType.Category;

//            string folderPath = (info?.Segments?.Any() == true)
//                ? BuildDynamicFolderPath(info.Segments, actualCategory.ToString())
//                : GetFolderPath(actualCategory);

//            var relativePath = Path.Combine(folderPath, safeFileName);

//            await using var stream = file.OpenReadStream();
//            var uploadResult = await _storageService.UploadAsync(
//                stream,
//                file.FileName,
//                file.ContentType,
//                relativePath,
//                actualCategory,
//                metadata
//                );

//            if (string.IsNullOrEmpty(uploadResult.FileId))
//                throw new InvalidOperationException("Failed to save file to storage");

//            return CreateUploadResult(
//                uploadResult,
//                file.FileName,
//                safeFileName,
//                relativePath,
//                file.ContentType,
//                stream.Length,
//                actualCategory,
//                metadata,
//                fileType);
//        }

//        public async Task<IEnumerable<FileUploadResult>> UploadMultipleFilesAsync(
//            List<IFormFile> files,
//            FolderStracture? info = null,
//            Dictionary<string, object>? metadata = null,
//            CancellationToken cancellationToken = default)
//        {
//            if (files == null || !files.Any())
//                throw new ArgumentException("No files provided");

//            var uploadTasks = files.Select(file =>
//                UploadFileAsync(file, info, metadata, cancellationToken: cancellationToken));

//            return await Task.WhenAll(uploadTasks);
//        }

//        public async Task<ParallelUploadResult> ParallelUploadAsync(
//            List<FileUploadRequest> files,
//            int maxParallelism = 4,
//            CancellationToken cancellationToken = default)
//        {
//            if (files == null || !files.Any())
//                throw new ArgumentException("No files provided");

//            var result = new ParallelUploadResult
//            {
//                TotalFiles = files.Count,
//                StartedAt = DateTime.UtcNow
//            };

//            var parallelOptions = new ParallelOptions
//            {
//                MaxDegreeOfParallelism = maxParallelism,
//                CancellationToken = cancellationToken
//            };

//            var successfulUploads = new ConcurrentBag<FileUploadResult>();
//            var failedUploads = new ConcurrentBag<FailedUpload>();

//            await Parallel.ForEachAsync(files, parallelOptions, async (file, ct) =>
//            {
//                try
//                {
//                    var fileType = new FileTypeSystem(Path.GetExtension(file.FileName), file.ContentType);
//                    var safeFileName = GenerateSafeFileName(file.FileName);
//                    var folderPath = GetFolderPath(fileType.Category);
//                    var relativePath = Path.Combine(folderPath, safeFileName);

//                    await using var stream = file.FileStream;
//                    var uploadResult = await _storageService.UploadAsync(
//                        stream,
//                        file.FileName,
//                        file.ContentType,
//                        relativePath,
//                        fileType.Category,
//                        file.Metadata
//                        );

//                    var result = CreateUploadResult(
//                        uploadResult,
//                        file.FileName,
//                        safeFileName,
//                        relativePath,
//                        file.ContentType,
//                        stream.Length,
//                        fileType.Category,
//                        file.Metadata,
//                        fileType);

//                    successfulUploads.Add(result);
//                }
//                catch (Exception ex)
//                {
//                    failedUploads.Add(new FailedUpload
//                    {
//                        FileName = file.FileName,
//                        ErrorMessage = ex.Message
//                    });
//                    _logger.LogWarning(ex, "Failed to upload file: {FileName}", file.FileName);
//                }
//            });

//            result.SuccessfulUploads = successfulUploads.ToList();
//            result.FailedUploads = failedUploads.ToList();
//            result.CompletedAt = DateTime.UtcNow;

//            return result;
//        }

//        private FileUploadResult CreateUploadResult(
//            FileUploadResult uploadResult,
//            string originalFileName,
//            string safeFileName,
//            string relativePath,
//            string contentType,
//            long fileSize,
//            FileCategory category,
//            Dictionary<string, object>? metadata,
//            FileTypeSystem fileType)
//        {
//            var fileUrl = $"{_storageSettings.BaseUrl.TrimEnd('/')}/{relativePath.Replace("\\", "/")}";

//            return new FileUploadResult(
//                uploadResult.FileId,
//                originalFileName,
//                safeFileName,
//                relativePath,
//                fileUrl,
//                contentType,
//                fileSize,
//                category,
//                DateTime.UtcNow,
//                                mediatype: fileType.MediaType.Name,
//                                isPreviewable: fileType.Category.IsPreviewable(),
//                                storagePath: Path.Combine(_storageSettings.RootPath, relativePath));


//        }

//    }
//}
using Common.Application.Contracts.interfaces;
using Common.Application.Contracts.Interfaces;
using FileStorage.Application.Common;
using FileStorage.Application.Common.Class;
using FileStorage.Application.Contracts;
using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Domain;
using FileStorage.Infrastructure.Persistence;
using FileStorage.Infrastructure.Settings.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Service.FileStorage
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IFileStorageService _storageService;
        private readonly FileStorageSettings _storageSettings;
        private readonly IAppLogger<FileUploadService> _logger;
        private readonly IFileValidator _fileValidator;
        private readonly IFileSignatureValidator _fileSignature;
        public FileUploadService(
            IFileStorageService storageService,
            IOptions<FileStorageSettings> storageSettings,
            IAppLogger<FileUploadService> logger,
            IFileValidator fileValidator)
        {
            _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
            _storageSettings = storageSettings?.Value ?? throw new ArgumentNullException(nameof(storageSettings));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _fileValidator = fileValidator ?? throw new ArgumentNullException(nameof(fileValidator));
        }

        //public string GenerateSafeFileName(string originalFileName)
        //{
        //    var extension = Path.GetExtension(originalFileName);
        //    return $"{Guid.NewGuid()}{extension}";
        //}

        //public string GetFolderPath(FileCategory category)
        //{
        //    var folderStructure = _storageSettings.FolderStructure;

        //    var folderTemplate = category switch
        //    {
        //        FileCategory.Image => folderStructure.Images,
        //        FileCategory.Video => folderStructure.Videos,
        //        FileCategory.Material => folderStructure.Documents,
        //        FileCategory.Audio => folderStructure.Audio,
        //        FileCategory.Thumbnail => folderStructure.Thumbnails,
        //        FileCategory.Archive => folderStructure.Archives,
        //        FileCategory.Attachment => folderStructure.Documents,
        //        _ => throw new ArgumentException($"Category '{category}' is not configured in settings")
        //    };

        //    return folderTemplate
        //        .Replace("{yyyy}", DateTime.Now.ToString("yyyy"))
        //        .Replace("{MM}", DateTime.Now.ToString("MM"))
        //        .Replace("{dd}", DateTime.Now.ToString("dd"));
        //}

        private static string SanitizePathSegment(string input)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            return string.Concat(input.Where(c => !invalidChars.Contains(c))).Trim();
        }

        private static string BuildDynamicFolderPath(List<string> segments, string fileCategory)
        {
            segments = segments
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(SanitizePathSegment)
                .ToList();

            segments.Add(fileCategory.ToLower());

            return Path.Combine(segments.ToArray());
        }

        public async Task<FileUploadResult> UploadFileAsync(
            IFormFile file,
            Guid folderid
           )
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            var fileType = new FileTypeSystem(Path.GetExtension(file.FileName), file.ContentType);
            var validationResult = await _fileValidator.ValidateAsync(file, fileType);

            if (!validationResult.IsValid)
                throw new InvalidOperationException(validationResult.ErrorMessage);

            var safeFileName = FileHelpers.GenerateSafeFileName(file.FileName);
             var Type = _fileSignature.DetectFileType(file.OpenReadStream());
            if (Type == null)
                throw new ArgumentException("Type is empty");


            await using var stream = file.OpenReadStream();
            var uploadResult = await _storageService.UploadAsync(
                stream,
                file.FileName,
                Type.Category,
                folderid
              );

            if (string.IsNullOrEmpty(uploadResult.FileId))
                throw new InvalidOperationException("Failed to save file to storage");

            return uploadResult;
        }

        public async Task<IEnumerable<FileUploadResult>> UploadMultipleFilesAsync(
            List<IFormFile> files,
            Guid folderid,
            CancellationToken cancellationToken = default)
        {
            if (files == null || !files.Any())
                throw new ArgumentException("No files provided");

            var uploadTasks = files.Select(file =>
                UploadFileAsync(file, folderid));

            return await Task.WhenAll(uploadTasks);
        }

        public async Task<ParallelUploadResult> ParallelUploadAsync(
            List<FileUploadRequest> files,
            Guid folderId,
            int maxParallelism = 4,
            CancellationToken cancellationToken = default)
        {
            if (files == null || !files.Any())
                throw new ArgumentException("No files provided");

            var result = new ParallelUploadResult
            {
                TotalFiles = files.Count,
                StartedAt = DateTime.UtcNow
            };

            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = maxParallelism,
                CancellationToken = cancellationToken
            };

            var successfulUploads = new ConcurrentBag<FileUploadResult>();
            var failedUploads = new ConcurrentBag<FailedUpload>();

            await Parallel.ForEachAsync(files, parallelOptions, async (file, ct) =>
            {
                try
                {
                    var fileType = new FileTypeSystem(Path.GetExtension(file.FileName), file.ContentType);
                    var safeFileName = FileHelpers.GenerateSafeFileName(file.FileName);


                    await using var stream = file.FileStream;
                    var uploadResult = await _storageService.UploadAsync(
                        stream,
                        file.FileName,
                        fileType.Category,
                        folderId
                      );

                    //var result = CreateUploadResult(
                    //    uploadResult,
                    //    file.FileName,
                    //    safeFileName,
                    //    uploadResult.FilePath,
                    //    file.ContentType,
                    //    stream.Length,
                    //    fileType.Category,
                    //    fileType);

                    successfulUploads.Add(uploadResult);
                }
                catch (Exception ex)
                {
                    failedUploads.Add(new FailedUpload
                    {
                        FileName = file.FileName,
                        ErrorMessage = ex.Message
                    });
                    _logger.LogWarning(ex, "Failed to upload file: {FileName}", file.FileName);
                }
            });

            result.SuccessfulUploads = successfulUploads.ToList();
            result.FailedUploads = failedUploads.ToList();
            result.CompletedAt = DateTime.UtcNow;

            return result;
        }

        //private FileUploadResult CreateUploadResult(
        //    FileUploadResult uploadResult,
        //    string originalFileName,
        //    string safeFileName,
        //    string relativePath,
        //    string contentType,
        //    long fileSize,
        //    FileCategory category,
        //    FileTypeSystem fileType)
        //{
        //    var fileUrl = $"{_storageSettings.BaseUrl.TrimEnd('/')}/{relativePath.Replace("\\", "/")}";

        //    return new FileUploadResult(
        //        uploadResult.FileId,
        //        originalFileName,
        //        safeFileName,
        //        relativePath,
        //        fileUrl,
        //        contentType,
        //        fileSize,
        //        category,
        //        DateTime.UtcNow,
        //        mediatype: fileType.MediaType.Name,
        //        isPreviewable: fileType.Category.IsPreviewable(),
        //        storagePath: Path.Combine(_storageSettings.RootPath, relativePath));
        //}
    }
}