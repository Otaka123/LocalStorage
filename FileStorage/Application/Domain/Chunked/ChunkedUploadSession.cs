using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Domain
{
    using global::FileStorage.Application.Domain.Chunked;
    //public class ChunkedUploadSession
    //{
    //    [Key]
    //    public string SessionId { get; set; }

    //    [MaxLength(36)]
    //    public string? StoredFileId { get; set; } // إضافة جديدة
    //    public string OriginalFileName { get; set; }
    //    public string SafeFileName { get; set; }
    //    public string ContentType { get; set; }
    //    public long TotalFileSize { get; set; }
    //    public int TotalChunks { get; set; }
    //    public int UploadedChunks { get; set; }
    //    public int[] MissingChunks { get; set; }
    //    public UploadStatus Status { get; set; }
    //    public DateTime StartedAt { get; set; }
    //    public DateTime? LastModified { get; set; }
    //    public FileCategory Category { get; set; }
    //    public string RelativePath { get; set; }
    //    public Dictionary<string, object> Metadata { get; set; }
    //    //public string SessionId { get; set; }          // معرف الجلسة الفريد
    //    //public string OriginalFileName { get; set; }   // اسم الملف الأصلي
    //    //public string TempFilePath { get; set; }       // مسار الملف المؤقت
    //    //public string TargetFilePath { get; set; }     // مسار الملف النهائي
    //    //public string ContentType { get; set; }        // نوع الملف (MIME)
    //    //public long TotalFileSize { get; set; }        // الحجم الكلي للملف
    //    //public int TotalChunks { get; set; }           // عدد الأجزاء الكلي
    //    //public int UploadedChunks { get; set; }        // عدد الأجزاء المرفوعة
    //    //public DateTime StartedAt { get; set; }        // وقت بدء التحميل
    //    //public DateTime? LastModified { get; set; }    // آخر تحديث
    //    //public UploadStatus Status { get; set; }       // الحالة (InProgress, Completed, Failed)
    //    //public Dictionary<string, object> Metadata { get; set; } // بيانات إضافية
    //}
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace FileStorage.Application.Domain
    {
        public class ChunkedUploadSession
        {
            [Key]
            [MaxLength(32)]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public Guid SessionId { get; set; } = Guid.NewGuid();

            public Guid FileId { get; set; }

            [ForeignKey("FileId")]
            public virtual StoredFile File { get; set; }

            public Guid? MasterUploadSessionId { get; set; } // nullable لدعم الجلسات الفردية
            [ForeignKey("MasterUploadSessionId")]

            public MasterUploadSession? MasterUploadSession { get; set; }


            [Required]
            [MaxLength(255)]
            [Column(TypeName = "nvarchar(255)")] // تحديد نوع العمود بدقة

            public string OriginalFileName { get; set; }

            [MaxLength(255)]
            [Column(TypeName = "nvarchar(255)")]
            public string? SafeFileName { get; set; }

            [Required]
            [MaxLength(100)]
            [Column(TypeName = "varchar(100)")]
            public string ContentType { get; set; }

            [Range(1, long.MaxValue)]
            public long TotalFileSize { get; set; }

            [Range(1, int.MaxValue)]
            public int TotalChunks { get; set; }

            [Range(0, int.MaxValue)]
            public int UploadedChunks { get; set; } = 0;

            public int[] MissingChunks { get; set; } = Array.Empty<int>();

            public UploadStatus Status { get; set; } = UploadStatus.InProgress;

            public DateTime StartedAt { get; set; } = DateTime.UtcNow; // تعيين تلقائي للوقت الحالي

            public DateTime? ExpiresAt { get; set; } = DateTime.UtcNow.AddHours(2); // انتهاء الصلاحية بعد ساعتين
            public DateTime? LastModified { get; set; }

            public FileCategory Category { get; set; } = FileCategory.unknown;

            [MaxLength(500)]
            public string? RelativePath { get; set; }


            public Guid CourseId {  get; set; }
            //[NotMapped]
            //public TimeSpan TimeRemaining => ExpiresAt - DateTime.UtcNow; // إضافة خاصية مفيدة
            [NotMapped]

            public Dictionary<int, string> ChunkHashes { get; set; } = new();

            [NotMapped]
            public double ProgressPercentage => TotalChunks > 0 ? (double)UploadedChunks / TotalChunks * 100 : 0;

            [NotMapped]
            public bool IsComplete => Status is UploadStatus.Completed or UploadStatus.ReadyToMerge;
            //[NotMapped]
            //public string TempFilePath => $"{SessionId}.tmp";

            [NotMapped]
            public DateTime? ExpiryDate => StartedAt.AddDays(7);
            public virtual ICollection<ChunkedUploadChunk> Chunks { get; set; } = new List<ChunkedUploadChunk>();
            public void MarkAsCompleted(string relativePath, string safeFileName)
            {
                if (UploadedChunks != TotalChunks)
                    throw new InvalidOperationException("Cannot mark as completed: not all chunks have been uploaded.");

                Status = UploadStatus.Completed;
                LastModified = DateTime.UtcNow;
                RelativePath = relativePath;
                SafeFileName = safeFileName;
            }

            public ChunkedUploadSession()
            {
                
            }

        }
    }
}
