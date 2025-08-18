using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Download;
using FileStorage.Application.Contracts.DTOs.File.Resalt;
using FileStorage.Application.Contracts.DTOs.File.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{
    public interface IFileDownloadService
    {
        //Task<RequestResponse<Stream>> GetFileStreamAsync(
        //   string relativePath,
        //   CancellationToken cancellationToken = default);
        //Task<RequestResponse<DownloadResult>> DownloadAsync(
        //    string fileId,
        //    CancellationToken cancellationToken = default);
        //Task<RequestResponse<FileInfoDto>> GetFileInfoAsync(string fileId);
        //Task<RequestResponse<FileExistenceResult>> FileExistsAsync(string fileId);
        //string GenerateFileUrl(string filePath);

        Task<bool> IsImageFileAsync(Guid fileId, CancellationToken cancellationToken = default);
        Task<bool> IsVideoFileAsync(Guid fileId, CancellationToken cancellationToken = default);

        Task<bool> IsAudioFileAsync(Guid fileId, CancellationToken cancellationToken = default);

        Task<bool> FileExistsAsync(Guid fileId, CancellationToken cancellationToken = default);

        //Task<bool> IsFileOwnedByUserAsync(Guid fileId, string userId, CancellationToken cancellationToken = default);
        Task<string?> GeneratePreSignedUrlAsync(
          Guid fileId,
          DateTime expiration,
          string? contentType = null
        );

        Task<FileExistenceResult?> FileExistsAsync(Guid fileId);

       

        //Task<Stream?> GetFileStreamAsync(
        //    string relativePath,
        //    CancellationToken cancellationToken = default);
        Task<FileStreamResponse?> GetFileStreamAsync(
           Guid fileId,
           string? rangeHeader = null,
           CancellationToken cancellationToken = default);
        Task<DownloadResult?> DownloadAsync(
            Guid fileId,
            CancellationToken cancellationToken = default);
        Task<FileInfoDto?> GetFileInfoAsync(Guid fileId);
        /// <summary>
        /// يقوم بتنزيل عدة ملفات كمضغوط ZIP مع التتبع الكامل للعملية
        /// </summary>
        /// <param name="fileIds">قائمة معرّفات الملفات</param>
        /// <param name="zipFileName">اسم ملف ZIP (اختياري)</param>
        /// <param name="cancellationToken">رمز الإلغاء</param>
        /// <returns>نتيجة عملية التنزيل أو null في حالة الفشل</returns>
        Task<DownloadMultipleFilesResult> DownloadMultipleFilesAsZipAsync(
            IEnumerable<Guid> fileIds,
            string zipFileName = "download.zip",
            CancellationToken cancellationToken = default);
        //Task<StorageUsageInfo> GetStorageUsageAsync(GetFileStorageUsageQuery query);

    }
}
