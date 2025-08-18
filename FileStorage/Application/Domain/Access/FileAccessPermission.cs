using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Domain.Access
{

    public class FileAccessPermission
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public Guid FileId { get; set; }

        [ForeignKey("FileId")]
        public virtual StoredFile File { get; set; } = default!;

        [Required]
        [MaxLength(100)]
        public string AccessToken { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ExpiryDate { get; set; }

        [Required]
        [MaxLength(100)]
        public string GrantedTo { get; set; } // UserId or System
    }

}
