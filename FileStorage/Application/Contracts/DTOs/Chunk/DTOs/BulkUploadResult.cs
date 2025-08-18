using FileStorage.Application.Contracts.DTOs.Files;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Chunk.DTOs
{
    public class BulkUploadResult
    {
        public List<FileUploadResult> SuccessfulUploads { get; set; }
        public List<FailedUpload> FailedUploads { get; set; }
        public int TotalFiles { get; set; }
        public long TotalSize { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime CompletedAt { get; set; }
    }

   
}
