using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs
{
    /// <summary>
    /// معلومات الملف الأساسية مع بيانات إضافية للعرض
    /// </summary>
    public class FileInfoDto
    {
        /// <summary>
        /// معرف الملف الفريد (GUID)
        /// </summary>
        /// <example>550e8400-e29b-41d4-a716-446655440000</example>
        [Required]
        public string FileId { get; set; }

        /// <summary>
        /// اسم الملف الأصلي
        /// </summary>
        /// <example>lecture-video.mp4</example>
        [Required]
        public string OriginalFileName { get; set; }

        /// <summary>
        /// اسم الملف المخزن
        /// </summary>
        /// <example>550e8400-e29b-41d4-a716-446655440000.mp4</example>
        public string StoredFileName { get; set; }

        /// <summary>
        /// مسار الملف النسبي
        /// </summary>
        /// <example>videos/2023-05-15/550e8400-e29b-41d4-a716-446655440000.mp4</example>
        [Required]
        public string RelativePath { get; set; }

        /// <summary>
        /// نوع الملف (MIME type)
        /// </summary>
        /// <example>video/mp4</example>
        [Required]
        public string ContentType { get; set; }

        /// <summary>
        /// حجم الملف بالبايت
        /// </summary>
        /// <example>11005874</example>
        [Range(0, long.MaxValue)]
        public long FileSizeInBytes { get; set; }

        /// <summary>
        /// حجم الملف (مقروء بواسطة الإنسان)
        /// </summary>
        /// <example>10.5 MB</example>
        public string FileSizeHumanReadable =>
            FileSizeInBytes switch
            {
                < 1024 => $"{FileSizeInBytes} B",
                < 1048576 => $"{FileSizeInBytes / 1024.0:0.##} KB",
                < 1073741824 => $"{FileSizeInBytes / 1048576.0:0.##} MB",
                _ => $"{FileSizeInBytes / 1073741824.0:0.##} GB"
            };

        /// <summary>
        /// أيقونة الملف حسب النوع
        /// </summary>
        /// <example>fa-file-video</example>
        public string FileIcon => ContentType switch
        {
            string ct when ct.StartsWith("video/") => "fa-file-video",
            string ct when ct.StartsWith("audio/") => "fa-file-audio",
            string ct when ct.StartsWith("image/") => "fa-file-image",
            "application/pdf" => "fa-file-pdf",
            string ct when ct.Contains("word") => "fa-file-word",
            string ct when ct.Contains("excel") => "fa-file-excel",
            string ct when ct.Contains("powerpoint") => "fa-file-powerpoint",
            _ => "fa-file"
        };

        /// <summary>
        /// تاريخ الإنشاء
        /// </summary>
        /// <example>2023-05-15T10:30:45Z</example>
        [Required]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// تاريخ آخر تعديل
        /// </summary>
        /// <example>2023-05-15T10:30:45Z</example>
        public DateTime? LastModified { get; set; }

        /// <summary>
        /// رابط تحميل الملف
        /// </summary>
        /// <example>https://cdn.example.com/uploads/videos/2023-05-15/550e8400-e29b-41d4-a716-446655440000.mp4</example>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// رابط معاينة الملف (إن وجد)
        /// </summary>
        /// <example>https://cdn.example.com/previews/550e8400-e29b-41d4-a716-446655440000.jpg</example>
        public string PreviewUrl { get; set; }

        /// <summary>
        /// حالة الملف
        /// </summary>
        /// <example>Processed</example>
        public FileStatus Status { get; set; } = FileStatus.Uploaded;

        /// <summary>
        /// بيانات وصفية إضافية
        /// </summary>
        /// <example>{ "duration": "00:45:30", "resolution": "1920x1080" }</example>
        public Dictionary<string, object> Metadata { get; set; } = new();

        /// <summary>
        /// نوع الملف التقني
        /// </summary>
        public string MediaType { get; set; }

        /// <summary>
        /// هل يمكن معاينة الملف؟
        /// </summary>
        public bool IsPreviewable { get; set; }
    }
}
