using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Domain.Chunked;
using FileStorage.Application.Domain.FileStorage.Application.Domain;
using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{   // Task<RequestResponse<ChunkedUploadSession>> CreateChunkedUploadSessionAsync(
    //     CreateChunkedUploadSessionCommand request, CancellationToken cancellation);

    // Task<RequestResponse<ChunkedUploadSession>> GetChunkedUploadSessionAsync(string sessionId);

    // Task<RequestResponse<bool>> UpdateChunkedUploadSessionAsync(ChunkedUploadSession session);

    // Task<FileUploadResult?> CompleteUploadAsync(string sessionId, string fileId, string expectedHash, CancellationToken cancellationToken);

    // Task<RequestResponse<bool>> MergeChunksAsync(string sessionId);

    // Task<RequestResponse<ChunkedUploadSession>> ResumeChunkedUploadSessionAsync(
    //     string sessionId,
    //     int[] missingChunks);

    // Task<RequestResponse<ChunkUploadResult>> UploadChunkAsync(
    //     string sessionId,
    //     int chunkIndex,
    //     IFormFile chunk,
    //     string chunkHash,
    //     bool isCompressed = false);

    // Task<RequestResponse<bool>> VerifyChunksIntegrity(string sessionId);

    // Task<RequestResponse<bool>> CancelChunkedUploadAsync(string sessionId, CancellationToken cancellationToken = default);
    // Task CleanUpTempFiles(TimeSpan olderThan);
    // Task<RequestResponse<ChunkedUploadSession>> StartChunkedUploadAsync(
    //StartChunkedUploadRequest request,
    //CancellationToken cancellationToken = default);
    // Task<RequestResponse<ChunkedUploadStatus>> GetUploadStatusAsync(string sessionId);
    //public interface IChunkedUploadService
    //{
    //    // Session Management
    //    Task<ChunkedUploadSession> CreateChunkedUploadSessionAsync(
    //        CreateChunkedUploadSessionCommand command,
    //        CancellationToken cancellationToken = default);

    //    Task<ChunkedUploadSession> GetChunkedUploadSessionAsync(
    //        string sessionId,
    //        CancellationToken cancellationToken = default);

    //    Task UpdateChunkedUploadSessionAsync(
    //        ChunkedUploadSession session,
    //        CancellationToken cancellationToken = default);

    //    // Chunk Operations
    //    Task<ChunkUploadResult> UploadChunkAsync(
    //        string sessionId,
    //        int chunkIndex,
    //        IFormFile chunk,
    //        string chunkHash,
    //        bool isCompressed = false,
    //        CancellationToken cancellationToken = default);

    //    Task<bool> VerifyChunksIntegrityAsync(
    //        string sessionId,
    //        CancellationToken cancellationToken = default);

    //    // Upload Completion
    //    Task<FileUploadResult> CompleteUploadAsync(
    //        string sessionId,
    //        string fileId,
    //        string expectedHash,
    //        CancellationToken cancellationToken = default);

    //    Task<bool> MergeChunksAsync(
    //        string sessionId,
    //        CancellationToken cancellationToken = default);

    //    // Status & Control
    //    Task<ChunkedUploadStatus> GetUploadStatusAsync(
    //        string sessionId,
    //        CancellationToken cancellationToken = default);

    //    Task<bool> CancelChunkedUploadAsync(
    //        string sessionId,
    //        CancellationToken cancellationToken = default);

    //    Task<ChunkedUploadSession> ResumeChunkedUploadSessionAsync(
    //        string sessionId,
    //        int[] missingChunks,
    //        CancellationToken cancellationToken = default);

    //    // Cleanup
    //    Task CleanUpTempFilesAsync(
    //        string sessionId,
    //        CancellationToken cancellationToken = default);

    //    Task CleanUpExpiredSessionsAsync(
    //        TimeSpan olderThan,
    //        CancellationToken cancellationToken = default);

    //    // Bulk Operations
    //    Task<BulkUploadResult> UploadMultipleFilesAsync(
    //        List<IFormFile> files,
    //        FileCategory category,
    //        Dictionary<string, object> metadata = null,
    //        CancellationToken cancellationToken = default);
   
        public interface IChunkedUploadService
        {
            // إنشاء جلسة رفع مجزأ
            //Task<ChunkedUploadSession> CreateChunkedUploadSessionAsync(
            //    CreateChunkedUploadSessionCommand command,
            //    CancellationToken cancellationToken = default);

            // الحصول على جلسة رفع
            Task<ChunkedUploadSession> GetChunkedUploadSessionAsync(
                Guid sessionId,
                CancellationToken cancellationToken = default);
        Task<bool> ExtendSessionAsync(Guid sessionId, TimeSpan additionalTime, CancellationToken cancellationToken = default);

            // تحديث جلسة الرفع
            Task <bool> UpdateChunkedUploadSessionAsync(
                Guid sessionId,
                CancellationToken cancellationToken = default);

            // رفع جزء من الملف
            Task<ChunkUploadResult> UploadChunkAsync(
                Guid sessionId,
                int chunkIndex,
                IFormFile chunk,
                string chunkHash,
                bool isCompressed = false,
                CancellationToken cancellationToken = default);

        // إكمال عملية الرفع
        Task<FileUploadResult> CompleteUploadAsync(
   Guid sessionId,
   string expectedHash,
   CancellationToken cancellationToken = default);

            // الحصول على حالة الرفع
            Task<ChunkedUploadStatus> GetUploadStatusAsync(
                Guid sessionId,
                CancellationToken cancellationToken = default);

            // إلغاء عملية الرفع
            Task<bool> CancelChunkedUploadAsync(
                Guid sessionId,
                CancellationToken cancellationToken = default);

            // استئناف جلسة رفع مجزأ
            Task<ChunkedUploadSession> ResumeChunkedUploadSessionAsync(
                Guid sessionId,
                int[] missingChunks,
                CancellationToken cancellationToken = default);

            // التحقق من سلامة الأجزاء
            Task<bool> VerifyChunksIntegrityAsync(
                Guid sessionId,
                CancellationToken cancellationToken = default);

            // تنظيف الملفات المؤقتة
            Task CleanUpTempFilesAsync(
                Guid sessionId,
                FileCategory category,
                CancellationToken cancellationToken = default);

        // تنظيف الجلسات المنتهية
        //Task CleanUpExpiredSessionsAsync(
        //    TimeSpan olderThan,
        //    CancellationToken cancellationToken = default);

        // رفع متعدد للملفات (المحسنة)
       // Task<BulkUploadResult> UploadMultipleFilesAsync(
       //List<IFormFile> files,
       //Guid masterSessionId,
       //CancellationToken cancellationToken = default);
        Task<List<UploadSessionDto>> GetAllActiveUploadSessions(CancellationToken cancellationToken = default);
        Task<MasterUploadSession> CreateMasterUploadSessionAsync(
Guid courseId,
Guid? ownerId,
CancellationToken cancellationToken = default);
        Task<MasterUploadSession> GetMasterUploadSessionAsync(
       Guid masterSessionId,
       CancellationToken cancellationToken = default);
   
        Task CompleteMasterUploadSessionAsync(
        Guid masterSessionId,
        CancellationToken cancellationToken = default);
    //    Task<ChunkedUploadSession> AddFileToMasterSessionAsync(
    //Guid masterSessionId,
    //CreateChunkedUploadSessionCommand command,
    //CancellationToken cancellationToken = default);
    }
    

}
