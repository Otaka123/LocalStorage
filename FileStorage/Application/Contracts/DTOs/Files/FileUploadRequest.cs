using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace FileStorage.Application.Contracts.DTOs.Files
{
    /// <summary>
    /// نموذج طلب رفع الملف يحتوي على بيانات الملف الأساسية وبيانات إضافية
    /// </summary>
    public class FileUploadRequest
    {
        /// <summary>
        /// تيار محتوى الملف (مطلوب)
        /// </summary>
        /// <example>[ملف ثنائي]</example>
        [Required]
        public Stream FileStream { get; set; }

        /// <summary>
        /// اسم الملف الأصلي مع الامتداد (مطلوب)
        /// </summary>
        /// <example>document.pdf</example>
        [Required]
        [StringLength(255, MinimumLength = 1)]
        public string FileName { get; set; }

        /// <summary>
        /// نوع محتوى الملف (MIME type)
        /// </summary>
        /// <example>application/pdf</example>
        [Required]
        public string ContentType { get; set; }

        /// <summary>
        /// تصنيف الملف لتحديد مجلد التخزين
        /// </summary>
        /// <example>CourseMaterial</example>
        [Required]
        public FileCategory Category { get; set; }

        /// <summary>
        /// البيانات الوصفية الإضافية (اختياري)
        /// </summary>
        /// <example>{"author": "John Doe", "version": "1.0"}</example>
        public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();

        /// <summary>
        /// تاريخ انتهاء الصلاحية للملف (اختياري)
        /// </summary>
        public DateTime? ExpiryDate { get; set; }

        /// <summary>
        /// هل الملف قابل للعرض المباشر؟ (اختياري)
        /// </summary>
        public bool? IsPreviewable { get; set; }

        /// <summary>
        /// معرّف المستخدم الذي قام بالرفع (اختياري)
        /// </summary>
        [StringLength(36)]
        public string UploadedBy { get; set; }

        /// <summary>
        /// التحقق من صحة كائن الطلب
        /// </summary>
        public bool IsValid()
        {
            return FileStream != null &&
                   FileStream.Length > 0 &&
                   !string.IsNullOrWhiteSpace(FileName) &&
                   !string.IsNullOrWhiteSpace(ContentType);
        }
    }
}
