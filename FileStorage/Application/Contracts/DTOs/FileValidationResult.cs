using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs
{
    public class FileValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
        public List<string>? Message { get; set; } = new();

        public List<string> Errors { get; set; } = new();
        public FileTypeSystem DetectedFileType { get; set; }
    }
}
