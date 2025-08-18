
using FileStorage.Application.Common.Class;
using FileStorage.Application.Common.Events;
using FileStorage.Application.Common.Extensions;
using FileStorage.Application.Contracts;
using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Contracts.Extensions;
using FileStorage.Application.Contracts.Interfaces;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Domain;
using FileStorage.Application.Domain.Chunked;
using FileStorage.Application.Domain.FileStorage.Application.Domain;
using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
using FileStorage.Infrastructure.Persistence;
using FileStorage.Infrastructure.Settings.Storage;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace FileStorage.Infrastructure.Service.Chunked
{
    public class ChunkedUploadService : IChunkedUploadService
    {
        private const int BufferSize = 81920;
        //private const string TempChunksFolder = "chunked_uploads";
        private readonly IFileStorageService _storageService;
        private readonly FileDbContext _fileDbContext;
        private readonly FileStorageSettings _storageSettings;
        private readonly ILogger<ChunkedUploadService> _logger;
        private readonly IMediator _mediator;
        private static readonly SemaphoreSlim _fileLock = new(1, 1);
        private readonly IFileSignatureValidator _fileSignature;
        private readonly IStoredFileRepository _repository;

        public ChunkedUploadService(
            IFileSignatureValidator fileSignature,
            IFileStorageService storageService,
            FileDbContext fileDbContext,
            ILogger<ChunkedUploadService> logger,
            IMediator mediator,
            IStoredFileRepository repository,
            IOptions<FileStorageSettings> fileStorageSettings)
        {
            _repository = repository;
            _fileSignature = fileSignature;
            _storageService = storageService;
            _fileDbContext = fileDbContext ?? throw new ArgumentNullException(nameof(fileDbContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
            _storageSettings = fileStorageSettings?.Value ?? throw new ArgumentNullException(nameof(fileStorageSettings));
        }

       
       
        public async Task<ChunkedUploadSession> GetChunkedUploadSessionAsync(
            Guid sessionId,
            CancellationToken cancellationToken = default)
        {
            var session = await _fileDbContext.ChunkedUploadSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId, cancellationToken);

            return session ?? throw new KeyNotFoundException($"Upload session {sessionId} not found");
        }

        public async Task<bool> UpdateChunkedUploadSessionAsync(
            Guid sessionId,
            CancellationToken cancellationToken = default)
        {
            ChunkedUploadSession session = null;
            session = await GetChunkedUploadSessionAsync(sessionId,cancellationToken);
            if (session.ExpiresAt < DateTime.UtcNow)
            {
                await CleanUpTempFilesAsync(session.SessionId, session.Category, cancellationToken);
                throw new InvalidOperationException("Session expired");
            }

            session.LastModified = DateTime.UtcNow;
            _fileDbContext.ChunkedUploadSessions.Update(session);
            var isupdate = await _fileDbContext.SaveChangesAsync(cancellationToken);
            return isupdate > 0;
        }
        public ChunkUploadResult CreateUploadResult(ChunkedUploadSession session, int chunkIndex, long chunkSize)
        {
            return new ChunkUploadResult
            {
                SessionId = session.SessionId,
                ChunkIndex = chunkIndex,
                ChunkSize = chunkSize,
                UploadedChunks = session.UploadedChunks,
                RemainingChunks = session.TotalChunks - session.UploadedChunks,
                ProgressPercentage = (double)session.UploadedChunks / session.TotalChunks * 100,
                IsComplete = session.Status == UploadStatus.ReadyToMerge
            };
        }

        //public async Task<ChunkedUploadSession> CreateChunkedUploadSessionAsync(
        // CreateChunkedUploadSessionCommand command,
        // CancellationToken cancellationToken = default)
        //{
        //    cancellationToken.ThrowIfCancellationRequested();

        //    if (command.TotalFileSize <= 0)
        //        throw new ArgumentException("File size must be greater than zero");

        //    if (command.TotalChunks <= 0)
        //        throw new ArgumentException("Total chunks must be greater than zero");

        //    if (string.IsNullOrWhiteSpace(command.OriginalFileName))
        //        throw new ArgumentException("File name cannot be empty");


        //    var safeFileName = FileHelpers.GenerateSafeFileName(command.OriginalFileName);
        //    var extension = Path.GetExtension(command.OriginalFileName)?.TrimStart('.').ToLowerInvariant() ?? "bin"; // ✅
        //    var type = new FileTypeSystem(extension, command.ContentType);

        //    Guid fileId = Guid.NewGuid();
        //    StoredFile file = new StoredFile(fileId, command.CourseId, command.OriginalFileName, command.ContentType, command.TotalFileSize, safeFileName, extension, type.Category);
        //    await _fileDbContext.Files.AddAsync(file, cancellationToken);

        //    // 1) إنشاء الجلسة الأولية
        //    var session = new ChunkedUploadSession
        //    {
        //        OriginalFileName = command.OriginalFileName,
        //        ContentType = command.ContentType ?? "application/octet-stream",
        //        TotalFileSize = command.TotalFileSize,
        //        TotalChunks = command.TotalChunks,
        //        CourseId = command.CourseId,
        //        RelativePath = "temp",
        //        FileId= fileId,// أو أي قيمة مبدئية غير فارغة
        //        Category=type.Category,
        //        SafeFileName= safeFileName,
        //    };

        //    // 2) حفظ الجلسة لاستخراج SessionId
        //    await _fileDbContext.ChunkedUploadSessions.AddAsync(session, cancellationToken);
        //    await _fileDbContext.SaveChangesAsync(cancellationToken);

        //    // 3) إنشاء مجلد مؤقت باستخدام SessionId فقط (بدون safeFileName)
        //    var folderPath = FileHelpers.GetTempFolderPath(
        //        courseId: command.CourseId,
        //        category: session.Category,
        //        Sessionid: session.SessionId);

        //    Directory.CreateDirectory(folderPath); // تأكد من إنشاء المجلد فعليًا

        //    session.RelativePath = folderPath;

        //    // 4) حفظ المسار بعد التحديث
        //    await _fileDbContext.SaveChangesAsync(cancellationToken);

        //    // 5) نشر الحدث
        //    await _mediator.Publish(new ChunkedUploadSessionCreatedEvent(
        //        session.SessionId,
        //        session.OriginalFileName,
        //        session.TotalFileSize), cancellationToken);

        //    return session;
        //}

        public async Task<ChunkUploadResult> UploadChunkAsync(
        Guid sessionId,
        int chunkIndex,
        IFormFile chunk,
        string chunkHash,
        bool isCompressed = false,
        CancellationToken cancellationToken = default)
        {

            if (chunk == null || chunk.Length == 0)
                throw new ArgumentException("Chunk file is empty", nameof(chunk));

            if (string.IsNullOrWhiteSpace(chunkHash))
                throw new ArgumentException("Chunk hash is required", nameof(chunkHash));

            if (chunkIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(chunkIndex), "Chunk index cannot be negative");

            // ✅ تحميل الجلسة من قاعدة البيانات
            var session = await GetChunkedUploadSessionAsync(sessionId, cancellationToken)
                ?? throw new KeyNotFoundException($"Session {sessionId} not found");

            // ✅ التحقق من انتهاء الجلسة
            if (session.ExpiresAt < DateTime.UtcNow)
            {
                await CleanUpTempFilesAsync(session.SessionId, session.Category, cancellationToken);
                throw new InvalidOperationException("Session expired");
            }

            if (chunkIndex >= session.TotalChunks)
                throw new ArgumentOutOfRangeException(nameof(chunkIndex), "Chunk index exceeds total chunks");

            // ✅ التحقق من تكرار رفع نفس القطعة
            var existingChunk = await _fileDbContext.ChunkedUploadChunks
                .FirstOrDefaultAsync(c => c.SessionId == session.SessionId && c.ChunkIndex == chunkIndex, cancellationToken);

            if (existingChunk != null)
            {
                _logger.LogWarning("Chunk {ChunkIndex} already uploaded for session {SessionId}", chunkIndex, sessionId);
                return CreateUploadResult(session, chunkIndex, chunk.Length);
            }

            // ✅ تجهيز المسار الكامل لحفظ القطعة
            var chunkFileName = $"{chunkIndex}.chunk";
            var chunkFolderPath = Path.Combine(_storageSettings.TempPath, session.RelativePath);
            var chunkFullPath = Path.Combine(chunkFolderPath, chunkFileName);

            Directory.CreateDirectory(chunkFolderPath);

            // ✅ التحقق من صحة البيانات عبر الـ Hash
            await using (var stream = chunk.OpenReadStream())
            {
                var computedHash = FileHelpers.ComputeSha256Hash(stream);
                if (!computedHash.Equals(chunkHash, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Chunk hash verification failed");
            }

            try
            {
                // ✅ كتابة البيانات للقرص
                if (isCompressed)
                {
                    await using var compressedStream = new GZipStream(File.Create(chunkFullPath), CompressionMode.Compress);
                    await chunk.CopyToAsync(compressedStream, cancellationToken);
                }
                else
                {
                    await using var fileStream = new FileStream(
                        chunkFullPath,
                        FileMode.Create,
                        FileAccess.Write,
                        FileShare.None,
                        bufferSize: 81920,
                        FileOptions.Asynchronous);
                    await chunk.CopyToAsync(fileStream, cancellationToken);
                }

                // ✅ حفظ بيانات القطعة في قاعدة البيانات
                var chunkEntity = new ChunkedUploadChunk
                {
                    SessionId = session.SessionId,
                    
                    ChunkIndex = chunkIndex,
                    ChunkSize = chunk.Length,
                    ChunkHash = chunkHash,
                    FilePath = chunkFullPath,
                    UploadedAt = DateTime.UtcNow
                };

                await _fileDbContext.ChunkedUploadChunks.AddAsync(chunkEntity, cancellationToken);

                // ✅ تحديث حالة الجلسة
                session.UploadedChunks += 1;
                session.Status = session.UploadedChunks == session.TotalChunks
                    ? UploadStatus.ReadyToMerge
                    : UploadStatus.InProgress;
                if (chunkIndex != session.UploadedChunks-1)
                {
                    throw new InvalidOperationException($"Unexpected chunk index. Expected {session.UploadedChunks} but got {chunkIndex}");
                }
                await _fileDbContext.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Session {0} – received chunk {1}/{2}",
    sessionId, chunkIndex, session.TotalChunks);
                return CreateUploadResult(session, chunkIndex, chunk.Length);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to upload chunk {ChunkIndex} for session {SessionId}", chunkIndex, sessionId);

                if (File.Exists(chunkFullPath))
                    await FileHelpers.TryDeleteAsync(chunkFullPath);

                throw;
            }
        }

        public async Task<FileUploadResult> CompleteUploadAsync(
    Guid sessionId,
    string expectedHash,
    CancellationToken cancellationToken = default)
        {
            var session = await _fileDbContext.ChunkedUploadSessions
                .Include(s => s.Chunks)
                .FirstOrDefaultAsync(s => s.SessionId == sessionId, cancellationToken)
                ?? throw new KeyNotFoundException($"Session {sessionId} not found");

            if (session.Chunks == null || !session.Chunks.Any())
                throw new InvalidOperationException("No chunks found for this session");

            // ✅ توليد SafeFileName و FinalPath
            var safeFileName = FileHelpers.GenerateSafeFileName(session.OriginalFileName);
            var finalPath = FileHelpers.BuildFinalPath(
                _storageSettings.RootPath,
                session.CourseId,
                session.Category,
              session.FileId.ToString(),
                safeFileName);

            Directory.CreateDirectory(Path.GetDirectoryName(finalPath)!);

            await _fileLock.WaitAsync(cancellationToken);

            try
            {

                await using (var outputStream = new FileStream(
        finalPath,
        FileMode.Create,
        FileAccess.Write,
        FileShare.None,
        BufferSize,
        FileOptions.Asynchronous))
                {
                    for (int i = 0; i < session.TotalChunks; i++)
                    {
                        if (session.UploadedChunks != session.TotalChunks)
                            throw new InvalidOperationException("Upload is not complete. Some chunks are missing.");

                        var chunkFolderPath = Path.Combine(_storageSettings.TempPath, session.RelativePath);

                        var chunkPath = Path.Combine(chunkFolderPath, $"{i}.chunk");

                        if (!File.Exists(chunkPath))
                            throw new FileNotFoundException($"Missing chunk file: {chunkPath}");

                        await using (var chunkStream = new FileStream(
                            chunkPath,
                            FileMode.Open,
                            FileAccess.Read,
                            FileShare.Read,
                            BufferSize,
                            FileOptions.Asynchronous))
                        {
                            await chunkStream.CopyToAsync(outputStream, BufferSize, cancellationToken);
                        }

                        File.Delete(chunkPath); // حذف كل Chunk بعد دمجه
                    }
                }

                //// ✅ التحقق من Hash الملف النهائي
                //var actualHash = await FileHelpers.ComputeFileHashAsync(finalPath);
                //if (!string.Equals(actualHash, expectedHash, StringComparison.OrdinalIgnoreCase))
                //    throw new InvalidDataException("File hash verification failed");

                if (Directory.Exists(session.RelativePath))
                    Directory.Delete(session.RelativePath, true);



                await using var finalStream = File.OpenRead(finalPath);
                var fileTypeInfo = _fileSignature.DetectFileType(finalStream); // يستخدم stream مباشرة
                var file = await _fileDbContext.Files
             .FirstOrDefaultAsync(s => s.FileId == session.FileId, cancellationToken)
             ?? throw new KeyNotFoundException($"File  {session.FileId} not found");
                //var storedFile = new StoredFile(session.FileId, session.CourseId, session.OriginalFileName, fileTypeInfo.MimeType, session.TotalFileSize, safeFileName, fileTypeInfo.Extension, fileTypeInfo.Category);
                file.FinalizeUploadDetails(fileTypeInfo.MimeType, fileTypeInfo.Extension, fileTypeInfo.Category);
                finalStream.Position = 0; // إعادة تعيين المؤشر
                var result = await _storageService.SaveFinalFileAsync(finalStream, file.OriginalFileName, file.ContentType, file.FileSize, file.FolderId, file.Category, file.FileId);
                string relativepath = FileHelpers.BuildRelativePath(session.CourseId, session.Category,session.FileId.ToString() ,session.SafeFileName);
                session.MarkAsCompleted(relativepath, safeFileName);
                _fileDbContext.ChunkedUploadSessions.Remove(session);
                await _fileDbContext.SaveChangesAsync(cancellationToken);

                return result;
            }
            finally
            {
                _fileLock.Release();

                // حذف الملف المؤقت بعد الدمج (اختياري إذا تم نسخه إلى التخزين النهائي)
                if (File.Exists(finalPath))
                    await FileHelpers.TryDeleteAsync(finalPath);
            }
        }

        private async Task CleanUpSessionFilesAsync(ChunkedUploadSession session, CancellationToken cancellationToken)
        {
            try
            {
                // حذف جميع القطع المرتبطة بالجلسة
                var chunks = await _fileDbContext.ChunkedUploadChunks
                    .Where(c => c.SessionId == session.SessionId)
                    .ToListAsync(cancellationToken);

                foreach (var chunk in chunks)
                {
                    var chunkPath = Path.Combine(_storageSettings.TempPath, chunk.FilePath);
                    await FileHelpers.TryDeleteAsync(chunkPath);
                }

                // حذف الجلسة من قاعدة البيانات
                _fileDbContext.ChunkedUploadChunks.RemoveRange(chunks);
                _fileDbContext.ChunkedUploadSessions.Remove(session);
                await _fileDbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up files for expired session {SessionId}", session.SessionId);
            }
        }


        public async Task<ChunkedUploadStatus> GetUploadStatusAsync(
            Guid sessionId,
            CancellationToken cancellationToken = default)
        {
            var session = await _fileDbContext.ChunkedUploadSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId, cancellationToken)
                ?? throw new KeyNotFoundException($"Upload session {sessionId} not found");

            return new ChunkedUploadStatus
            {
                SessionId = session.SessionId,
                UploadedChunks = session.UploadedChunks,
                TotalChunks = session.TotalChunks,
                Status = session.Status,
                StartedAt = session.StartedAt,
                LastActivity = session.LastModified ?? session.StartedAt,
                ProgressPercentage = CalculateProgress(session.UploadedChunks, session.TotalChunks),
                FileName = session.OriginalFileName,
                FileSize = session.TotalFileSize
            };
        }

        public async Task<bool> CancelChunkedUploadAsync(
            Guid sessionId,
            CancellationToken cancellationToken = default)
        {
            await _fileLock.WaitAsync(cancellationToken);
            try
            {
                var session = await _fileDbContext.ChunkedUploadSessions
                    .FirstOrDefaultAsync(s => s.SessionId == sessionId, cancellationToken)
                    ?? throw new KeyNotFoundException($"Session {sessionId} not found");

                session.Status = UploadStatus.Canceled;
                session.LastModified = DateTime.UtcNow;
                _fileDbContext.ChunkedUploadSessions.Update(session);

                var tempFolder = FileHelpers.GetTempFolderPath(
          courseId: session.CourseId,
          category: session.Category,
          Sessionid: session.SessionId);

                if (Directory.Exists(tempFolder))
                {
                    try
                    {
                        Directory.Delete(tempFolder, true);
                        _logger.LogInformation("Deleted temp files for session {SessionId}", sessionId);
                    }
                    catch (IOException ex)
                    {
                        _logger.LogWarning(ex, "Failed to delete temp files for session {SessionId}", sessionId);
                        throw;
                    }
                }

                await _fileDbContext.SaveChangesAsync(cancellationToken);
                await _mediator.Publish(new UploadCancelledEvent(sessionId), cancellationToken);

                return true;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task<ChunkedUploadSession> ResumeChunkedUploadSessionAsync(
            Guid sessionId,
            int[] missingChunks,
            CancellationToken cancellationToken = default)
        {
            var session = await _fileDbContext.ChunkedUploadSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId, cancellationToken)
                ?? throw new KeyNotFoundException($"Session {sessionId} not found");

            session.MissingChunks = missingChunks;
            session.Status = UploadStatus.Resuming;
            session.LastModified = DateTime.UtcNow;

            _fileDbContext.ChunkedUploadSessions.Update(session);
            await _fileDbContext.SaveChangesAsync(cancellationToken);

            return session;
        }

        public async Task<bool> VerifyChunksIntegrityAsync(
            Guid sessionId,
            CancellationToken cancellationToken = default)
        {
            var session = await _fileDbContext.ChunkedUploadSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId, cancellationToken)
                ?? throw new KeyNotFoundException($"Session {sessionId} not found");

            var tempFolder = FileHelpers.GetTempFolderPath(
                   courseId: session.CourseId,
                   category: session.Category,
                   Sessionid: session.SessionId);
            if (!Directory.Exists(tempFolder))
                throw new DirectoryNotFoundException("Temporary chunks folder not found");

            var chunkFiles = Directory.GetFiles(tempFolder, "*.chunk")
                .OrderBy(f => int.Parse(Path.GetFileNameWithoutExtension(f)))
                .ToList();

            if (chunkFiles.Count != session.TotalChunks)
                throw new InvalidOperationException("Missing some chunks");

            foreach (var chunkFile in chunkFiles)
            {
                await using var stream = File.OpenRead(chunkFile);
                var computedHash = FileHelpers.ComputeSha256Hash(stream);
                var chunkIndex = int.Parse(Path.GetFileNameWithoutExtension(chunkFile));
                var expectedHash = session.ChunkHashes[chunkIndex];

                if (!computedHash.Equals(expectedHash, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"Chunk {Path.GetFileName(chunkFile)} integrity check failed");
            }

            return true;
        }

        public async Task CleanUpTempFilesAsync(
            Guid sessionId,
            FileCategory category,
            CancellationToken cancellationToken = default)
        {
            var session = await _fileDbContext.ChunkedUploadSessions
             .FirstOrDefaultAsync(s => s.SessionId == sessionId, cancellationToken)
             ?? throw new KeyNotFoundException($"Session {sessionId} not found");
            var tempFolderPath = FileHelpers.GetTempFolderPath(session.CourseId, category, sessionId);

            if (!Directory.Exists(tempFolderPath))
                return;

            try
            {
                Directory.Delete(tempFolderPath, true);
                _logger.LogInformation("Cleaned up temp files for session {SessionId}", sessionId);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clean up temp files for session {SessionId}", sessionId);
                throw;
            }
        }

        //public async Task CleanUpExpiredSessionsAsync(
        //    TimeSpan olderThan,
        //    CancellationToken cancellationToken = default)
        //{
        //    var tempRoot = Path.Combine(Path.GetTempPath(), TempChunksFolder);
        //    if (!Directory.Exists(tempRoot))
        //        return;

        //    foreach (var sessionDir in Directory.GetDirectories(tempRoot))
        //    {
        //        try
        //        {
        //            var dirInfo = new DirectoryInfo(sessionDir);
        //            if (DateTime.UtcNow - dirInfo.LastWriteTimeUtc > olderThan)
        //            {
        //                Directory.Delete(sessionDir, true);
        //                _logger.LogInformation("Cleaned up expired session directory {Directory}", sessionDir);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogWarning(ex, "Failed to clean up expired session directory {Directory}", sessionDir);
        //        }
        //    }
        //}

       
        private static string BuildDynamicFolderPath(List<string> segments, string fileCategory)
        {
            segments = segments
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(SanitizePathSegment)
                .ToList();

            segments.Add(fileCategory.ToLower());

            return Path.Combine(segments.ToArray());
        }
        private static string SanitizePathSegment(string input)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            return string.Concat(input.Where(c => !invalidChars.Contains(c))).Trim();
        }
   

        private static double CalculateProgress(int uploaded, int total)
        {
            return total > 0 ? Math.Round((double)uploaded / total * 100, 2) : 0;
        }

        public async Task<MasterUploadSession> CreateMasterUploadSessionAsync(
    Guid courseId,
    Guid? ownerId,
    CancellationToken cancellationToken = default)
        {
            var masterSession = new MasterUploadSession
            {
                CourseId = courseId,
                OwnerUserId = ownerId.ToString()??null, // يمكن تعيينه لاحقًا

            };

         

            await _fileDbContext.MasterUploadSessions.AddAsync(masterSession, cancellationToken);
            await _fileDbContext.SaveChangesAsync(cancellationToken);

            return masterSession;
        }

        public async Task<MasterUploadSession> GetMasterUploadSessionAsync(
            Guid masterSessionId,
            CancellationToken cancellationToken = default)
        {
            return await _fileDbContext.MasterUploadSessions
                .Include(ms => ms.UploadSessions)
                .FirstOrDefaultAsync(ms => ms.Id == masterSessionId, cancellationToken)
                ?? throw new KeyNotFoundException($"Master session {masterSessionId} not found");
        }

        //public async Task<ChunkedUploadSession> AddFileToMasterSessionAsync(
        //    Guid masterSessionId,
        //    CreateChunkedUploadSessionCommand command,
        //    CancellationToken cancellationToken = default)
        //{
        //    var masterSession = await GetMasterUploadSessionAsync(masterSessionId, cancellationToken);

        //    // إنشاء جلسة الرفع الفردية
        //    var session = await CreateChunkedUploadSessionAsync(command, cancellationToken);

        //    // ربط الجلسة الفردية بالجلسة الرئيسية
        //    session.MasterUploadSessionId = masterSession.Id;
        //    masterSession.UploadSessions.Add(session);

        //    await _fileDbContext.SaveChangesAsync(cancellationToken);

        //    return session;
        //}

        public async Task CompleteMasterUploadSessionAsync(
            Guid masterSessionId,
            CancellationToken cancellationToken = default)
        {
            var masterSession = await GetMasterUploadSessionAsync(masterSessionId, cancellationToken);

            if (masterSession.UploadSessions.Any(s => !s.IsComplete))
            {
                throw new InvalidOperationException("Not all files have been uploaded completely");
            }

            masterSession.Status = UploadStatus.Completed;
            masterSession.CompletedAt = DateTime.UtcNow;

            await _fileDbContext.SaveChangesAsync(cancellationToken);

            await _mediator.Publish(new MasterUploadCompletedEvent(masterSessionId), cancellationToken);
        }
        public async Task<FileUploadResult> UploadSmallFileDirectlyAsync(
    IFormFile file,
    //FileCategory category,
    Guid masterSessionId,
    CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("الملف فارغ");

            MasterUploadSession masterSession = null;
            if (masterSessionId!=Guid.Empty)
            {
                masterSession = await GetMasterUploadSessionAsync(masterSessionId, cancellationToken);
            }
            if(masterSession==null)
            {
                throw new ArgumentNullException(nameof(masterSession), "masterSession cannot be null");
            }

            // توليد معرف فريد للملف
            

            // استخراج معلومات النوع والامتداد
            using var stream = file.OpenReadStream();
            var detectionResult = _fileSignature.DetectFileType(stream)
                                ?? throw new InvalidOperationException("لم يتم التعرف على نوع الملف");

            var safeFileName = FileHelpers.GenerateSafeFileName(file.FileName);

            StoredFile storedFile = new StoredFile(masterSession.CourseId,file.FileName, detectionResult.MimeType, detectionResult.FileSize, safeFileName, detectionResult.Extension, detectionResult.Category);






            // 7. حفظ البيانات في قاعدة البيانات مع التعامل مع التكرار
            bool isSaved = await _repository.AddAsync(storedFile);
            if (!isSaved)
                if (!isSaved)
                    throw new DataException("Failed to save file metadata after multiple retries");

            var finalPath = FileHelpers.BuildFinalPath(_storageSettings.RootPath,masterSession.CourseId, detectionResult.Category,storedFile.FileId.ToString(), safeFileName);

            // تأكد من أن المجلد موجود
            var fullDirectory = Path.GetDirectoryName(finalPath);
            if (!Directory.Exists(fullDirectory))
                Directory.CreateDirectory(fullDirectory);

            // حفظ الملف في المسار النهائي
            using (var targetStream = new FileStream(finalPath, FileMode.Create, FileAccess.Write))
            {
                stream.Seek(0, SeekOrigin.Begin); // تأكد من بداية الملف
                await stream.CopyToAsync(targetStream, cancellationToken);
            }

            // إنشاء كيان StoredFile أو النتيجة الراجعة
         

            return new FileUploadResult
            {
                FileId = storedFile.FileId.ToString(),
                OriginalFileName = storedFile.OriginalFileName,
                FilePath = finalPath,
                FileSize = storedFile.FileSize,
                ContentType = storedFile.ContentType,
                FileCategory = storedFile.Category,
                UploadDate = storedFile.UploadDate,
            };
        }

    //    public async Task<BulkUploadResult> UploadMultipleFilesAsync(
    //List<IFormFile> files,
    //Guid masterSessionId,
    //CancellationToken cancellationToken = default)
    //    {
    //        if (files == null || !files.Any())
    //            throw new ArgumentException("No files provided");

    //        MasterUploadSession masterSession = null;
    //        if (masterSessionId ==Guid.Empty )
    //        {
    //            throw new ArgumentException("No masterSessionId provided");

    //        }
    //        masterSession = await GetMasterUploadSessionAsync(masterSessionId, cancellationToken);

    //        const int chunkSizeThreshold = 10 * 1024 * 1024; // 10MB
    //        var results = new List<FileUploadResult>();
    //        var failedUploads = new List<FailedUpload>();

    //        var maxParallelUploads = Math.Min(Environment.ProcessorCount * 2, 8);
    //        var throttler = new SemaphoreSlim(maxParallelUploads);

    //        var uploadTasks = files.Select(async file =>
    //        {
    //            await throttler.WaitAsync(cancellationToken);
    //            try
    //            {
    //                FileUploadResult result;
    //                ChunkedUploadSession session = null;

    //                if (file.Length > chunkSizeThreshold)
    //                {
    //                    // إنشاء جلسة رفع مجزأ
    //                    var sessionCommand = new CreateChunkedUploadSessionCommand
    //                    {
    //                        OriginalFileName = file.FileName,
    //                        TotalFileSize = file.Length,
    //                        TotalChunks = (int)Math.Ceiling((double)file.Length / (5 * 1024 * 1024)), // 5MB chunks
    //                        ContentType = file.ContentType,
    //                        CourseId = masterSession.CourseId // مثال لاستخدام بيانات من الجلسة الرئيسية
    //                    };

    //                    if (masterSession != null)
    //                    {
    //                        session = await AddFileToMasterSessionAsync(masterSession.Id, sessionCommand, cancellationToken);
    //                    }
    //                    else
    //                    {
    //                        session = await CreateChunkedUploadSessionAsync(sessionCommand, cancellationToken);
    //                    }

    //                    result = await ProcessChunkedUploadAsync(session, file, cancellationToken);
    //                }
    //                else
    //                {
    //                    result = await UploadSmallFileDirectlyAsync(file,masterSessionId, cancellationToken);
    //                }

    //                if (result != null)
    //                {
    //                    lock (results)
    //                    {
    //                        results.Add(result);
    //                    }
    //                }
    //            }
    //            catch (Exception ex)
    //            {
    //                lock (failedUploads)
    //                {
    //                    failedUploads.Add(new FailedUpload
    //                    {
    //                        FileName = file.FileName,
    //                        ErrorMessage = ex.Message,
    //                    });
    //                }
    //                _logger.LogWarning(ex, "Failed to upload file: {FileName}", file.FileName);
    //            }
    //            finally
    //            {
    //                throttler.Release();
    //            }
    //        });

    //        await Task.WhenAll(uploadTasks);

    //        // إذا كانت هناك جلسة رئيسية، نتحقق من اكتمالها
    //        if (masterSession != null && !masterSession.UploadSessions.Any(s => !s.IsComplete))
    //        {
    //            await CompleteMasterUploadSessionAsync(masterSession.Id, cancellationToken);
    //        }

    //        return new BulkUploadResult
    //        {
    //            SuccessfulUploads = results,
    //            FailedUploads = failedUploads,
    //            TotalFiles = files.Count,
    //            TotalSize = files.Sum(f => f.Length),
    //            CompletedAt = DateTime.UtcNow,
    //        };
    //    }
      

        private async Task<FileUploadResult> ProcessChunkedUploadAsync(
            ChunkedUploadSession session,
            IFormFile file,
            CancellationToken cancellationToken)
        {
            const int chunkSize = 5 * 1024 * 1024; // 5MB لكل جزء

            // رفع كل الأجزاء
            for (int i = 0; i < session.TotalChunks; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var chunkStart = i * chunkSize;
                var currentChunkSize = (int)Math.Min(chunkSize, file.Length - chunkStart);

                await using var chunkStream = new MemoryStream(currentChunkSize);
                await file.CopyToAsync(chunkStream, cancellationToken);
                chunkStream.Position = 0;

                var chunkHash = FileHelpers.ComputeSha256Hash(chunkStream);
                chunkStream.Position = 0;

                var formFile = new FormFile(
                    chunkStream,
                    0,
                    currentChunkSize,
                    $"{i}",
                    $"{file.FileName}.part{i}")
                {
                    Headers = new HeaderDictionary(),
                    ContentType = file.ContentType
                };

                await UploadChunkAsync(
                    session.SessionId,
                    i,
                    formFile,
                    chunkHash,
                    cancellationToken: cancellationToken);
            }
            if(session.UploadedChunks < session.TotalChunks)
            {
                throw new InvalidOperationException("Not all chunks were uploaded successfully");
            }
          
            // إكمال الرفع
            await using var fileStream = file.OpenReadStream();
            var fileHash = FileHelpers.ComputeSha256Hash(fileStream);

            return await CompleteUploadAsync(
                session.SessionId,
                fileHash,
                cancellationToken);
        }
        public async Task<bool> ExtendSessionAsync(Guid sessionId, TimeSpan additionalTime, CancellationToken cancellationToken = default)
        {
            var session = await _fileDbContext.ChunkedUploadSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId, cancellationToken)
                ?? throw new KeyNotFoundException($"Session {sessionId} not found");

            if (session.ExpiresAt < DateTime.UtcNow)
            {
                await CleanUpTempFilesAsync(session.SessionId, session.Category, cancellationToken);
                throw new InvalidOperationException("Cannot extend an expired session.");
            }

            session.ExpiresAt = session.ExpiresAt.Value.Add(additionalTime);
            session.LastModified = DateTime.UtcNow;

            _fileDbContext.ChunkedUploadSessions.Update(session);
            var affected = await _fileDbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Session {SessionId} extended by {AdditionalTime}. New expiry: {NewExpiry}", sessionId, additionalTime, session.ExpiresAt);

            return affected > 0;
        }
        public async Task<List<UploadSessionDto>> GetAllActiveUploadSessions( CancellationToken cancellationToken = default)
        {

            var session = await _fileDbContext.ChunkedUploadSessions.Where(s => s.ExpiresAt > DateTime.UtcNow).Select(s => new UploadSessionDto
            {
                SessionId = s.SessionId,
                FileId = s.FileId ,
                FileName = s.OriginalFileName,
                ExpiresAt = s.ExpiresAt ?? DateTime.UtcNow.AddHours(2)
            }).ToListAsync(cancellationToken)?? throw new KeyNotFoundException($"Session not found");


            return session;


        }
        public async Task<List<UploadSessionDto>> GetAllActiveUploadSessionsByFoldeID(Guid FolderId,CancellationToken cancellationToken = default)
        {

            var session = await _fileDbContext.ChunkedUploadSessions.Where(s => s.CourseId== FolderId).Select(s => new UploadSessionDto
            {
                SessionId = s.SessionId,
                FileId = s.FileId,
                FileName = s.OriginalFileName,
                ExpiresAt = s.ExpiresAt ?? DateTime.UtcNow.AddHours(2)
            }).ToListAsync(cancellationToken) ?? throw new KeyNotFoundException($"Session not found");


            return session;


        }


    }
}