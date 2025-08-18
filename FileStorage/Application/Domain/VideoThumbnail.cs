using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Domain
{
    public class Thumbnail
    {
        [Key]
        [MaxLength(32)]
        public string ThumbnailId { get; set; } = Guid.NewGuid().ToString("N");

        public Guid FileId { get; set; }

        [ForeignKey("FileId")]
        public virtual StoredFile File { get; set; } = default!;

        [Required]
        [MaxLength(500)]
        public string ThumbnailPath { get; set; }

        [Required]
        public int Width { get; set; }

        [Required]
        public int Height { get; set; }

     
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
