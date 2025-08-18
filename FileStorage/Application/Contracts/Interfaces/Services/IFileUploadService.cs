using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Application.Contracts.Enum;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{
     public interface IFileUploadService
    {
        /// <summary>
        /// Uploads a single file with optional folder structure and metadata
        /// </summary>
        /// <param name="file">The file to upload</param>
        /// <param name="info">Optional folder structure information</param>
        /// <param name="metadata">Optional file metadata</param>
        /// <param name="category">Optional file category (will be auto-detected if not specified)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Upload result with file information</returns>
        //       Task<FileUploadResult> UploadAsync(
        //Stream fileStream,
        //string originalFileName,
        //string contentType,
        //string relativePath,
        //FileCategory category,
        //CancellationToken cancellationToken = default);

        /// <summary>
        /// Uploads multiple files with optional folder structure and metadata
        /// </summary>
        /// <param name="files">List of files to upload</param>
        /// <param name="info">Optional folder structure information</param>
        /// <param name="metadata">Optional metadata to apply to all files</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of upload results</returns>
        Task<FileUploadResult> UploadFileAsync(
          IFormFile file,
        Guid folderid // يحتوي على CourseName و CategoryName
        );
        Task<IEnumerable<FileUploadResult>> UploadMultipleFilesAsync(
                List<IFormFile> files,
                Guid folderid,
                CancellationToken cancellationToken = default);

            /// <summary>
            /// Performs parallel upload of multiple files with progress tracking
            /// </summary>
            /// <param name="files">List of file upload requests</param>
            /// <param name="maxParallelism">Maximum degree of parallelism</param>
            /// <param name="cancellationToken">Cancellation token</param>
            /// <returns>Parallel upload result with success/failure information</returns>
            Task<ParallelUploadResult> ParallelUploadAsync(
                List<FileUploadRequest> files,
                 Guid folderid,
                int maxParallelism = 4,
                CancellationToken cancellationToken = default);

            /// <summary>
            /// Generates a safe file name using GUID
            /// </summary>
            /// <param name="originalFileName">Original file name</param>
            /// <returns>Generated safe file name</returns>

            /// <summary>
            /// Gets the folder path for a specific file category
            /// </summary>
            /// <param name="category">File category</param>
            /// <returns>Folder path string</returns>
        }
    
    //public interface IFileUploadService
    //{
    //    Task<RequestResponse<FileUploadResult>> UploadFileAsync(
    //        IFormFile file,
    //        FileCategory category,
    //        Dictionary<string, object>? metadata = null);
    //    Task<RequestResponse<FileUploadResult>> UploadFileAsync(
    //  IFormFile file,
    //  FolderStracture? info, // يحتوي على CourseName و CategoryName
    //  Dictionary<string, object>? metadata = null);
    //    string GenerateSafeFileName(string originalFileName);
    //    string GetFolderPath(FileCategory category);
    //    Task<RequestResponse<FileUploadResult>> UploadFileAsync(
    //   IFormFile file,
    //   Dictionary<string, object>? metadata = null);
    //    Task<RequestResponse<List<FileUploadResult>>> UploadMultipleFilesAsync(
    //List<IFormFile> files,
    //Dictionary<string, object>? metadata = null);
    //    Task<RequestResponse<List<FileUploadResult>>> UploadMultipleFilesAsync(
    //List<IFormFile> files,
    //FolderStracture? info,
    //Dictionary<string, object>? metadata = null);
    //    Task<RequestResponse<ParallelUploadResult>> ParallelUploadAsync(
    //List<FileUploadRequest> files,
    //int maxParallelism = 4,
    //CancellationToken cancellationToken = default);
    //}
}
