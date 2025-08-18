using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{
    public interface IVideoProcessingService
    {
        /// <summary>
        /// Retrieves a list of pending transcoding jobs
        /// </summary>
        /// <param name="maxJobs">Maximum number of jobs to retrieve (default: 10)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of pending transcoding jobs</returns>
        Task<RequestResponse<List<VideoTranscodingJob>>> GetPendingTranscodingJobsAsync(
            int maxJobs = 10,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a video thumbnail record
        /// </summary>
        /// <param name="videoFileId">ID of the video file</param>
        /// <param name="thumbnailPath">Path to the thumbnail file</param>
        /// <param name="width">Thumbnail width in pixels</param>
        /// <param name="height">Thumbnail height in pixels</param>
        /// <param name="captureTime">Time in the video where thumbnail was captured</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Created thumbnail record</returns>
        Task<RequestResponse<Thumbnail>> CreateVideoThumbnailAsync(
            Guid videoFileId,
            string thumbnailPath,
            int width,
            int height,
            TimeSpan captureTime,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all thumbnails for a video file
        /// </summary>
        /// <param name="videoFileId">ID of the video file</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of video thumbnails</returns>
        Task<RequestResponse<List<Thumbnail>>> GetVideoThumbnailsAsync(
            Guid videoFileId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a video thumbnail
        /// </summary>
        /// <param name="thumbnailId">ID of the thumbnail to delete</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if deletion was successful</returns>
        Task<RequestResponse<bool>> DeleteVideoThumbnailAsync(
            string thumbnailId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a new video transcoding job
        /// </summary>
        /// <param name="sourceFileId">ID of the source file to transcode</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Created transcoding job</returns>
        Task<RequestResponse<VideoTranscodingJob>> CreateTranscodingJobAsync(
            Guid sourceFileId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a transcoding job by ID
        /// </summary>
        /// <param name="jobId">ID of the transcoding job</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Transcoding job details</returns>
        Task<RequestResponse<VideoTranscodingJob>> GetTranscodingJobAsync(
            string jobId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the status of a transcoding job
        /// </summary>
        /// <param name="jobId">ID of the job to update</param>
        /// <param name="status">New status</param>
        /// <param name="errorMessage">Optional error message if job failed</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if update was successful</returns>
        Task<RequestResponse<bool>> UpdateTranscodingJobStatusAsync(
            string jobId,
            TranscodingStatus status,
            string? errorMessage = null,
            CancellationToken cancellationToken = default);
    }
    

}
