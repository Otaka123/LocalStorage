using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Domain
{
    public class FileDeletionRecord
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid FileId { get; set; }

        [ForeignKey("FileId")]
        public virtual StoredFile File { get; set; } = default!;

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; }

        [Required]
        public long FileSize { get; set; }

        [Required]
        public DateTime DeletedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(100)]
        public string? DeletedBy { get; set; }

        public FileDeletionReason Reason { get; set; }
    }
}
