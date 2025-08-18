using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.File.Result
{
    public class FileStreamResult
    {
        public required Stream stream { get; set; }
        public string ContentType { get; set; }
        public long FileSize { get; set; }
        public string? ETag { get; set; }
    }
}
