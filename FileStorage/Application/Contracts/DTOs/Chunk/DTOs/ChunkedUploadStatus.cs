using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Chunk.DTOs
{
    public class ChunkedUploadStatus
    {
        public Guid SessionId { get; set; }
        public int UploadedChunks { get; set; }
        public int TotalChunks { get; set; }
        public UploadStatus Status { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime LastActivity { get; set; }
        public double ProgressPercentage { get; set; }

        public string FileName { get; set; }
        public long FileSize { get; set; }
    }
}
