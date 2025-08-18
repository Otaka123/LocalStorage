// FileTypeSystem.cs
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Contracts.Extensions;
using System;
using System.Linq;

namespace FileStorage.Application.Contracts
{
    /// <summary>
    /// نظام متكامل لإدارة أنواع الملفات يجمع بين التصنيف الوظيفي والنوع التقني
    /// </summary>
    public class FileTypeSystem
    {
        public FileCategory Category { get; }
        public MediaType MediaType { get; }
        public string PrimaryMimeType => MediaType.Value;
        public string[] SupportedMimeTypes => MediaType.MimeTypes.ToArray();
        public long TotalFileSize { get; set; } // الحجم الكلي للملف، يمكن تحديثه حسب الحاجة
        public bool RequiresChunkedValidation =>
     Category == FileCategory.Video ||
     Category == FileCategory.Material ||
     TotalFileSize > 100 * 1024 * 1024; // 100MB
        public FileTypeSystem(string fileExtension, string? mimeType = null)
        {
            MediaType = MediaType.FromExtension(fileExtension);

            if (mimeType != null && !MediaType.SupportsMimeType(mimeType))
                throw new ArgumentException($"MIME type '{mimeType}' doesn't match extension '{fileExtension}'");

            Category = DetermineCategory(fileExtension, MediaType);
        }

        private FileCategory DetermineCategory(string fileExtension, MediaType mediaType)
        {
            return mediaType switch
            {
                _ when mediaType == MediaType.Image => FileCategory.Image,
                _ when mediaType == MediaType.Video => FileCategory.Video,
                _ when mediaType == MediaType.Audio => FileCategory.Audio,
                _ when mediaType == MediaType.Pdf => FileCategory.Material,
                _ when mediaType == MediaType.Word => FileCategory.Material,
                _ when mediaType == MediaType.Excel => FileCategory.Material,
                _ when mediaType == MediaType.PowerPoint => FileCategory.Material,
                _ when mediaType == MediaType.Archive => FileCategory.Archive,
                _ when mediaType == MediaType.Text => FileCategory.Text,
                _ => FileCategory.Attachment
            };
        }


        public void ValidateFileSize(long fileSize)
        {
            var maxSize = Category.GetMaxFileSize(); // الآن ستعمل بشكل صحيح
            if (fileSize > maxSize)
                throw new InvalidOperationException($"File size exceeds maximum allowed size of {maxSize / (1024 * 1024)}MB");
        }
    }
}