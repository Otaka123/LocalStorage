using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Domain.FileStorage.Application.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Domain.Chunked
{
    public class MasterUploadSession
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CourseId { get; set; }
        public UploadStatus Status { get; set; } = UploadStatus.InProgress;
        public DateTime CreatedAt { get; set; } =DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        [NotMapped]
        public bool IsCompleted => CompletedAt != null;
        public string? OwnerUserId { get; set; }

        // navigation property
        public virtual ICollection<ChunkedUploadSession> UploadSessions { get; set; } = new List<ChunkedUploadSession>();

        // حالة الجلسة الكاملة (انتظار – تحميل – مكتمل)
    }
}
