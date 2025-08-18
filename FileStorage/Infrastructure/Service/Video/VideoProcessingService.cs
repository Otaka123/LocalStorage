//using Common.Application.Contracts.interfaces;
//using FileStorage.Application.Contracts.Enum;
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

//namespace FileStorage.Infrastructure.Service.Video
//{
//    public class VideoProcessingService : IVideoProcessingService
//    {
//        private readonly FileDbContext _fileDbContext;
//        private readonly IAppLogger<VideoProcessingService> _logger;
//        private readonly FileStorageSettings _storageSettings;
//        private const string TempChunksFolder = "temp_chunks";

//        public VideoProcessingService(IOptions< FileStorageSettings> fileStorage ,FileDbContext fileDbContext, IAppLogger<VideoProcessingService> logger)
//        {
//            _storageSettings = fileStorage.Value?? throw new ArgumentNullException(nameof(fileStorage));
//            _fileDbContext = fileDbContext ?? throw new ArgumentNullException(nameof(fileDbContext));
//            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//        }
//        public async Task<RequestResponse<List<VideoTranscodingJob>>> GetPendingTranscodingJobsAsync(int maxJobs = 10)
//        {
//            try
//            {
//                var jobs = await _fileDbContext.TranscodingJobs
//                    .Where(j => j.Status == TranscodingStatus.Queued || j.Status == TranscodingStatus.Processing)
//                    .OrderBy(j => j.CreatedAt)
//                    .Take(maxJobs)
//                    .ToListAsync();

//                return RequestResponse<List<VideoTranscodingJob>>.Success(jobs);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting pending transcoding jobs");
//                return RequestResponse<List<VideoTranscodingJob>>.InternalServerError("Failed to get pending jobs");
//            }
//        }

//        public async Task<RequestResponse<VideoThumbnail>> CreateVideoThumbnailAsync(
//            string videoFileId,
//            string thumbnailPath,
//            int width,
//            int height,
//            TimeSpan captureTime)
//        {
//            try
//            {
//                var thumbnail = new VideoThumbnail
//                {
//                    ThumbnailId = Guid.NewGuid().ToString("N"),
//                    FileId = videoFileId,
//                    ThumbnailPath = thumbnailPath,
//                    Width = width,
//                    Height = height,
//                    CaptureTime = captureTime
//                };

//                await _fileDbContext.VideoThumbnails.AddAsync(thumbnail);
//                await _fileDbContext.SaveChangesAsync();

//                return RequestResponse<VideoThumbnail>.Success(thumbnail);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error creating thumbnail for video {VideoFileId}", videoFileId);
//                return RequestResponse<VideoThumbnail>.InternalServerError("Failed to create thumbnail");
//            }
//        }

//        public async Task<RequestResponse<List<VideoThumbnail>>> GetVideoThumbnailsAsync(string videoFileId)
//        {
//            try
//            {
//                var thumbnails = await _fileDbContext.VideoThumbnails
//                    .Where(t => t.FileId == videoFileId)
//                    .OrderBy(t => t.CaptureTime)
//                    .ToListAsync();

//                return RequestResponse<List<VideoThumbnail>>.Success(thumbnails);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting thumbnails for video {VideoFileId}", videoFileId);
//                return RequestResponse<List<VideoThumbnail>>.InternalServerError("Failed to get thumbnails");
//            }
//        }

//        public async Task<RequestResponse<bool>> DeleteVideoThumbnailAsync(string thumbnailId)
//        {
//            try
//            {
//                var thumbnail = await _fileDbContext.VideoThumbnails
//                    .FirstOrDefaultAsync(t => t.ThumbnailId == thumbnailId);

//                if (thumbnail == null)
//                    return RequestResponse<bool>.NotFound("Thumbnail not found");

//                _fileDbContext.VideoThumbnails.Remove(thumbnail);
//                await _fileDbContext.SaveChangesAsync();

//                // Delete the physical file
//                var fullPath = Path.Combine(_storageSettings.RootPath, thumbnail.ThumbnailPath);
//                if (File.Exists(fullPath))
//                {
//                    File.Delete(fullPath);
//                }

//                return RequestResponse<bool>.Success(true);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting thumbnail {ThumbnailId}", thumbnailId);
//                return RequestResponse<bool>.InternalServerError("Failed to delete thumbnail");
//            }
//        }
//        public async Task<RequestResponse<VideoTranscodingJob>> CreateTranscodingJobAsync(string sourceFileId)
//        {
//            try
//            {
//                var job = new VideoTranscodingJob
//                {
//                    JobId = Guid.NewGuid().ToString("N"),
//                    FileId = sourceFileId,
//                    Status = TranscodingStatus.Queued,
//                    CreatedAt = DateTime.UtcNow
//                };

//                await _fileDbContext.TranscodingJobs.AddAsync(job);
//                await _fileDbContext.SaveChangesAsync();

//                return RequestResponse<VideoTranscodingJob>.Success(job);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error creating transcoding job for file {FileId}", sourceFileId);
//                return RequestResponse<VideoTranscodingJob>.InternalServerError("Failed to create transcoding job");
//            }
//        }

//        public async Task<RequestResponse<VideoTranscodingJob>> GetTranscodingJobAsync(string jobId)
//        {
//            try
//            {
//                var job = await _fileDbContext.TranscodingJobs
//                    .FirstOrDefaultAsync(j => j.JobId == jobId);

//                if (job == null)
//                    return RequestResponse<VideoTranscodingJob>.NotFound("Transcoding job not found");

//                return RequestResponse<VideoTranscodingJob>.Success(job);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting transcoding job {JobId}", jobId);
//                return RequestResponse<VideoTranscodingJob>.InternalServerError("Failed to get transcoding job");
//            }
//        }
//        private Task CleanupTempFilesAsync(string sessionId)
//        {
//            try
//            {
//                var tempRootPath = Path.GetTempPath();
//                var sessionFolderPath = Path.Combine(tempRootPath, TempChunksFolder, sessionId);

//                if (Directory.Exists(sessionFolderPath))
//                {
//                    Directory.Delete(sessionFolderPath, recursive: true);
//                    _logger.LogInformation("Temporary files for session {SessionId} were successfully deleted from {Path}", sessionId, sessionFolderPath);
//                }
//                else
//                {
//                    _logger.LogInformation("No temporary files found for session {SessionId} at path {Path}", sessionId, sessionFolderPath);
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "An error occurred while cleaning up temporary files for session {SessionId}", sessionId);
//            }

//            return Task.CompletedTask;
//        }


//        public async Task<RequestResponse<bool>> UpdateTranscodingJobStatusAsync(string jobId, TranscodingStatus status, string? errorMessage = null)
//        {
//            try
//            {
//                var job = await _fileDbContext.TranscodingJobs
//                    .FirstOrDefaultAsync(j => j.JobId == jobId);

//                if (job == null)
//                    return RequestResponse<bool>.NotFound("Transcoding job not found");

//                job.Status = status;
//                job.ErrorMessage = errorMessage??"";

//                if (status == TranscodingStatus.Completed || status == TranscodingStatus.Failed)
//                {
//                    job.CompletedAt = DateTime.UtcNow;
//                    await CleanupTempFilesAsync(jobId);

//                }

//                await _fileDbContext.SaveChangesAsync();
//                return RequestResponse<bool>.Success(true);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error updating transcoding job {JobId}", jobId);
//                return RequestResponse<bool>.InternalServerError("Failed to update transcoding job");
//            }
//        }
//    }
//}
using Common.Application.Contracts.interfaces;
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

namespace FileStorage.Infrastructure.Service.Video
{
    public class VideoProcessingService : IVideoProcessingService
    {
        private readonly FileDbContext _dbContext;
        private readonly IAppLogger<VideoProcessingService> _logger;
        private readonly FileStorageSettings _storageSettings;
        private const string TempChunksFolder = "temp_chunks";
        private const int DefaultMaxJobs = 10;

        public VideoProcessingService(
            IOptions<FileStorageSettings> storageSettings,
            FileDbContext dbContext,
            IAppLogger<VideoProcessingService> logger)
        {
            _storageSettings = storageSettings?.Value ?? throw new ArgumentNullException(nameof(storageSettings));
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<RequestResponse<List<VideoTranscodingJob>>> GetPendingTranscodingJobsAsync(
            int maxJobs = DefaultMaxJobs,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var jobs = await _dbContext.TranscodingJobs
                    .Where(j => j.Status == TranscodingStatus.Queued || j.Status == TranscodingStatus.Processing)
                    .OrderBy(j => j.CreatedAt)
                    .Take(maxJobs)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                return RequestResponse<List<VideoTranscodingJob>>.Success(jobs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pending transcoding jobs");
                return RequestResponse<List<VideoTranscodingJob>>.InternalServerError(
                    "Failed to get pending transcoding jobs");
            }
        }

        public async Task<RequestResponse<Thumbnail>> CreateVideoThumbnailAsync(
            Guid videoFileId,
            string thumbnailPath,
            int width,
            int height,
            TimeSpan captureTime,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // Validate input parameters
                if (videoFileId == Guid.Empty)
                    return RequestResponse<Thumbnail>.BadRequest("Video file ID is required");

                if (string.IsNullOrWhiteSpace(thumbnailPath))
                    return RequestResponse<Thumbnail>.BadRequest("Thumbnail path is required");

                if (width <= 0 || height <= 0)
                    return RequestResponse<Thumbnail>.BadRequest("Invalid thumbnail dimensions");

                var thumbnail = new Thumbnail
                {
                    ThumbnailId = Guid.NewGuid().ToString("N"),
                    FileId = videoFileId,
                    ThumbnailPath = thumbnailPath,
                    Width = width,
                    Height = height,
                    CreatedAt = DateTime.UtcNow
                };

                await _dbContext.Thumbnails.AddAsync(thumbnail, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);

                return RequestResponse<Thumbnail>.Success(thumbnail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating thumbnail for video {VideoFileId}", videoFileId);
                return RequestResponse<Thumbnail>.InternalServerError("Failed to create video thumbnail");
            }
        }

        public async Task<RequestResponse<List<Thumbnail>>> GetVideoThumbnailsAsync(
            Guid videoFileId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (videoFileId==Guid.Empty)
                    return RequestResponse<List<Thumbnail>>.BadRequest("Video file ID is required");

                var thumbnails = await _dbContext.Thumbnails
                    .Where(t => t.FileId == videoFileId)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                return RequestResponse<List<Thumbnail>>.Success(thumbnails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting thumbnails for video {VideoFileId}", videoFileId);
                return RequestResponse<List<Thumbnail>>.InternalServerError("Failed to get video thumbnails");
            }
        }

        public async Task<RequestResponse<bool>> DeleteVideoThumbnailAsync(
            string thumbnailId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(thumbnailId))
                    return RequestResponse<bool>.BadRequest("Thumbnail ID is required");

                var thumbnail = await _dbContext.Thumbnails
                    .FirstOrDefaultAsync(t => t.ThumbnailId == thumbnailId, cancellationToken);

                if (thumbnail == null)
                    return RequestResponse<bool>.NotFound("Thumbnail not found");

                // Delete physical file first
                var fullPath = Path.Combine(_storageSettings.RootPath, thumbnail.ThumbnailPath);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }

                _dbContext.Thumbnails.Remove(thumbnail);
                await _dbContext.SaveChangesAsync(cancellationToken);

                return RequestResponse<bool>.Success(true, "Thumbnail deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting thumbnail {ThumbnailId}", thumbnailId);
                return RequestResponse<bool>.InternalServerError("Failed to delete video thumbnail");
            }
        }

        public async Task<RequestResponse<VideoTranscodingJob>> CreateTranscodingJobAsync(
            Guid sourceFileId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (sourceFileId==Guid.Empty)
                    return RequestResponse<VideoTranscodingJob>.BadRequest("Source file ID is required");

                var job = new VideoTranscodingJob
                {
                    JobId = Guid.NewGuid().ToString("N"),
                    FileId = sourceFileId,
                    Status = TranscodingStatus.Queued,
                    CreatedAt = DateTime.UtcNow,
                    Updatetime = DateTime.UtcNow
                };

                await _dbContext.TranscodingJobs.AddAsync(job, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);

                return RequestResponse<VideoTranscodingJob>.Success(job);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating transcoding job for file {FileId}", sourceFileId);
                return RequestResponse<VideoTranscodingJob>.InternalServerError("Failed to create transcoding job");
            }
        }

        public async Task<RequestResponse<VideoTranscodingJob>> GetTranscodingJobAsync(
            string jobId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(jobId))
                    return RequestResponse<VideoTranscodingJob>.BadRequest("Job ID is required");

                var job = await _dbContext.TranscodingJobs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(j => j.JobId == jobId, cancellationToken);

                if (job == null)
                    return RequestResponse<VideoTranscodingJob>.NotFound("Transcoding job not found");

                return RequestResponse<VideoTranscodingJob>.Success(job);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting transcoding job {JobId}", jobId);
                return RequestResponse<VideoTranscodingJob>.InternalServerError("Failed to get transcoding job");
            }
        }

        public async Task<RequestResponse<bool>> UpdateTranscodingJobStatusAsync(
            string jobId,
            TranscodingStatus status,
            string? errorMessage = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(jobId))
                    return RequestResponse<bool>.BadRequest("Job ID is required");

                var job = await _dbContext.TranscodingJobs
                    .FirstOrDefaultAsync(j => j.JobId == jobId, cancellationToken);

                if (job == null)
                    return RequestResponse<bool>.NotFound("Transcoding job not found");

                job.Status = status;
                job.ErrorMessage = errorMessage ?? string.Empty;
                job.Updatetime = DateTime.UtcNow;

                if (status == TranscodingStatus.Completed || status == TranscodingStatus.Failed)
                {
                    job.CompletedAt = DateTime.UtcNow;
                    await CleanupTempFilesAsync(jobId);
                }

                await _dbContext.SaveChangesAsync(cancellationToken);
                return RequestResponse<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating transcoding job {JobId}", jobId);
                return RequestResponse<bool>.InternalServerError("Failed to update transcoding job");
            }
        }

        private async Task CleanupTempFilesAsync(string sessionId)
        {
            try
            {
                var tempRootPath = Path.GetTempPath();
                var sessionFolderPath = Path.Combine(tempRootPath, TempChunksFolder, sessionId);

                if (Directory.Exists(sessionFolderPath))
                {
                    await Task.Run(() => Directory.Delete(sessionFolderPath, recursive: true));
                    _logger.LogInformation("Deleted temporary files for session {SessionId}", sessionId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up temporary files for session {SessionId}", sessionId);
            }
        }
    }
}