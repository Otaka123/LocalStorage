using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Chunk.DTOs
{
    public class ChunkUploadResult
    {
        /// <summary>
        /// معرف جلسة التحميل
        /// </summary>
        public Guid SessionId { get; set; }

        public Guid FileId { get; set; }

        /// <summary>
        /// فهرس الجزء الحالي
        /// </summary>
        public int ChunkIndex { get; set; }

        /// <summary>
        /// حجم الجزء بالبايت
        /// </summary>
        public long ChunkSize { get; set; }

        /// <summary>
        /// تجزئة الجزء (Hash) للتحقق من التكامل
        /// </summary>
        public string ChunkHash { get; set; }

        /// <summary>
        /// عدد الأجزاء التي تم تحميلها
        /// </summary>
        public int UploadedChunks { get; set; }

        /// <summary>
        /// عدد الأجزاء المتبقية
        /// </summary>
        public int RemainingChunks { get; set; }

        /// <summary>
        /// نسبة الإتمام
        /// </summary>
        public double ProgressPercentage { get; set; }

        /// <summary>
        /// هل اكتمل تحميل جميع الأجزاء؟
        /// </summary>
        public bool IsComplete { get; set; }

        /// <summary>
        /// عنوان URL للجزء التالي (إن وجد)
        /// </summary>
        public string NextChunkUrl { get; set; }

        /// <summary>
        /// تاريخ ووقت التحميل
        /// </summary>
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// حجم البيانات الإجمالي الذي تم تحميله
        /// </summary>
        public long TotalUploadedSize { get; set; }

        /// <summary>
        /// سرعة التحميل بالبايت/ثانية (إن أمكن حسابها)
        /// </summary>
        public double? UploadSpeed { get; set; }

        /// <summary>
        /// الوقت المقدر للانتهاء (بالثواني)
        /// </summary>
        public double? EstimatedTimeRemaining { get; set; }
    }
}
