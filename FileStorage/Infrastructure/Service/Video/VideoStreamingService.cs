//using Common.Application.Contracts.interfaces;
//using FileStorage.Application.Common;
//using FileStorage.Application.Contracts.DTOs;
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
//    public class VideoStreamingService: IVideoStreamingService
//    {
//        private const int BufferSize = 81920;
//        private readonly FileDbContext _fileDbContext;
//        private readonly IAppLogger<VideoStreamingService> _logger;
//        private readonly FileStorageSettings _storageSettings;

//        public VideoStreamingService(
//      FileDbContext fileDbContext,
//      IAppLogger<VideoStreamingService> logger,
//      IOptions<FileStorageSettings> storageSettings)
//        {
//            _fileDbContext = fileDbContext ?? throw new ArgumentNullException(nameof(fileDbContext));
//            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//            _storageSettings = storageSettings?.Value ?? throw new ArgumentNullException(nameof(storageSettings));
//        }


//        public async Task<RequestResponse<VideoStreamingResult>> StreamVideoAsync(
//         string fileId,
//         string? quality = null,
//         CancellationToken cancellationToken = default)
//        {
//            try
//            {
//                var fileEntity = await _fileDbContext.Files
//                    .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

//                if (fileEntity == null || !fileEntity.ContentType.StartsWith("video/"))
//                    return RequestResponse<VideoStreamingResult>.NotFound("Video file not found");


//                var fullPath = Path.Combine(_storageSettings.RootPath, fileEntity.StoragePath);

//                if (!File.Exists(fullPath))
//                    return RequestResponse<VideoStreamingResult>.NotFound("Physical video file not found");

//                var stream = new FileStream(
//                    fullPath,
//                    FileMode.Open,
//                    FileAccess.Read,
//                    FileShare.Read,
//                    BufferSize,
//                    FileOptions.Asynchronous);

//                //var metadata = new Dictionary<string, object>
//                //{
//                //    //["Duration"] = fileEntity.Metadata.GetTimeSpan("Duration"),
//                //    ["Quality"] = quality ?? "original",
//                //    ["UploadDate"] = fileEntity.UploadDate.ToString("u"),
//                //    ["OriginalFileName"] = fileEntity.OriginalFileName
//                //};

//                var result = new VideoStreamingResult
//                {
//                    FileId = fileId,
//                    File = stream,
//                    ContentType = fileEntity.ContentType,
//                    FileSize = fileEntity.FileSize,
//                    OriginalFileName = fileEntity.OriginalFileName,
//                    UploadDate = fileEntity.UploadDate,
//                    SupportsRangeProcessing = true,
//                    VideoQuality = quality ?? "original",
//                };

//                return RequestResponse<VideoStreamingResult>.Success(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error streaming video {FileId}", fileId);
//                return RequestResponse<VideoStreamingResult>.InternalServerError("Failed to stream video");
//            }
//        }
//        public async Task<RequestResponse<VideoInfoDto>> GetVideoInfoAsync(string fileId)
//        {
//            try
//            {
//                var fileEntity = await _fileDbContext.Files
//                    .FirstOrDefaultAsync(f => f.FileId == fileId);

//                if (fileEntity == null || !fileEntity.ContentType.StartsWith("video/"))
//                    return RequestResponse<VideoInfoDto>.NotFound("Video file not found");

//                var alternativeFiles = await _fileDbContext.Files
//                    .Where(f => f.OriginalFileId == fileId || f.FileId == fileId)
//                    .ToListAsync();

//                //var qualities = alternativeFiles
//                //    .Where(f => f.Metadata != null)
//                //    .Select(f => new VideoQualityOption
//                //    {
//                //        Quality = f.Metadata.GetString("VideoQuality", "original"),
//                //        StreamUrl = $"/api/videos/stream/{f.FileId}?quality={f.Metadata.GetString("VideoQuality")}",
//                //        ContentType = f.ContentType
//                //    })
//                //    .Where(q => !string.IsNullOrEmpty(q.Quality))
//                //    .ToList();

//                //if (!qualities.Any(q => q.Quality.Equals("original", StringComparison.OrdinalIgnoreCase)))
//                //{
//                //    qualities.Insert(0, new VideoQualityOption
//                //    {
//                //        Quality = "original",
//                //        StreamUrl = $"/api/videos/stream/{fileEntity.FileId}",
//                //        ContentType = fileEntity.ContentType
//                //    });
//                //}

//                var result = new VideoInfoDto
//                {
//                    FileId = fileId,
//                    Title = fileEntity.OriginalFileName,
//                    //Description = fileEntity.Metadata.GetString("Description"),
//                    //Duration = fileEntity.Metadata.GetTimeSpan("Duration"),
//                    //ThumbnailUrl = fileEntity.Metadata.GetString("ThumbnailUrl"),
//                    //AvailableQualities = qualities,
//                    //Metadata = fileEntity.Metadata?.ToDictionary(
//                    //    kvp => kvp.Key,
//                    //    kvp => kvp.Value?.ToString() ?? string.Empty) ?? new()
//                };

//                return RequestResponse<VideoInfoDto>.Success(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting video info {FileId}", fileId);
//                return RequestResponse<VideoInfoDto>.InternalServerError("Failed to get video info");
//            }
//        }
//        //private async Task<string> ResolveVideoQualityPath(StoredFile fileEntity, string? quality)
//        //{
//        //    if (string.IsNullOrEmpty(quality) || quality.Equals("original", StringComparison.OrdinalIgnoreCase))
//        //        return fileEntity.FilePath;

//        //    var alternativeFiles = await _fileDbContext.Files
//        //        .Where(f => f.OriginalFileId == fileEntity.FileId)
//        //        .ToListAsync();

//        //    var matchedFile = alternativeFiles.FirstOrDefault(f =>
//        //        f.Metadata.GetString("VideoQuality").Equals(quality, StringComparison.OrdinalIgnoreCase));

//        //    return matchedFile?.FilePath ?? fileEntity.FilePath;

//    }

//}
using Common.Application.Common;
using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.File.Result;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Domain;
using FileStorage.Infrastructure.Persistence;
using FileStorage.Infrastructure.Settings.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;

namespace FileStorage.Infrastructure.Service.Video
{
    public class VideoStreamingService : IVideoStreamingService
    {
        private const int BufferSize = 81920;
        private readonly FileDbContext _fileDbContext;
        private readonly IAppLogger<VideoStreamingService> _logger;
        private readonly FileStorageSettings _storageSettings;

        public VideoStreamingService(
            FileDbContext fileDbContext,
            IAppLogger<VideoStreamingService> logger,
            IOptions<FileStorageSettings> storageSettings)
        {
            _fileDbContext = fileDbContext;
            _logger = logger;
            _storageSettings = storageSettings.Value;
        }

        //public async Task<FileStreamResponse> StreamVideoAsync(
        //    string fileId,
        //    string? quality = null,
        //    RangeItemHeaderValue? range = null,
        //    CancellationToken cancellationToken = default)
        //{
        //    var fileEntity = await GetVideoFileAsync(fileId, cancellationToken);
        //    var fullPath = GetFullFilePath(fileEntity);

        //    ValidateFileExists(fullPath);

        //    var (stream, isPartial, actualRange) = await CreateFileStreamAsync(
        //        fullPath,
        //        range,
        //        cancellationToken);

        //    return CreateResponse(
        //        stream,
        //        fileEntity,
        //        isPartial,
        //        actualRange);
        //}

        private async Task<StoredFile> GetVideoFileAsync(
            Guid fileId,
            CancellationToken cancellationToken)
        {
            var fileEntity = await _fileDbContext.Files
                .AsNoTracking()
                .FirstOrDefaultAsync(f =>
                    f.FileId == fileId &&
                    f.ContentType.StartsWith("video/"),
                    cancellationToken);

            return fileEntity ?? throw new FileNotFoundException("Video file not found");
        }

        //private string GetFullFilePath(StoredFile fileEntity)
        //{
        //    return Path.Combine(_storageSettings.RootPath, fileEntity.StoragePath);
        //}

        //private void ValidateFileExists(string fullPath)
        //{
        //    if (!File.Exists(fullPath))
        //    {
        //        throw new FileNotFoundException("Physical video file not found");
        //    }
        //}

        //private async Task<(FileStream stream, bool isPartial, RangeItemHeaderValue? range)>
        //    CreateFileStreamAsync(
        //        string fullPath,
        //        RangeItemHeaderValue? range,
        //        CancellationToken cancellationToken)
        //{
        //    var fileInfo = new FileInfo(fullPath);
        //    var fileLength = fileInfo.Length;

        //    if (range == null)
        //    {
        //        return (new FileStream(
        //            fullPath,
        //            FileMode.Open,
        //            FileAccess.Read,
        //            FileShare.Read,
        //            BufferSize,
        //            FileOptions.Asynchronous | FileOptions.SequentialScan),
        //            false,
        //            null);
        //    }

        //    var (start, end) = CalculateRange(range, fileLength);
        //    var stream = new FileStream(
        //        fullPath,
        //        FileMode.Open,
        //        FileAccess.Read,
        //        FileShare.Read,
        //        BufferSize,
        //        FileOptions.Asynchronous | FileOptions.SequentialScan);

        //    await SeekToPositionAsync(stream, start, cancellationToken);

        //    return (stream, true, new RangeItemHeaderValue(start, end));
        //}

        //private (long start, long end) CalculateRange(
        //    RangeItemHeaderValue range,
        //    long fileLength)
        //{
        //    var start = range.From ?? 0;
        //    var end = range.To ?? fileLength - 1;

        //    if (start < 0 || end >= fileLength)
        //    {
        //        throw new ArgumentOutOfRangeException(
        //            $"Invalid range request: {range.From}-{range.To}");
        //    }

        //    return (start, end);
        //}

        //private async Task SeekToPositionAsync(
        //    FileStream stream,
        //    long position,
        //    CancellationToken cancellationToken)
        //{
        //    if (stream.Position != position)
        //    {
        //        await Task.Run(() => stream.Seek(position, SeekOrigin.Begin),
        //            cancellationToken);
        //    }
        //}

        private FileStreamResponse CreateResponse(
            FileStream stream,
            StoredFile fileEntity,
            bool isPartial,
            RangeItemHeaderValue? range)
        {
            var lastModified = new DateTimeOffset(fileEntity.UploadDate);
            var eTag = GenerateETag(stream);

            return isPartial
                ? FileStreamResponse.CreatePartial(
                    stream,
                    fileEntity.OriginalFileName,
                    fileEntity.ContentType,
                    null,
                    fileEntity.FileSize,
                    lastModified,
                    eTag)
                : new FileStreamResponse(
                    stream,
                    fileEntity.OriginalFileName,
                    fileEntity.ContentType,
                    fileEntity.FileSize,
                    lastModified,
                    eTag);
        }
        //public string GenerateETag(string filePath)
        //{
        //    var fileInfo = new FileInfo(filePath);

        //    if (!fileInfo.Exists)
        //        throw new FileNotFoundException("File not found for ETag generation.", filePath);

        //    var size = fileInfo.Length;
        //    var lastModifiedTicks = fileInfo.LastWriteTimeUtc.Ticks;

        //    var rawTag = $"{size}-{lastModifiedTicks}";
        //    var base64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(rawTag));

        //    return $"\"{base64}\""; // ETag يجب أن يكون بين علامات اقتباس
        //}

        public string GenerateETag(FileStream stream)
        {
            // تأكد أن الملف يمكنه إعطاؤك معلومات الحجم والتاريخ
            var fileInfo = new FileInfo(stream.Name);

            if (!fileInfo.Exists)
                throw new FileNotFoundException("File not found for ETag generation.", stream.Name);

            var size = stream.Length;
            var lastModifiedTicks = fileInfo.LastWriteTimeUtc.Ticks;

            var rawTag = $"{size}-{lastModifiedTicks}";
            var base64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(rawTag));

            return $"\"{base64}\""; // يجب أن يكون محاطًا بعلامات اقتباس حسب الـ HTTP Spec
        }

        private string GetFullFilePath(StoredFile fileEntity, string? quality = null)
        {
            var directory = Path.GetDirectoryName(fileEntity.finalPath)!;
            var fileName = Path.GetFileName(fileEntity.finalPath);

            if (!string.IsNullOrEmpty(quality))
            {
                // مثال: /videos/720p/video.mp4
                directory = Path.Combine(directory, quality);
            }

            var fullPath = Path.Combine(_storageSettings.RootPath, directory, fileName);
            return fullPath;
        }
        public async Task<VideoInfoDto> GetVideoInfoAsync(Guid fileId, CancellationToken cancellationToken = default)
        {
            var fileEntity = await _fileDbContext.Files
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);
            if (fileEntity == null || !fileEntity.ContentType.StartsWith("video/"))
            {
                throw new FileNotFoundException("Video file not found");
            }
            return new VideoInfoDto
            {
                FileId = fileEntity.FileId.ToString(),
                Title = fileEntity.OriginalFileName,

            };
        }
        public async Task<FileStreamResponse> StreamVideoAsync(
          Guid fileId,
          string? quality = null,
         RangeItemHeaderValue? range = null,
          CancellationToken cancellationToken = default)
        {
            // 1. جلب بيانات الملف من قاعدة البيانات
            var fileEntity = await GetVideoFileAsync(fileId, cancellationToken)
                ?? throw new FileNotFoundException("Video file not found.");

            // 2. تحديد المسار بناءً على الجودة
            var fullPath = GetFullFilePath(fileEntity, quality);

            // 3. fallback للمسار الأصلي إذا لم توجد الجودة المطلوبة
            if (!File.Exists(fullPath))
                fullPath = GetFullFilePath(fileEntity);

            // 4. تحقق من وجود الملف

            // 5. تحويل Range من ASP.NET إلى النوع المخصص
            var customRange = MapRange(range);

            // 6. توليد Stream مناسب للـ Range
            (FileStream stream, bool isPartial, RangeItemHeaderValue? actualRange) =
                await CreateFileStreamAsync(fullPath, customRange, cancellationToken);

            // 7. بناء الاستجابة
            return CreateResponse(stream, fileEntity, isPartial, actualRange);
        }

        // ✅ محول من نوع Range الخاص بـ ASP.NET إلى النوع الداخلي لديك
        private RangeItemHeaderValue? MapRange(RangeItemHeaderValue? range)
        {
            if (range == null) return null;

            return new RangeItemHeaderValue( range.From, range.To);
         
        }

        // ✅ يفترض أن هذه الدالة تنشئ Stream جزئي أو كامل حسب الـ Range
        private async Task<(FileStream Stream, bool IsPartial, RangeItemHeaderValue? ActualRange)>
            CreateFileStreamAsync(string fullPath, RangeItemHeaderValue? range, CancellationToken cancellationToken)
        {
            var fileInfo = new FileInfo(fullPath);
            var totalLength = fileInfo.Length;

            long from = 0;
            long to = totalLength - 1;

            bool isPartial = false;

            if (range?.From != null)
            {
                from = range.From.Value;
                isPartial = true;
            }

            if (range?.To != null)
            {
                to = range.To.Value;
                isPartial = true;
            }

            long length = to - from + 1;

            var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 81920, useAsync: true);
            fs.Seek(from, SeekOrigin.Begin);

            var partialRange = isPartial
                ? new RangeItemHeaderValue(range.From,range.To)
                : null;

            return (fs, isPartial, partialRange);
        }

        // ➕ تعريفات وهمية لباقي الدوال المطلوبة
        //private string GetFullFilePath(StoredFile fileEntity, string? quality = null)
        //{
        //    var directory = Path.GetDirectoryName(fileEntity.FilePath)!;
        //    var fileName = Path.GetFileName(fileEntity.FilePath);

        //    if (!string.IsNullOrWhiteSpace(quality))
        //        directory = Path.Combine(directory, quality);

        //    return Path.Combine(_storageSettings.RootPath, directory, fileName);
        //}

      

        //private Task<StoredFile?> GetVideoFileAsync(string fileId, CancellationToken cancellationToken)
        //{
        //    // هنا من المفترض أن تستدعي قاعدة البيانات
        //    throw new NotImplementedException();
        //}

        //private FileStreamResponse CreateResponse(
        //    FileStream stream,
        //    StoredFile fileEntity,
        //    bool isPartial,
        //    RangeItemHeaderValue? actualRange)
        //{
        //    // توليد استجابة (status code + headers + stream)
        //    throw new NotImplementedException();
        //}


    }

}