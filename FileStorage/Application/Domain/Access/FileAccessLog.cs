using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Domain.Access
{
    public class FileAccessLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        public Guid FileId { get; set; }

        [ForeignKey("FileId")]
        public virtual StoredFile File { get; set; } = default!;

        [Required]
        [MaxLength(100)]
        public string AccessToken { get; set; }

        [Required]
        public DateTime AccessedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(50)]
        public string IpAddress { get; set; }

        [MaxLength(100)]
        public string? UserAgent { get; set; }
    }
}
