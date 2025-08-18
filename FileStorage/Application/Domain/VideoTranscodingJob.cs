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
    public class VideoTranscodingJob
    {
        [Key]
        [MaxLength(32)]
        public string JobId { get; set; } = Guid.NewGuid().ToString("N");

     
        public Guid FileId { get; set; }

        [ForeignKey("FileId")]
        public virtual StoredFile File { get; set; } = default!;

        [Required]
        public TranscodingStatus Status { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? Updatetime { get; set; }

        public DateTime? CompletedAt { get; set; }

     

        [MaxLength(1000)]
        public string? ErrorMessage { get; set; }
    }
}
