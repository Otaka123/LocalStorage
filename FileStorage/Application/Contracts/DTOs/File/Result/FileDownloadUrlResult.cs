using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.File.Resalt
{
  
        public class FileDownloadUrlResult
        {
            public string FileId { get; set; }
            public string DownloadUrl { get; set; }
            public DateTime ExpiryTime { get; set; }
            public DownloadSecurityInfo Security { get; set; } = new();
            public FileInfoPreview FileInfo { get; set; } = new();

            public class DownloadSecurityInfo
            {
                public bool RequiresAuthentication { get; set; }
                public string? AccessToken { get; set; }
                public List<string>? AllowedIPRanges { get; set; }
                public int MaxDownloads { get; set; } = 1;
                public int DownloadsSoFar { get; set; } = 0;
            }

            public class FileInfoPreview
            {
                public string OriginalFileName { get; set; }
                public string ContentType { get; set; }
                public long FileSize { get; set; }
                public string SafeFileName { get; set; }
            }
        }
    
}
