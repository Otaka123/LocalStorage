using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Download
{
    public class DownloadMultipleFilesResult
    {
        public bool Success => FailedFiles.Count == 0;
        public string ZipFileName { get; set; }
        public long TotalSizeBytes { get; set; }
        public int TotalFilesProcessed { get; set; }
        public double CompressionRatio { get; set; }
        public string Sha256Checksum { get; set; }
        public List<IncludedFileInfo> IncludedFiles { get; set; } = new();
        public List<FailedFileInfo> FailedFiles { get; set; } = new();

        public class IncludedFileInfo
        {
            public string FileId { get; set; }
            public string OriginalFileName { get; set; }
            public string StoredFileName { get; set; }
            public string ContentType { get; set; }
            public long FileSizeBytes { get; set; }
            public string FileSha256Checksum { get; set; }
        }

        public class FailedFileInfo
        {
            public string FileId { get; set; }
            public string ErrorCode { get; set; }
            public string ErrorMessage { get; set; }
        }
    }
}
