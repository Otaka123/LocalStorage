using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Chunk
{
    public class StartChunkedUploadRequest
    {
   
        [Required(ErrorMessage = "File name is required")]
        [StringLength(255, ErrorMessage = "File name cannot exceed 255 characters")]
        public string FileName { get; set; }

        [Required(ErrorMessage = "Content type is required")]
        [StringLength(100, ErrorMessage = "Content type cannot exceed 100 characters")]
        public string ContentType { get; set; }

        [Required(ErrorMessage = "File size is required")]
        [Range(1, long.MaxValue, ErrorMessage = "File size must be positive")]
        public long TotalFileSize { get; set; }
        [Required(ErrorMessage = "Total chunks is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Total chunks must be at least 1")]
        public int totalChunks { get; set; }
        

        [Required(ErrorMessage = "File category is required")]
        public FileCategory Category { get; set; }

        public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();

        [Required(ErrorMessage = "Expiration duration is required")]
        [Range(1, 168, ErrorMessage = "Expiration must be between 1 and 168 hours (1 week)")]
        public int ExpirationHours { get; set; } = 24;
        public Dictionary<string, object> GetMetadataWithExpiration()
        {
            var metadata = Metadata ?? new Dictionary<string, object>();
            metadata["ExpirationDuration"] = TimeSpan.FromHours(ExpirationHours);
            metadata["UploadStartedAt"] = DateTime.UtcNow;
            return metadata;
        }
    }
}
