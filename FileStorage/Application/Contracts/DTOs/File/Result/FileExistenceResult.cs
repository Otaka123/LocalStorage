using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.File.Resalt
{
    public class FileExistenceResult
    {
        public bool Exists { get; set; }
        public FileStatus Status { get; set; }
        public DateTime? LastModified { get; set; }
        public string? PhysicalPath { get; set; }
        public string? ContentType { get; set; }
        public long? FileSize { get; set; }

    }
}
