using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Files
{

    public class ParallelUploadResult
    {
        public int TotalFiles { get; set; }
        public List<FileUploadResult> SuccessfulUploads { get; set; }
        public List<FailedUpload> FailedUploads { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime CompletedAt { get; set; }
        public TimeSpan TotalDuration => CompletedAt - StartedAt;
    }

 
}
