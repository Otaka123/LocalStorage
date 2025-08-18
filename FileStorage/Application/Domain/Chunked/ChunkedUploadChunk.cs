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
    public class ChunkedUploadChunk
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public Guid SessionId { get; set; }

        [ForeignKey("SessionId")]
        public virtual ChunkedUploadSession Session { get; set; } = null!;

        [Range(0, int.MaxValue)]
        public int ChunkIndex { get; set; }

        [Range(1, long.MaxValue)]
        public long ChunkSize { get; set; }

        [MaxLength(128)]
        public string? ChunkHash { get; set; }

        [MaxLength(500)]
        public string? FilePath { get; set; } 

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public bool IsLastChunk => Session.TotalChunks - 1 == ChunkIndex;
    }
}
