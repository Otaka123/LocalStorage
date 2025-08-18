using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Download
{
    public class TemporaryLinkResponse
    {
        public string DownloadUrl { get; set; }
        public string FileId { get; set; }
        public string FileName { get; set; }
        public DateTime ExpiryTime { get; set; }
        public long AccessRecordId { get; set; }
    }

  
}
