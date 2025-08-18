using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs
{
    public sealed record FileUploadResult:FileBase
    {
        public string StoredFileName { get; init; }
        public string FilePath { get; init; }
        public string FileUrl { get; init; }
        public FileCategory FileCategory { get; init; }
        public DateTime UploadDate { get; init; }= DateTime.UtcNow;
        public string ContentType { get; init; }
        public bool IsPreviewable { get; init; }
        public string StoragePath { get; init; }

        public string HumanReadableFileSize { get; init; }
        // منشئ أساسي بدون معلمات لتفادي المشاكل
        public FileUploadResult() { }

        // منشئ كامل للمساعدة في إنشاء الكائنات
        public FileUploadResult(
            string fileId,
            string originalFileName,
            string storedFileName,
            string filePath,
            string fileUrl,
            string contentType,
            long fileSizeInBytes,
            FileCategory fileCategory,
            DateTime uploadDate,
            string mediatype,
            string storagePath,
            bool isPreviewable
            )
        {
            FileId = fileId;
            OriginalFileName = originalFileName;
            StoredFileName = storedFileName;
            FilePath = filePath;
            FileUrl = fileUrl;
            ContentType = contentType;
            FileSize = fileSizeInBytes;
            HumanReadableFileSize = GetHumanReadableFileSize();
            FileCategory = fileCategory;
            UploadDate = uploadDate;
            //MediaType = mediatype;
            StoragePath = storagePath;
            IsPreviewable = isPreviewable;
        }

    

        public string GetHumanReadableFileSize()
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            int order = 0;
            double len = FileSize;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}
