using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Settings.Storage
{
    public class ChunkedUploadSettings
    {
        public int MaxChunkSize { get; set; } = 5 * 1024 * 1024; // 5MB default
        public long MaxFileSize { get; set; } = 1024 * 1024 * 1024; // 1GB default
        public string TempUploadPath { get; set; } = "temp_uploads";
        public TimeSpan SessionExpiration { get; set; } = TimeSpan.FromHours(24);
    }
}
