using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs
{
    /// <summary>
    /// نتيجة عملية رفع الملف
    /// </summary>
    public class FileUploadResultDto
    {
        /// <summary>
        /// معرف الملف الفريد
        /// </summary>
        /// <example>550e8400-e29b-41d4-a716-446655440000</example>
        public string FileId { get; set; }

        /// <summary>
        /// رابط الوصول إلى الملف
        /// </summary>
        /// <example>https://cdn.example.com/uploads/videos/2023-05-15/550e8400-e29b-41d4-a716-446655440000.mp4</example>
        public string FileUrl { get; set; }

        /// <summary>
        /// اسم الملف المخزن
        /// </summary>
        /// <example>550e8400-e29b-41d4-a716-446655440000.mp4</example>
        public string StoredFileName { get; set; }

        /// <summary>
        /// اسم الملف الأصلي
        /// </summary>
        /// <example>lecture-video.mp4</example>
        public string OriginalFileName { get; set; }

        /// <summary>
        /// نوع الملف (MIME type)
        /// </summary>
        /// <example>video/mp4</example>
        public string ContentType { get; set; }

        /// <summary>
        /// حجم الملف بالبايت
        /// </summary>
        /// <example>10485760</example>
        public long FileSize { get; set; }

        /// <summary>
        /// فئة الملف (صورة، فيديو، إلخ)
        /// </summary>
        /// <example>Video</example>
        public string FileCategory { get; set; }

        /// <summary>
        /// تاريخ الرفع
        /// </summary>
        /// <example>2023-05-15T10:30:45Z</example>
        public DateTime UploadDate { get; set; }

        /// <summary>
        /// بيانات إضافية حسب نوع الملف
        /// </summary>
        public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();
    }
}
