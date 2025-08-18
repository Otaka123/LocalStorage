using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Chunk.DTOs
{
    public class UploadSessionDto
    {
        public Guid SessionId { get; set; }
        public string FileName { get; set; }
        public Guid FileId { get; set; }
        public DateTime ExpiresAt { get; set; }


    }
}
