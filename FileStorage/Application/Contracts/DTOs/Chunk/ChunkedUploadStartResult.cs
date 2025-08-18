using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Chunk
{
    public class ChunkedUploadStartResult
    {
        public string SessionId { get; set; }
        public int ChunkSize { get; set; }
        public int TotalChunks { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
