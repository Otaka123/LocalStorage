//using Common.Application.Contracts.interfaces;
//using FileStorage.Application.Contracts.DTOs;
//using FileStorage.Application.Contracts.DTOs.Download;
//using FileStorage.Application.Contracts.DTOs.File.Stream;
//using FileStorage.Application.Contracts.Enum;
//using FileStorage.Application.Contracts.Interfaces.Services;
//using FileStorage.Application.Domain;
//using FileStorage.Infrastructure.Persistence;
//using FileStorage.Infrastructure.Settings.Storage;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Options;
//using System;
//using System.Collections.Generic;
//using System.IO.Compression;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace FileStorage.Infrastructure.Service.FileStorage
//{
//    public class FileDownloadService : IFileDownloadService
//    {
//        private const int BufferSize = 81920;

//        private readonly FileStorageSettings _storageSettings;
//        private readonly IAppLogger<FileDownloadService> _logger;
//        private readonly FileDbContext _fileDbContext;
//        private readonly IFileStorageService _storageService;

//        public FileDownloadService(
//            IFileStorageService fileService,
//            IOptions<FileStorageSettings> storageSettings,
//            IAppLogger<FileDownloadService> logger,
//            FileDbContext fileDbContext
//          )
//        {
//            _storageService = fileService;
//            _storageSettings = storageSettings?.Value ?? throw new ArgumentNullException(nameof(storageSettings));
//            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//            _fileDbContext = fileDbContext ?? throw new ArgumentNullException(nameof(fileDbContext));
//            //_mediator = mdiator ?? throw new ArgumentNullException(nameof(mdiator));

//        }

//        public async Task<RequestResponse<string>> GeneratePreSignedUrlAsync(
//            string fileId,
//            DateTime expiration,
//            string? contentType = null,
//            Dictionary<string, string>? additionalMetadata = null)
//        {
//            try
//            {
//                if (string.IsNullOrWhiteSpace(fileId))
//                    return RequestResponse<string>.BadRequest("File ID is required");
//                if (expiration > DateTime.UtcNow.AddDays(7))
//                {
//                    return RequestResponse<string>.BadRequest("Max expiry is 7 days");
//                }

//                var fileEntity = await _fileDbContext.Files
//                    .AsNoTracking()
//                    .FirstOrDefaultAsync(f => f.FileId == fileId);

//                if (fileEntity == null)
//                    return RequestResponse<string>.NotFound("File not found");

//                var fileStatus = fileEntity.Metadata?.GetValueOrDefault("Status") as string;
//                if (fileStatus == "Deleted")
//                    return RequestResponse<string>.Fail("File has been deleted");

//                if (_storageSettings.StorageType == StorageType.Local)
//                {
//                    var fileUrl = $"{_storageSettings.BaseUrl.TrimEnd('/')}/{fileEntity.FilePath.Replace("\\", "/")}";
//                    return RequestResponse<string>.Success(fileUrl);
//                }

//                var actualContentType = contentType ?? fileEntity.ContentType;
//                var metadata = additionalMetadata ?? new Dictionary<string, string>();
//                metadata["fileId"] = fileEntity.FileId;
//                metadata["originalFileName"] = fileEntity.OriginalFileName;

//                var signedUrl = await _storageService.GeneratePreSignedUrlAsync(
//                    filePath: fileEntity.FilePath,
//                    expiration: expiration,
//                    contentType: actualContentType,
//                    additionalMetadata: metadata);

//                return RequestResponse<string>.Success(signedUrl);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error generating pre-signed URL for file {FileId}", fileId);
//                return RequestResponse<string>.InternalServerError("Failed to generate pre-signed URL");
//            }
//        }

//        public async Task<RequestResponse<Stream>> GetFileStreamAsync(
//           string relativePath,
//           CancellationToken cancellationToken = default)
//        {
//            try
//            {
//                cancellationToken.ThrowIfCancellationRequested();

//                if (string.IsNullOrWhiteSpace(relativePath))
//                    return RequestResponse<Stream>.BadRequest("File path is required");

//                var fullPath = Path.Combine(_storageSettings.RootPath, relativePath);

//                if (!File.Exists(fullPath))
//                    return RequestResponse<Stream>.NotFound("File not found");

//                var stream = new FileStream(
//                    fullPath,
//                    FileMode.Open,
//                    FileAccess.Read,
//                    FileShare.Read,
//                    BufferSize,
//                    FileOptions.Asynchronous | FileOptions.SequentialScan);

//                return RequestResponse<Stream>.Success(stream);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error retrieving file {FilePath}", relativePath);
//                return RequestResponse<Stream>.InternalServerError("Failed to retrieve file");
//            }
//        }

//        public async Task<RequestResponse<DownloadResult>> DownloadAsync(
//            string fileId,
//            CancellationToken cancellationToken = default)
//        {
//            try
//            {
//                var fileEntity = await _fileDbContext.Files
//                    .AsNoTracking()
//                    .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

//                if (fileEntity is null)
//                    return RequestResponse<DownloadResult>.Fail("File not found.");

//                var fullPath = Path.Combine(_storageSettings.RootPath, fileEntity.FilePath);
//                if (!File.Exists(fullPath))
//                    return RequestResponse<DownloadResult>.Fail("Physical file not found on disk.");

//                var fileStream = new FileStream(
//                    fullPath,
//                    FileMode.Open,
//                    FileAccess.Read,
//                    FileShare.Read,
//                    BufferSize,
//                    FileOptions.Asynchronous);

//                var metadata = new Dictionary<string, object>
//                {
//                    { "UploadedAt", fileEntity.UploadDate.ToString("u") },
//                    { "OriginalFileName", fileEntity.OriginalFileName },
//                    { "ContentType", fileEntity.ContentType }
//                };

//                var result = new DownloadResult
//                {
//                    FileId = fileId,
//                    File = fileStream,
//                    OriginalFileName = fileEntity.OriginalFileName,
//                    ContentType = fileEntity.ContentType,
//                    FileSize = fileEntity.FileSize,
//                    DownloadedAt = DateTime.UtcNow,
//                    Metadata = metadata
//                };

//                return RequestResponse<DownloadResult>.Success(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error downloading file {FileId}", fileId);
//                return RequestResponse<DownloadResult>.Fail($"An error occurred while reading the file: {ex.Message}");
//            }
//        }

//        public async Task<RequestResponse<FileInfoDto>> GetFileInfoAsync(string fileId)
//        {
//            try
//            {
//                if (string.IsNullOrWhiteSpace(fileId))
//                    return RequestResponse<FileInfoDto>.BadRequest("File ID is required");

//                var fileEntity = await _fileDbContext.Files
//                    .AsNoTracking()
//                    .FirstOrDefaultAsync(f => f.FileId == fileId);

//                if (fileEntity == null)
//                    return RequestResponse<FileInfoDto>.NotFound("File not found");

//                var fileInfo = new FileInfoDto
//                {
//                    FileId = fileEntity.FileId,
//                    OriginalFileName = fileEntity.OriginalFileName,
//                    StoredFileName = fileEntity.StoredFileName,
//                    RelativePath = fileEntity.FilePath,
//                    ContentType = fileEntity.ContentType,
//                    FileSizeInBytes = fileEntity.FileSize,
//                    CreatedAt = fileEntity.UploadDate,
//                    LastModified = fileEntity.Metadata?.GetValueOrDefault("LastModified") as DateTime?,
//                    DownloadUrl = $"{_storageSettings.BaseUrl.TrimEnd('/')}/{fileEntity.FilePath.Replace("\\", "/")}",
//                    PreviewUrl = fileEntity.Metadata?.GetValueOrDefault("PreviewUrl") as string,
//                    Status = fileEntity.Metadata?.GetValueOrDefault("Status") as FileStatus? ?? FileStatus.Uploaded,
//                    Metadata = fileEntity.Metadata ?? new Dictionary<string, object>(),
//                    MediaType = fileEntity.MediaType,
//                    IsPreviewable = fileEntity.IsPreviewable
//                };

//                return RequestResponse<FileInfoDto>.Success(fileInfo);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting file info for {FileId}", fileId);
//                return RequestResponse<FileInfoDto>.InternalServerError("Failed to get file info");
//            }
//        }

//        public async Task<RequestResponse<FileExistenceResult>> FileExistsAsync(string fileId)
//        {
//            try
//            {
//                if (string.IsNullOrWhiteSpace(fileId))
//                    return RequestResponse<FileExistenceResult>.BadRequest("File ID is required");

//                var fileEntity = await _fileDbContext.Files
//                    .AsNoTracking()
//                    .FirstOrDefaultAsync(f => f.FileId == fileId);

//                if (fileEntity == null)
//                    return RequestResponse<FileExistenceResult>.Success(new FileExistenceResult
//                    {
//                        Exists = false,
//                        Status = FileStatus.Deleted
//                    });

//                var fullPath = Path.Combine(_storageSettings.RootPath, fileEntity.FilePath);
//                var existsInStorage = File.Exists(fullPath);

//                var fileStatus = fileEntity.Metadata?.GetValueOrDefault("Status") as FileStatus?;

//                var isAvailable = existsInStorage &&
//                                  (fileStatus == null || fileStatus != FileStatus.Deleted);

//                FileInfo? fileInfo = existsInStorage ? new FileInfo(fullPath) : null;

//                var result = new FileExistenceResult
//                {
//                    Exists = isAvailable,
//                    Status = fileStatus ?? FileStatus.Active,
//                    LastModified = fileInfo?.LastWriteTime,
//                    PhysicalPath = existsInStorage ? fullPath : null,
//                    ContentType = fileEntity.ContentType,
//                    FileSize = fileInfo?.Length
//                };

//                return RequestResponse<FileExistenceResult>.Success(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error checking file existence for {FileId}", fileId);
//                return RequestResponse<FileExistenceResult>.InternalServerError("Failed to check file existence");
//            }
//        }


//        public string GenerateFileUrl(string filePath)
//        {
//            if (string.IsNullOrWhiteSpace(filePath))
//                throw new ArgumentException("File path cannot be empty");

//            return $"{_storageSettings.BaseUrl.TrimEnd('/')}/{filePath.Replace("\\", "/")}";
//        }
//        public async Task<RequestResponse<ZipDownloadResult>> DownloadAsZipAsync(
//      List<string> fileIds,
//      string zipFileName = "download.zip",
//      CancellationToken cancellationToken = default)
//        {
//            var result = new ZipDownloadResult
//            {
//                FileName = zipFileName,
//                ContentType = "application/zip",
//                IncludedFiles = new List<ZipFileInfo>(),
//                StartedAt = DateTime.UtcNow
//            };

//            try
//            {
//                var files = await _fileDbContext.Files
//                    .Where(f => fileIds.Contains(f.FileId))
//                    .ToListAsync(cancellationToken);

//                if (!files.Any())
//                    return RequestResponse<ZipDownloadResult>.NotFound("No files found");

//                var memoryStream = new MemoryStream();
//                using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
//                {
//                    foreach (var file in files)
//                    {
//                        var fileInfo = new ZipFileInfo
//                        {
//                            FileId = file.FileId,
//                            OriginalName = file.OriginalFileName,
//                            StoredName = file.StoredFileName
//                        };

//                        try
//                        {
//                            var fullPath = Path.Combine(_storageSettings.RootPath, file.FilePath);
//                            if (!File.Exists(fullPath))
//                            {
//                                fileInfo.Status = "File not found on disk";
//                                continue;
//                            }

//                            var entry = zipArchive.CreateEntry(file.OriginalFileName);
//                            using (var entryStream = entry.Open())
//                            using (var fileStream = File.OpenRead(fullPath))
//                            {
//                                await fileStream.CopyToAsync(entryStream, cancellationToken);
//                                fileInfo.Status = "Added to zip";
//                                fileInfo.Size = fileStream.Length;
//                                result.TotalSize += fileStream.Length;
//                            }
//                        }
//                        catch (Exception ex)
//                        {
//                            fileInfo.Status = $"Error: {ex.Message}";
//                            _logger.LogWarning(ex, "Failed to add file {FileId} to zip", file.FileId);
//                        }

//                        result.IncludedFiles.Add(fileInfo);
//                    }
//                }

//                memoryStream.Position = 0;
//                result.FileStream = memoryStream;
//                result.CompletedAt = DateTime.UtcNow;
//                result.FileSize = memoryStream.Length;

//                return RequestResponse<ZipDownloadResult>.Success(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error creating zip file for {FileIds}", string.Join(",", fileIds));
//                return RequestResponse<ZipDownloadResult>.InternalServerError("Failed to create zip file");
//            }
//        }


//     //   public async Task<RequestResponse<TemporaryLinkResponse>> GenerateTemporaryDownloadLinkAsync(
//     //string fileId,
//     //TimeSpan expiryDuration,
//     //string? contentType = null)
//     //   {
//     //       try
//     //       {
//     //           var fileEntity = await _fileDbContext.Files
//     //               .FirstOrDefaultAsync(f => f.FileId == fileId);

//     //           if (fileEntity == null)
//     //               return RequestResponse<TemporaryLinkResponse>.NotFound("File not found");

//     //           var expiryTime = DateTime.UtcNow.Add(expiryDuration);

//     //           // تسجيل نشاط إنشاء الرابط
//     //           var accessRecord = new FileAccessRecord
//     //           {
//     //               FileId = fileId,
//     //               AccessType = "TemporaryLink",
//     //               ExpiryDate = expiryTime,
//     //               CreatedAt = DateTime.UtcNow
//     //           };

//     //           await _fileDbContext..AddAsync(accessRecord);
//     //           await _fileDbContext.SaveChangesAsync();

//     //           var metadata = new Dictionary<string, string>
//     //           {
//     //               ["expiry"] = expiryTime.ToString("O"),
//     //               ["fileId"] = fileId,
//     //               ["accessId"] = accessRecord.Id.ToString()
//     //           };

//     //           var signedUrl = await _storageService.GeneratePreSignedUrlAsync(
//     //               fileEntity.FilePath,
//     //               expiryTime,
//     //               contentType ?? fileEntity.ContentType,
//     //               metadata);

//     //           return RequestResponse<TemporaryLinkResponse>.Success(new TemporaryLinkResponse
//     //           {
//     //               DownloadUrl = signedUrl,
//     //               FileId = fileId,
//     //               FileName = fileEntity.OriginalFileName,
//     //               ExpiryTime = expiryTime,
//     //               AccessRecordId = accessRecord.Id
//     //           });
//     //       }
//     //       catch (Exception ex)
//     //       {
//     //           _logger.LogError(ex, "Error generating temporary download link for {FileId}", fileId);
//     //           return RequestResponse<TemporaryLinkResponse>.InternalServerError("Failed to generate download link");
//     //       }
//     //   }


//    }
//}
//using Common.Application.Contracts.interfaces;
//using FileStorage.Application.Contracts.DTOs;
//using FileStorage.Application.Contracts.DTOs.Download;
//using FileStorage.Application.Contracts.DTOs.File.Stream;
//using FileStorage.Application.Contracts.Enum;
//using FileStorage.Application.Contracts.Interfaces.Services;
//using FileStorage.Application.Domain;
//using FileStorage.Infrastructure.Persistence;
//using FileStorage.Infrastructure.Settings.Storage;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Options;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.IO.Compression;
//using System.Linq;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;

//namespace FileStorage.Infrastructure.Service.FileStorage
//{
//    public class FileDownloadService : IFileDownloadService
//    {
//        private const int BufferSize = 81920;

//        private readonly FileStorageSettings _storageSettings;
//        private readonly IAppLogger<FileDownloadService> _logger;
//        private readonly FileDbContext _fileDbContext;
//        private readonly IFileStorageService _storageService;

//        public FileDownloadService(
//            IFileStorageService fileService,
//            IOptions<FileStorageSettings> storageSettings,
//            IAppLogger<FileDownloadService> logger,
//            FileDbContext fileDbContext)
//        {
//            _storageService = fileService;
//            _storageSettings = storageSettings?.Value ?? throw new ArgumentNullException(nameof(storageSettings));
//            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//            _fileDbContext = fileDbContext ?? throw new ArgumentNullException(nameof(fileDbContext));
//        }

//        public async Task<RequestResponse<FileExistenceResult>> FileExistsAsync(string fileId)
//        {
//            try
//            {
//                var fileEntity = await GetFileEntityAsync(fileId);
//                if (fileEntity is null)
//                {
//                    return RequestResponse<FileExistenceResult>.Success(new FileExistenceResult
//                    {
//                        Exists = false,
//                        Status = FileStatus.Deleted
//                    });
//                }

//                var fullPath = GetFullPath(fileEntity.FilePath);
//                var existsInStorage = FileExists(fullPath);
//                var fileStatus = fileEntity.Metadata?.GetValueOrDefault("Status") as FileStatus?;
//                var isAvailable = existsInStorage && fileStatus != FileStatus.Deleted;

//                var result = new FileExistenceResult
//                {
//                    Exists = isAvailable,
//                    Status = fileStatus ?? FileStatus.Active,
//                    LastModified = existsInStorage ? File.GetLastWriteTime(fullPath) : null,
//                    PhysicalPath = existsInStorage ? fullPath : null,
//                    ContentType = fileEntity.ContentType,
//                    FileSize = existsInStorage ? new FileInfo(fullPath).Length : null
//                };

//                return RequestResponse<FileExistenceResult>.Success(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error checking file existence for {FileId}", fileId);
//                return RequestResponse<FileExistenceResult>.InternalServerError("Failed to check file existence");
//            }
//        }

//        public async Task<RequestResponse<string>> GeneratePreSignedUrlAsync(
//            string fileId,
//            DateTime expiration,
//            string? contentType = null,
//            Dictionary<string, string>? additionalMetadata = null)
//        {
//            try
//            {
//                if (string.IsNullOrWhiteSpace(fileId))
//                    return RequestResponse<string>.BadRequest("File ID is required");

//                if (expiration > DateTime.UtcNow.AddDays(7))
//                    return RequestResponse<string>.BadRequest("Max expiry is 7 days");

//                var fileEntity = await GetFileEntityAsync(fileId);
//                if (fileEntity is null)
//                    return RequestResponse<string>.NotFound("File not found");

//                var fileStatus = fileEntity.Metadata?.GetValueOrDefault("Status") as string;
//                if (fileStatus == "Deleted")
//                    return RequestResponse<string>.Fail("File has been deleted");

//                if (_storageSettings.StorageType == StorageType.Local)
//                {
//                    var fileUrl = $"{_storageSettings.BaseUrl.TrimEnd('/')}/{fileEntity.FilePath.Replace("\\", "/")}";
//                    return RequestResponse<string>.Success(fileUrl);
//                }

//                var metadata = additionalMetadata ?? new();
//                metadata["fileId"] = fileEntity.FileId;
//                metadata["originalFileName"] = fileEntity.OriginalFileName;

//                var signedUrl = await _storageService.GeneratePreSignedUrlAsync(
//                    fileEntity.FilePath,
//                    expiration,
//                    contentType ?? fileEntity.ContentType,
//                    metadata);

//                return RequestResponse<string>.Success(signedUrl);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error generating pre-signed URL for file {FileId}", fileId);
//                return RequestResponse<string>.InternalServerError("Failed to generate pre-signed URL");
//            }
//        }

//        public async Task<RequestResponse<Stream>> GetFileStreamAsync(string relativePath, CancellationToken cancellationToken = default)
//        {
//            try
//            {
//                if (string.IsNullOrWhiteSpace(relativePath))
//                    return RequestResponse<Stream>.BadRequest("File path is required");

//                var fullPath = GetFullPath(relativePath);
//                if (!FileExists(fullPath))
//                    return RequestResponse<Stream>.NotFound("File not found");

//                var stream = new FileStream(
//                    fullPath,
//                    FileMode.Open,
//                    FileAccess.Read,
//                    FileShare.Read,
//                    BufferSize,
//                    FileOptions.Asynchronous | FileOptions.SequentialScan);

//                return RequestResponse<Stream>.Success(stream);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error retrieving file {FilePath}", relativePath);
//                return RequestResponse<Stream>.InternalServerError("Failed to retrieve file");
//            }
//        }

//        public async Task<RequestResponse<DownloadResult>> DownloadAsync(string fileId, CancellationToken cancellationToken = default)
//        {
//            try
//            {
//                var fileEntity = await GetFileEntityAsync(fileId, cancellationToken);
//                if (fileEntity is null)
//                    return RequestResponse<DownloadResult>.Fail("File not found.");

//                var fullPath = GetFullPath(fileEntity.FilePath);
//                if (!FileExists(fullPath))
//                    return RequestResponse<DownloadResult>.Fail("Physical file not found on disk.");

//                var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, FileOptions.Asynchronous);
//                var result = new DownloadResult
//                {
//                    FileId = fileId,
//                    File = fileStream,
//                    OriginalFileName = fileEntity.OriginalFileName,
//                    ContentType = fileEntity.ContentType,
//                    FileSize = fileEntity.FileSize,
//                    DownloadedAt = DateTime.UtcNow,
//                    Metadata = new Dictionary<string, object>
//                    {
//                        { "UploadedAt", fileEntity.UploadDate.ToString("u") },
//                        { "OriginalFileName", fileEntity.OriginalFileName },
//                        { "ContentType", fileEntity.ContentType }
//                    }
//                };

//                return RequestResponse<DownloadResult>.Success(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error downloading file {FileId}", fileId);
//                return RequestResponse<DownloadResult>.Fail("An error occurred while reading the file: " + ex.Message);
//            }
//        }

//        public async Task<RequestResponse<FileInfoDto>> GetFileInfoAsync(string fileId)
//        {
//            try
//            {
//                var fileEntity = await GetFileEntityAsync(fileId);
//                if (fileEntity is null)
//                    return RequestResponse<FileInfoDto>.NotFound("File not found");

//                var info = new FileInfoDto
//                {
//                    FileId = fileEntity.FileId,
//                    OriginalFileName = fileEntity.OriginalFileName,
//                    StoredFileName = fileEntity.StoredFileName,
//                    RelativePath = fileEntity.FilePath,
//                    ContentType = fileEntity.ContentType,
//                    FileSizeInBytes = fileEntity.FileSize,
//                    CreatedAt = fileEntity.UploadDate,
//                    LastModified = fileEntity.Metadata?.GetValueOrDefault("LastModified") as DateTime?,
//                    DownloadUrl = GenerateFileUrl(fileEntity.FilePath),
//                    PreviewUrl = fileEntity.Metadata?.GetValueOrDefault("PreviewUrl") as string,
//                    Status = fileEntity.Metadata?.GetValueOrDefault("Status") as FileStatus? ?? FileStatus.Uploaded,
//                    Metadata = fileEntity.Metadata ?? new(),
//                    MediaType = fileEntity.MediaType,
//                    IsPreviewable = fileEntity.IsPreviewable
//                };

//                return RequestResponse<FileInfoDto>.Success(info);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting file info for {FileId}", fileId);
//                return RequestResponse<FileInfoDto>.InternalServerError("Failed to get file info");
//            }
//        }

//        public string GenerateFileUrl(string filePath)
//        {
//            if (string.IsNullOrWhiteSpace(filePath))
//                throw new ArgumentException("File path cannot be empty");

//            return $"{_storageSettings.BaseUrl.TrimEnd('/')}/{filePath.Replace("\\", "/")}";
//        }

//        public async Task<RequestResponse<ZipDownloadResult>> DownloadAsZipAsync(List<string> fileIds, string zipFileName = "download.zip", CancellationToken cancellationToken = default)
//        {
//            var result = new ZipDownloadResult
//            {
//                FileName = zipFileName,
//                ContentType = "application/zip",
//                IncludedFiles = new List<ZipFileInfo>(),
//                StartedAt = DateTime.UtcNow
//            };

//            try
//            {
//                var files = await _fileDbContext.Files.Where(f => fileIds.Contains(f.FileId)).ToListAsync(cancellationToken);
//                if (!files.Any())
//                    return RequestResponse<ZipDownloadResult>.NotFound("No files found");

//                var memoryStream = new MemoryStream();
//                using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
//                {
//                    foreach (var file in files)
//                    {
//                        var fileInfo = new ZipFileInfo
//                        {
//                            FileId = file.FileId,
//                            OriginalName = file.OriginalFileName,
//                            StoredName = file.StoredFileName
//                        };

//                        try
//                        {
//                            var fullPath = GetFullPath(file.FilePath);
//                            if (!FileExists(fullPath))
//                            {
//                                fileInfo.Status = "File not found on disk";
//                                continue;
//                            }

//                            var entry = zipArchive.CreateEntry(file.OriginalFileName);
//                            using var entryStream = entry.Open();
//                            using var fileStream = File.OpenRead(fullPath);

//                            await fileStream.CopyToAsync(entryStream, cancellationToken);
//                            fileInfo.Status = "Added to zip";
//                            fileInfo.Size = fileStream.Length;
//                            result.TotalSize += fileStream.Length;
//                        }
//                        catch (Exception ex)
//                        {
//                            fileInfo.Status = $"Error: {ex.Message}";
//                            _logger.LogWarning(ex, "Failed to add file {FileId} to zip", file.FileId);
//                        }

//                        result.IncludedFiles.Add(fileInfo);
//                    }
//                }

//                memoryStream.Position = 0;
//                result.FileStream = memoryStream;
//                result.CompletedAt = DateTime.UtcNow;
//                result.FileSize = memoryStream.Length;

//                return RequestResponse<ZipDownloadResult>.Success(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error creating zip file for {FileIds}", string.Join(",", fileIds));
//                return RequestResponse<ZipDownloadResult>.InternalServerError("Failed to create zip file");
//            }
//        }

//        private async Task<StoredFile?> GetFileEntityAsync(string fileId, CancellationToken cancellationToken = default)
//        {
//            if (string.IsNullOrWhiteSpace(fileId))
//                return null;

//            return await _fileDbContext.Files
//                .AsNoTracking()
//                .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);
//        }

//        private string GetFullPath(string relativePath)
//        {
//            return Path.Combine(_storageSettings.RootPath, relativePath);
//        }

//        private bool FileExists(string fullPath)
//        {
//            return File.Exists(fullPath);
//        }
//    }
//}

using Common.Application.Contracts.interfaces;
using FileStorage.Application.Common;
using FileStorage.Application.Common.Class;
using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Download;
using FileStorage.Application.Contracts.DTOs.File.FileStorage.Application.Contracts.DTOs.File.Result;
using FileStorage.Application.Contracts.DTOs.File.Resalt;
using FileStorage.Application.Contracts.DTOs.File.Result;
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Domain;
using FileStorage.Infrastructure.Persistence;
using FileStorage.Infrastructure.Settings.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using System.IO.Compression;
using System.Security.Cryptography;

public class FileDownloadService : IFileDownloadService
{
    private const int BufferSize = 81920;

    private readonly FileStorageSettings _storageSettings;
    private readonly IAppLogger<FileDownloadService> _logger;
    private readonly FileDbContext _fileDbContext;
    private readonly IFileStorageService _storageService;

    public FileDownloadService(
        IFileStorageService fileService,
        IOptions<FileStorageSettings> storageSettings,
        IAppLogger<FileDownloadService> logger,
        FileDbContext fileDbContext)
    {
        _storageService = fileService;
        _storageSettings = storageSettings?.Value ?? throw new ArgumentNullException(nameof(storageSettings));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _fileDbContext = fileDbContext ?? throw new ArgumentNullException(nameof(fileDbContext));
    }

    public async Task<string?> GeneratePreSignedUrlAsync(Guid fileId, DateTime expiration,
        string? contentType = null)
    {
        if (fileId==Guid.Empty || expiration > DateTime.UtcNow.AddDays(7))
            return null;

        var fileEntity = await _fileDbContext.Files.AsNoTracking().FirstOrDefaultAsync(f => f.FileId == fileId);
        if (fileEntity == null || fileEntity.IsDeleted==true)
            return null;

        if (_storageSettings.StorageType == StorageType.Local)
            return $"{_storageSettings.BaseUrl.TrimEnd('/')}/{fileEntity.finalPath.Replace("\\", "/")}";

        var actualContentType = contentType ?? fileEntity.ContentType;
        //var metadata = additionalMetadata ?? new Dictionary<string, string>
        //{
        //    ["fileId"] = fileEntity.FileId,
        //    ["originalFileName"] = fileEntity.OriginalFileName
        //};

        return await _storageService.GeneratePreSignedUrlAsync(
        fileEntity.finalPath, expiration, actualContentType);
    }

    //public async Task<Stream?> GetFileStreamAsync(string relativePath, CancellationToken cancellationToken = default)
    //{
    //    if (string.IsNullOrWhiteSpace(relativePath)) return null;

    //    var fullPath = Path.Combine(_storageSettings.RootPath, relativePath);
    //    if (!File.Exists(fullPath)) return null;

    //    return new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize,
    //        FileOptions.Asynchronous | FileOptions.SequentialScan);
    //}
    public async Task<FileStreamResponse?> GetFileStreamAsync(
    Guid fileId,
    string? rangeHeader = null,
    CancellationToken cancellationToken = default)
    {
        // 1. التحقق من المدخلات
        if (fileId==Guid.Empty)
        {
            _logger.LogWarning("Empty file ID provided");
            return null;
        }

        // 2. الحصول على معلومات الملف من قاعدة البيانات
        var fileInfo = await _fileDbContext.Files.FindAsync(fileId, cancellationToken);
        if (fileInfo == null)
        {
            _logger.LogWarning("File not found in database: {FileId}", fileId);
            return null;
        }

        // 3. بناء المسار الكامل للملف
        var fullPath = Path.Combine(_storageSettings.RootPath, fileInfo.finalPath);

        // 4. التحقق من وجود الملف فعلياً
        if (!File.Exists(fullPath))
        {
            _logger.LogWarning("Physical file not found at path: {Path}", fullPath);
            return null;
        }

        try
        {
            // 5. معالجة طلب النطاق إذا وجد
            Microsoft.Net.Http.Headers.RangeItemHeaderValue? range = null;
            bool isPartial = false;
            FileStream fileStream;

            if (!string.IsNullOrEmpty(rangeHeader)
              )
            {
                fileStream = new FileStream(
                    fullPath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read,
                    bufferSize: 0, // سيتم التحكم في الـ buffer يدوياً
                    FileOptions.Asynchronous | FileOptions.SequentialScan);

                // تطبيق النطاق المطلوب
                if (range.From.HasValue)
                {
                    fileStream.Seek(range.From.Value, SeekOrigin.Begin);
                }

                // إذا كان هناك حد أعلى للنطاق
                if (range.To.HasValue && range.To < fileStream.Length - 1)
                {
                    // سنقوم بقراءة الكمية المطلوبة فقط
                    isPartial = true;
                }
            }
            else
            {
                // فتح الملف كاملاً بدون نطاق
                fileStream = new FileStream(
                    fullPath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read,
                    bufferSize: 0,
                    FileOptions.Asynchronous | FileOptions.SequentialScan);
            }

            // 6. إنشاء استجابة تدفق الملف
            return new FileStreamResponse(
                Stream: fileStream,
                FileName: fileInfo.OriginalFileName,
                ContentType: fileInfo.ContentType,
                FileSize: fileInfo.FileSize,
                LastModified: fileInfo.LastModified,
                IsPartial: isPartial,
                Range: range);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error opening file stream for {FileId}", fileId);
            return null;
        }
    }

    public async Task<DownloadResult?> DownloadAsync(Guid fileId, CancellationToken cancellationToken = default)
    {
        var fileEntity = await _fileDbContext.Files.AsNoTracking()
            .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

        if (fileEntity is null) return null;

        var fullPath = Path.Combine(_storageSettings.RootPath, fileEntity.finalPath);
        if (!File.Exists(fullPath)) return null;

        var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize,
            FileOptions.Asynchronous);

        return new DownloadResult
        {
            FileId = fileId.ToString(),
            File = fileStream,
            OriginalFileName = fileEntity.OriginalFileName,
            ContentType = fileEntity.ContentType,
            FileSize = fileEntity.FileSize,
            DownloadedAt = DateTime.UtcNow,
         
        };
    }

    public async Task<FileInfoDto?> GetFileInfoAsync(Guid fileId)
    {
        if (fileId == Guid.Empty) return null;

        var fileEntity = await _fileDbContext.Files
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.FileId == fileId);

        if (fileEntity == null) return null;

        return new FileInfoDto
        {
            FileId = fileEntity.FileId.ToString(),
            OriginalFileName = fileEntity.OriginalFileName,
            StoredFileName = fileEntity.SafeFileName,
            RelativePath = fileEntity.finalPath,
            ContentType = fileEntity.ContentType,
            FileSizeInBytes = fileEntity.FileSize,
            CreatedAt = fileEntity.UploadDate,
            LastModified = fileEntity.LastModified,
            DownloadUrl = $"{_storageSettings.BaseUrl.TrimEnd('/')}/{fileEntity.finalPath.Replace("\\", "/")}",
            PreviewUrl = "",
            Status = fileEntity.Status,
            MediaType = fileEntity.ContentType,
            IsPreviewable = fileEntity.IsPreviewable
        };
    }

    public async Task<FileExistenceResult?> FileExistsAsync(Guid fileId)
    {
          if (fileId == Guid.Empty) return null;

        var fileEntity = await _fileDbContext.Files
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.FileId == fileId);

        if (fileEntity == null)
            return new FileExistenceResult { Exists = false, Status = FileStatus.Deleted };

        var fullPath = Path.Combine(_storageSettings.RootPath, fileEntity.finalPath);
        var existsInStorage = File.Exists(fullPath);


        var isAvailable = existsInStorage && (fileEntity.Status != FileStatus.Deleted);
        var fileInfo = existsInStorage ? new FileInfo(fullPath) : null;

        return new FileExistenceResult
        {
            Exists = fileEntity.IsDeleted,
            Status = fileEntity.Status,
            LastModified = fileInfo?.LastWriteTime,
            PhysicalPath = existsInStorage ? fullPath : null,
            ContentType = fileEntity.ContentType,
            FileSize = fileInfo?.Length
        };
    }

    public async Task<DownloadMultipleFilesResult> DownloadMultipleFilesAsZipAsync(
        IEnumerable<Guid> fileIds,
        string zipFileName = "download.zip",
        CancellationToken cancellationToken = default)
    {
        var result = new DownloadMultipleFilesResult
        {
            ZipFileName = SanitizeFileName(zipFileName)
        };

        try
        {
            var uniqueFileIds = fileIds.Distinct().ToList();
            var files = await GetValidFilesAsync(uniqueFileIds, cancellationToken);

            if (files.Count == 0)
            {
                _logger.LogWarning("No valid files found for zip download");
                return result;
            }

            using var memoryStream = new MemoryStream();
            await CreateZipArchiveAsync(memoryStream, files, result, cancellationToken);

            result.Sha256Checksum = ComputeSha256(memoryStream.ToArray());
            result.TotalFilesProcessed = result.IncludedFiles.Count;
            result.CompressionRatio = CalculateCompressionRatio(result);

            return result;
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Zip download operation was cancelled");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create zip file");
            throw new ZipDownloadException("Failed to create zip archive", ex);
        }
    }

    private async Task<List<StoredFile>> GetValidFilesAsync(
        List<Guid> fileIds,
        CancellationToken cancellationToken)
    {
        return await _fileDbContext.Files
            .Where(f => fileIds.Contains(f.FileId))
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    private async Task CreateZipArchiveAsync(
        Stream outputStream,
        List<StoredFile> files,
        DownloadMultipleFilesResult result,
        CancellationToken cancellationToken)
    {
        using var archive = new ZipArchive(outputStream, ZipArchiveMode.Create, true);

        foreach (var file in files)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var filePath = Path.Combine(_storageSettings.RootPath, file.finalPath);
                if (!File.Exists(filePath))
                {
                    AddFailedFile(result, file.FileId, "FILE_NOT_FOUND", "Physical file not found");
                    continue;
                }

                var fileInfo = new FileInfo(filePath);
                var entry = archive.CreateEntry(
                    GetZipEntryName(file),
                    CompressionLevel.Optimal);

                await using var entryStream = entry.Open();
                await using var fileStream = File.OpenRead(filePath);

                var fileHash = await CopyStreamWithHashAsync(
                    fileStream,
                    entryStream,
                    cancellationToken);

                AddIncludedFile(result, file, fileInfo.Length, fileHash);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"Failed to add file {file.FileId} to zip");
                AddFailedFile(result, file.FileId, "PROCESSING_ERROR", ex.Message);
            }
        }
    }

    private async Task<string> CopyStreamWithHashAsync(
        Stream source,
        Stream destination,
        CancellationToken cancellationToken)
    {
        using var sha256 = SHA256.Create();
        var buffer = new byte[81920];
        int bytesRead;

        while ((bytesRead = await source.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
        {
            await destination.WriteAsync(buffer, 0, bytesRead, cancellationToken);
            sha256.TransformBlock(buffer, 0, bytesRead, null, 0);
        }

        sha256.TransformFinalBlock(buffer, 0, 0);
        return BitConverter.ToString(sha256.Hash).Replace("-", "").ToLowerInvariant();
    }

    private void AddIncludedFile(
        DownloadMultipleFilesResult result,
        StoredFile file,
        long fileSize,
        string fileHash)
    {
        result.IncludedFiles.Add(new DownloadMultipleFilesResult.IncludedFileInfo
        {
            FileId = file.FileId.ToString(),
            OriginalFileName = file.OriginalFileName,
            StoredFileName = file.SafeFileName,
            ContentType = file.ContentType,
            FileSizeBytes = fileSize,
            FileSha256Checksum = fileHash
        });

        result.TotalSizeBytes += fileSize;
    }

    private void AddFailedFile(
        DownloadMultipleFilesResult result,
        Guid fileId,
        string errorCode,
        string errorMessage)
    {
        result.FailedFiles.Add(new DownloadMultipleFilesResult.FailedFileInfo
        {
            FileId = fileId.ToString(),
            ErrorCode = errorCode,
            ErrorMessage = errorMessage
        });
    }

    private string GetZipEntryName(StoredFile file)
    {
        // تجنب تضارب الأسماء باضافة المعرف الفريد
        return $"{Path.GetFileNameWithoutExtension(file.OriginalFileName)}_{file.FileId.ToString().Substring(0, 8)}{Path.GetExtension(file.OriginalFileName)}";
    }

    private string SanitizeFileName(string fileName)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        return new string(fileName
            .Where(c => !invalidChars.Contains(c))
            .ToArray());
    }

    private string ComputeSha256(byte[] data)
    {
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(data);
        return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
    }

    private double CalculateCompressionRatio(DownloadMultipleFilesResult result)
    {
        if (result.TotalSizeBytes == 0) return 0;
        return (double)result.TotalSizeBytes / result.IncludedFiles.Sum(f => f.FileSizeBytes);
    }



    public async Task<bool> IsImageFileAsync(Guid fileId, CancellationToken cancellationToken = default)
    {
        var file = await _fileDbContext.Files
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.FileId == fileId && !f.IsDeleted, cancellationToken);

        if (file == null) return false;

        return file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<bool> IsVideoFileAsync(Guid fileId, CancellationToken cancellationToken = default)
    {
        var file = await _fileDbContext.Files
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.FileId == fileId && !f.IsDeleted, cancellationToken);

        if (file == null) return false;

        return file.ContentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<bool> IsAudioFileAsync(Guid fileId, CancellationToken cancellationToken = default)
    {
        var file = await _fileDbContext.Files
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.FileId == fileId && !f.IsDeleted, cancellationToken);

        if (file == null) return false;

        return file.ContentType.StartsWith("audio/", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<bool> FileExistsAsync(Guid fileId, CancellationToken cancellationToken = default)
    {
        var file = await _fileDbContext.Files
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

        return file != null && !file.IsDeleted;
    }

    //public async Task<bool> IsFileOwnedByUserAsync(Guid fileId, string userId, CancellationToken cancellationToken = default)
    //{
    //    var file = await _fileDbContext.Files
    //        .AsNoTracking()
    //        .FirstOrDefaultAsync(f => f.FileId == fileId && !f.IsDeleted, cancellationToken);

    //    if (file == null) return false;

    //    return string.Equals(file., userId, StringComparison.OrdinalIgnoreCase);
    //}


}

//public async Task<ZipDownloadResult?> DownloadAsZipAsync(List<string> fileIds, string zipFileName = "download.zip",
//    CancellationToken cancellationToken = default)
//{
//    var result = new ZipDownloadResult
//    {
//        FileName = zipFileName,
//        ContentType = "application/zip",
//        IncludedFiles = new List<ZipFileInfo>(),
//        StartedAt = DateTime.UtcNow
//    };

//    var files = await _fileDbContext.Files.Where(f => fileIds.Contains(f.FileId)).ToListAsync(cancellationToken);
//    if (!files.Any()) return null;

//    var memoryStream = new MemoryStream();
//    using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
//    {
//        foreach (var file in files)
//        {
//            var fileInfo = new ZipFileInfo
//            {
//                FileId = file.FileId,
//                OriginalName = file.OriginalFileName,
//                StoredName = file.StoredFileName
//            };

//            try
//            {
//                var fullPath = Path.Combine(_storageSettings.RootPath, file.FilePath);
//                if (!File.Exists(fullPath))
//                {
//                    fileInfo.Status = "File not found";
//                    continue;
//                }

//                var entry = zipArchive.CreateEntry(file.OriginalFileName);
//                using var entryStream = entry.Open();
//                using var fileStream = File.OpenRead(fullPath);
//                await fileStream.CopyToAsync(entryStream, cancellationToken);
//                fileInfo.Status = "Added";
//                fileInfo.Size = fileStream.Length;
//                result.TotalSize += fileStream.Length;
//            }
//            catch (Exception ex)
//            {
//                fileInfo.Status = $"Error: {ex.Message}";
//                _logger.LogWarning(ex, "Failed to add file {FileId} to zip", file.FileId);
//            }

//            result.IncludedFiles.Add(fileInfo);
//        }
//    }

//    memoryStream.Position = 0;
//    result.FileStream = memoryStream;
//    result.CompletedAt = DateTime.UtcNow;
//    result.FileSize = memoryStream.Length;

//    return result;
//}

//public string GenerateFileUrl(string filePath)
//{
//    if (string.IsNullOrWhiteSpace(filePath))
//        throw new ArgumentException("File path cannot be empty");

//    return $"{_storageSettings.BaseUrl.TrimEnd('/')}/{filePath.Replace("\\", "/")}";
//}

//public Task<DownloadMultipleFilesResult?> DownloadMultipleFilesAsZipAsync(IEnumerable<string> fileIds, CancellationToken cancellationToken = default)
//{
//    throw new NotImplementedException();
//}


//    public Task<StorageUsageInfo> GetStorageUsageAsync(GetFileStorageUsageQuery query)
//    {
//        try
//        {
//            var sw = System.Diagnostics.Stopwatch.StartNew();

//            var result = new StorageUsageInfo
//            {
//                Timestamp = DateTime.UtcNow,
//                CollectionTimeMs = 0,
//                Summary = await GetSummaryUsageAsync(query),
//                Details = query.IncludeDetails ? await GetDetailedUsageAsync(query) : null
//            };

//            sw.Stop();
//            result.CollectionTimeMs = sw.ElapsedMilliseconds;

//            _metrics.RecordStorageUsageQuery(
//                query.UserId,
//                result.Summary.Total.UsedBytes,
//                sw.ElapsedMilliseconds);

//            return result;
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "Failed to collect storage usage data");
//            throw new StorageUsageException("Failed to retrieve storage usage", ex);
//        }
//    }

//    private async Task<StorageUsageSummary> GetSummaryUsageAsync(StorageUsageQuery query)
//    {
//        var baseQuery = BuildBaseQuery(query);

//        return new StorageUsageSummary
//        {
//            Total = new StorageCapacity
//            {
//                UsedBytes = await baseQuery.SumAsync(f => f.FileSize),
//                TotalBytes = _metrics.GetTotalStorageCapacity()
//            },
//            ByCategory = await baseQuery
//                .GroupBy(f => f.Category)
//                .Select(g => new CategoryUsage
//                {
//                    Category = g.Key,
//                    UsedBytes = g.Sum(f => f.FileSize),
//                    FileCount = g.Count()
//                })
//                .ToListAsync()
//        };
//    }

//    private async Task<StorageUsageDetails> GetDetailedUsageAsync(StorageUsageQuery query)
//    {
//        var baseQuery = BuildBaseQuery(query);

//        return new StorageUsageDetails
//        {
//            UserBreakdown = await GetUserBreakdown(baseQuery),
//            TypeBreakdown = await GetTypeBreakdown(baseQuery),
//            SizeDistribution = await GetSizeDistribution(baseQuery)
//        };
//    }

//    private IQueryable<StoredFile> BuildBaseQuery(StorageUsageQuery query)
//    {
//        var q = _dbContext.Files.AsNoTracking();

//        if (!string.IsNullOrEmpty(query.UserId))
//            q = q.Where(f => f.UploadedBy == query.UserId);

//        if (query.Category.HasValue)
//            q = q.Where(f => f.Category == query.Category);

//        if (query.TimeRange != null)
//            q = q.Where(f => f.UploadDate >= query.TimeRange.StartDate &&
//                            f.UploadDate <= query.TimeRange.EndDate);

//        return q;
//    }

//    private async Task<List<UserUsage>> GetUserBreakdown(IQueryable<StoredFile> query)
//    {
//        return await query
//            .GroupBy(f => f.UploadedBy)
//            .Select(g => new UserUsage
//            {
//                UserId = g.Key,
//                UsedBytes = g.Sum(f => f.FileSize),
//                FileCount = g.Count(),
//                LastUpload = g.Max(f => f.UploadDate)
//            })
//            .OrderByDescending(u => u.UsedBytes)
//            .Take(100) // Limit for performance
//            .ToListAsync();
//    }

//    private async Task<List<FileTypeUsage>> GetTypeBreakdown(IQueryable<StoredFile> query)
//    {
//        return await query
//            .GroupBy(f => new { f.ContentType, f.MediaType })
//            .Select(g => new FileTypeUsage
//            {
//                ContentType = g.Key.ContentType,
//                MediaType = g.Key.MediaType,
//                UsedBytes = g.Sum(f => f.FileSize),
//                FileCount = g.Count()
//            })
//            .OrderByDescending(t => t.UsedBytes)
//            .ToListAsync();
//    }

//    private async Task<SizeDistribution> GetSizeDistribution(IQueryable<StoredFile> query)
//    {
//        var sizes = await query
//            .Select(f => f.FileSize)
//            .ToListAsync();

//        return new SizeDistribution
//        {
//            SmallFiles = sizes.Count(s => s < 1_000_000),
//            MediumFiles = sizes.Count(s => s >= 1_000_000 && s < 10_000_000),
//            LargeFiles = sizes.Count(s => s >= 10_000_000),
//            LargestFile = sizes.Max(),
//            AverageSize = sizes.Average()
//        };
//    }
//}

//public class StorageUsageException : Exception
//{
//    public StorageUsageException(string message, Exception inner)
//        : base(message, inner) { }
//}

//}
