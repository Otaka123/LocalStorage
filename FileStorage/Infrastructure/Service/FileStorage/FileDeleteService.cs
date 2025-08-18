//using Common.Application.Contracts.interfaces;
//using FileStorage.Application.Contracts.Interfaces.Services;
//using FileStorage.Application.Domain;
//using FileStorage.Infrastructure.Persistence;
//using FileStorage.Infrastructure.Settings.Storage;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Options;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace FileStorage.Infrastructure.Service.FileStorage
//{
//    public class FileDeleteService: IFileDeleteService
//    {

//        private const int MaxRetryAttempts = 3;
//        private const int RetryDelayMs = 100;

//        private readonly FileStorageSettings _storageSettings;
//        private readonly IAppLogger<FileDeleteService> _logger;
//        private readonly FileDbContext _dbContext;
//        private readonly SemaphoreSlim _deleteLock = new(1, 1);

//        public FileDeleteService(
//            FileDbContext dbContext,
//            IOptions<FileStorageSettings> storageSettings,
//            IAppLogger<FileDeleteService> logger)
//        {
//            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
//            _storageSettings = storageSettings?.Value ?? throw new ArgumentNullException(nameof(storageSettings));
//            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//        }

//        public async Task<bool> DeleteFileByPathAsync(string relativePath)
//        {
//            if (string.IsNullOrWhiteSpace(relativePath))
//            {
//                _logger.LogWarning("Empty file path provided for deletion");
//                return false;
//            }

//            await _deleteLock.WaitAsync();
//            try
//            {
//                var fileRecord = await _dbContext.Files
//                    .FirstOrDefaultAsync(f => f.FilePath == relativePath);

//                if (fileRecord == null)
//                {
//                    _logger.LogWarning("File record not found for path: {FilePath}", relativePath);
//                    return false;
//                }

//                var fullPath = Path.GetFullPath(Path.Combine(_storageSettings.RootPath, relativePath));

//                // Security check to prevent directory traversal
//                if (!fullPath.StartsWith(_storageSettings.RootPath))
//                {
//                    _logger.LogError("Invalid file path attempt: {FilePath}", fullPath);
//                    return false;
//                }

//                return await TryDeleteFileWithRetry(fullPath, fileRecord);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting file by path: {FilePath}", relativePath);
//                return false;
//            }
//            finally
//            {
//                _deleteLock.Release();
//            }
//        }
//        public async Task<bool> DeleteFileByIDAsync(string fileId)
//        {
//            if (string.IsNullOrWhiteSpace(fileId))
//            {
//                _logger.LogWarning("Empty file ID provided for deletion");
//                return false;
//            }

//            await _deleteLock.WaitAsync();
//            try
//            {
//                var fileRecord = await _dbContext.Files.FindAsync(fileId);
//                if (fileRecord == null)
//                {
//                    _logger.LogWarning("File record not found for ID: {FileId}", fileId);
//                    return false;
//                }

//                var fullPath = Path.GetFullPath(Path.Combine(_storageSettings.RootPath, fileRecord.StoragePath));

//                // Security check
//                if (!fullPath.StartsWith(_storageSettings.RootPath))
//                {
//                    _logger.LogError("Invalid file path attempt: {FilePath}", fullPath);
//                    return false;
//                }

//                return await TryDeleteFileWithRetry(fullPath, fileRecord);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting file by ID: {FileId}", fileId);
//                return false;
//            }
//            finally
//            {
//                _deleteLock.Release();
//            }
//        }
//        private async Task<bool> TryDeleteFileWithRetry(string fullPath, StoredFile fileRecord)
//        {
//            for (int attempt = 1; attempt <= MaxRetryAttempts; attempt++)
//            {
//                try
//                {
//                    if (!File.Exists(fullPath))
//                    {
//                        _logger.LogWarning("File not found at path: {FilePath}", fullPath);
//                        await MarkAsDeletedInDatabase(fileRecord);
//                        return true;
//                    }

//                    File.Delete(fullPath);
//                    await MarkAsDeletedInDatabase(fileRecord);

//                    _logger.LogInformation("Successfully deleted file: {FilePath}", fullPath);
//                    return true;
//                }
//                catch (IOException ioEx) when (attempt < MaxRetryAttempts)
//                {
//                    _logger.LogWarning(ioEx, "Attempt {Attempt} failed to delete file {FilePath}", attempt, fullPath);
//                    await Task.Delay(RetryDelayMs);
//                }
//                catch (UnauthorizedAccessException authEx) when (attempt < MaxRetryAttempts)
//                {
//                    _logger.LogWarning(authEx, "Attempt {Attempt} failed due to permissions for {FilePath}", attempt, fullPath);
//                    await Task.Delay(RetryDelayMs);
//                }
//            }


//            return false;
//        }

//        private async Task MarkAsDeletedInDatabase(StoredFile fileRecord)
//        {
//            try
//            {
//                fileRecord.Metadata["Status"] = "Deleted";
//                fileRecord.Metadata["DeletedAt"] = DateTime.UtcNow;
//                await _dbContext.SaveChangesAsync();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Failed to update file record status to deleted for file {FileId}", fileRecord.FileId);
//                throw; // أو يمكنك التعامل مع الخطأ بشكل مختلف حسب متطلباتك
//            }
//        }
//        public async Task<bool> SoftDeleteFileByIDAsync(string fileId)
//        {
//            var fileRecord = await _dbContext.Files.FindAsync(fileId);
//            if (fileRecord == null || fileRecord.IsDeleted)
//                return false;

//            try
//            {
//                fileRecord.MarkAsDeleted();
//                await _dbContext.SaveChangesAsync();

//                var fullPath = Path.Combine(_storageSettings.RootPath, fileRecord.StoragePath);
//                if (File.Exists(fullPath))
//                {
//                    File.Delete(fullPath);
//                }

//                return true;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting file {FileId}", fileId);
//                return false;
//            }
//        }
//    }
//}
using Common.Application.Contracts.interfaces;
using FileStorage.Application.Common.Class;
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Domain;
using FileStorage.Infrastructure.Persistence;
using FileStorage.Infrastructure.Settings.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using static System.Net.WebRequestMethods;

namespace FileStorage.Infrastructure.Service.FileStorage
{
    public class FileDeleteService : IFileDeleteService
    {
        private const int MaxRetryAttempts = 3;
        private const int RetryDelayMs = 100;
        private readonly TimeSpan _deleteLockTimeout = TimeSpan.FromSeconds(5);

        private readonly FileStorageSettings _storageSettings;
        private readonly IAppLogger<FileDeleteService> _logger;
        private readonly FileDbContext _dbContext;
        private readonly SemaphoreSlim _deleteLock = new(1, 1);

        public FileDeleteService(
            FileDbContext dbContext,
            IOptions<FileStorageSettings> storageSettings,
            IAppLogger<FileDeleteService> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _storageSettings = storageSettings?.Value ?? throw new ArgumentNullException(nameof(storageSettings));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        //public async Task<RequestResponse<bool>> DeleteFileByPathAsync(
        //    string relativePath,
        //    string deletedBy ,
        //    FileDeletionReason reason ,
        //    CancellationToken cancellationToken = default)
        //{
        //    if (string.IsNullOrWhiteSpace(relativePath))
        //    {
        //        _logger.LogWarning("Empty file path provided for deletion");
        //        return RequestResponse<bool>.BadRequest("File path cannot be empty");
        //    }

        //    if (!await _deleteLock.WaitAsync(_deleteLockTimeout, cancellationToken))
        //    {
        //        _logger.LogWarning("Timeout waiting for delete lock");
        //        return RequestResponse<bool>.Fail("System busy, please try again later");
        //    }

        //    try
        //    {
        //        var fileRecord = await _dbContext.Files
        //            .FirstOrDefaultAsync(f => f. == relativePath, cancellationToken);

        //        if (fileRecord == null)
        //        {
        //            _logger.LogWarning("File record not found for path: {FilePath}", relativePath);
        //            return RequestResponse<bool>.NotFound("File not found");
        //        }

        //        return await DeleteFileInternalAsync(fileRecord, deletedBy, reason, cancellationToken);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error deleting file by path: {FilePath}", relativePath);
        //        return RequestResponse<bool>.InternalServerError("Failed to delete file");
        //    }
        //    finally
        //    {
        //        _deleteLock.Release();
        //    }
        //}

        public async Task<RequestResponse<bool>> DeleteFileByIDAsync(
            Guid fileId,
            string deletedBy ,
            FileDeletionReason reason ,
            CancellationToken cancellationToken = default)
        {
            if (fileId!=Guid.Empty)
            {
                _logger.LogWarning("Empty file ID provided for deletion");
                return RequestResponse<bool>.BadRequest("File ID cannot be empty");
            }

            if (!await _deleteLock.WaitAsync(_deleteLockTimeout, cancellationToken))
            {
                _logger.LogWarning("Timeout waiting for delete lock");
                return RequestResponse<bool>.Fail("System busy, please try again later");
            }

            try
            {
                var fileRecord = await _dbContext.Files
                    .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

                if (fileRecord == null)
                {
                    _logger.LogWarning("File record not found for ID: {FileId}", fileId);
                    return RequestResponse<bool>.NotFound("File not found");
                }

                return await DeleteFileInternalAsync(fileRecord, deletedBy, reason, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file by ID: {FileId}", fileId);
                return RequestResponse<bool>.InternalServerError("Failed to delete file");
            }
            finally
            {
                _deleteLock.Release();
            }
        }
        public async Task DeleteFilesAsync(
        IReadOnlyCollection<Guid> fileIds,
        string deletedByUserId,
        CancellationToken cancellationToken)
        {
            if (fileIds == null || fileIds.Count == 0)
            {
                _logger.LogWarning("No file IDs provided for deletion by user {UserId}", deletedByUserId);
                return;
            }

            _logger.LogInformation("Deleting {Count} files by user {UserId} for reason {Reason}",
                fileIds.Count, deletedByUserId);

            foreach (var fileId in fileIds)
            {
                var fileRecord = await _dbContext.Files
                    .AsNoTracking()
                    .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

                if (fileRecord == null)
                {
                    _logger.LogWarning("File with ID {FileId} not found. Skipping.", fileId);
                    continue;
                }

                var deleteResult = await DeleteFileInternalAsync(fileRecord, deletedByUserId,FileDeletionReason.UserRequested, cancellationToken);

                if (!deleteResult.IsSuccess)
                {
                    _logger.LogWarning("Failed to delete file {FileId}: {Message}", fileId, deleteResult.Message);
                }
            }

            _logger.LogInformation("File deletion process completed by user {UserId}", deletedByUserId);
        }

        private async Task<RequestResponse<bool>> DeleteFileInternalAsync(
            StoredFile fileRecord,
            string deletedBy,
            FileDeletionReason reason,
            CancellationToken cancellationToken)
        {
            try
            {
                var finalPath = FileHelpers.BuildFinalPath(
                              _storageSettings.RootPath,
                              fileRecord.FolderId,
                              fileRecord.Category,
                              fileRecord.FileId.ToString(),
                              fileRecord.SafeFileName);
                // Security check to prevent directory traversal
                if (!finalPath.StartsWith(Path.GetFullPath(_storageSettings.RootPath)))
                {
                    _logger.LogError("Invalid file path attempt: {FilePath}", finalPath);
                    return RequestResponse<bool>.Unauthorized("Invalid file path");
                }

                // Try to delete physical file
                var fileDeleted = await TryDeletePhysicalFileAsync(finalPath, cancellationToken);

                // Update database records
                await UpdateDatabaseRecordsAsync(fileRecord, deletedBy, reason, fileDeleted, cancellationToken);

                return RequestResponse<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file {FileId}", fileRecord.FileId);
                return RequestResponse<bool>.InternalServerError("Failed to delete file");
            }
        }

        private async Task<bool> TryDeletePhysicalFileAsync(string fullPath, CancellationToken cancellationToken)
        {
            if (!System.IO.File.Exists(fullPath))
            {
                _logger.LogWarning("File not found at path: {FilePath}", fullPath);
                return false;
            }

            for (int attempt = 1; attempt <= MaxRetryAttempts; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    System.IO.File.Delete(fullPath);
                    _logger.LogInformation("Successfully deleted file: {FilePath}", fullPath);
                    return true;
                }
                catch (IOException ioEx) when (attempt < MaxRetryAttempts)
                {
                    _logger.LogWarning(ioEx, "Attempt {Attempt} failed to delete file {FilePath}", attempt, fullPath);
                    await Task.Delay(RetryDelayMs, cancellationToken);
                }
                catch (UnauthorizedAccessException authEx) when (attempt < MaxRetryAttempts)
                {
                    _logger.LogWarning(authEx, "Attempt {Attempt} failed due to permissions for {FilePath}", attempt, fullPath);
                    await Task.Delay(RetryDelayMs, cancellationToken);
                }
            }

            return false;
        }

        private async Task UpdateDatabaseRecordsAsync(
            StoredFile fileRecord,
            string deletedBy,
            FileDeletionReason reason,
            bool fileDeleted,
            CancellationToken cancellationToken)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                // Mark file as deleted
                fileRecord.MarkAsDeleted(deletedBy);

                // Create deletion record
                var deletionRecord = new FileDeletionRecord
                {
                    FileId = fileRecord.FileId,
                    FileName = fileRecord.OriginalFileName,
                    FileSize = fileRecord.FileSize,
                    DeletedBy = deletedBy,
                    Reason = reason
                };

                await _dbContext.FileDeletionRecords.AddAsync(deletionRecord, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public async Task<RequestResponse<bool>> SoftDeleteFileByIDAsync(
            Guid fileId,
            string deletedBy ,
            FileDeletionReason reason ,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var fileRecord = await _dbContext.Files
                    .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

                if (fileRecord == null)
                    return RequestResponse<bool>.NotFound("File not found");

                if (fileRecord.IsDeleted)
                    return RequestResponse<bool>.Success(true); // Already deleted

                using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    // Mark file as deleted
                    fileRecord.MarkAsDeleted(deletedBy);

                    // Create deletion record
                    var deletionRecord = new FileDeletionRecord
                    {
                        FileId = fileRecord.FileId,
                        FileName = fileRecord.OriginalFileName,
                        FileSize = fileRecord.FileSize,
                        DeletedBy = deletedBy,
                        Reason = reason
                    };

                    await _dbContext.FileDeletionRecords.AddAsync(deletionRecord, cancellationToken);
                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return RequestResponse<bool>.Success(true);
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error soft deleting file {FileId}", fileId);
                return RequestResponse<bool>.InternalServerError("Failed to soft delete file");
            }
        }
    }
}
