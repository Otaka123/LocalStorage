using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Files.Type
{
    public class FileTypeDetectionResult
    {
        public string Extension { get; set; } = null!;
        public string MimeType { get; set; } = null!;
        public FileCategory Category { get; set; }
        public long FileSize { get; set; } = default;
    }

}
