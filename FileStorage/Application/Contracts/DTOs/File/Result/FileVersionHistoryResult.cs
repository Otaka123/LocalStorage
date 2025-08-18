using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.File.Resalt
{
    public class FileVersionHistoryResult
    {
        public string FileId { get; set; }
        public string OriginalFileName { get; set; }
        public List<FileVersion> Versions { get; set; } = new();
        public int TotalVersions { get; set; }

        public class FileVersion
        {
            public string VersionId { get; set; }
            public DateTime ModifiedDate { get; set; }
            public string ModifiedBy { get; set; }
            public long SizeInBytes { get; set; }
            public string VersionNumber { get; set; } // e.g. "1.2.3"
            public string ChangeDescription { get; set; }
            public string StoragePath { get; set; }
            public string Checksum { get; set; }
        }
    }
}
