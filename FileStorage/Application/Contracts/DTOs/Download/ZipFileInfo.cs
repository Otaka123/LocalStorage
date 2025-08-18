using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Download
{
    public class ZipFileInfo
    {
        public string FileId { get; set; }
        public string OriginalName { get; set; }
        public string StoredName { get; set; }
        public long Size { get; set; }
        public string Status { get; set; }
    }
}
