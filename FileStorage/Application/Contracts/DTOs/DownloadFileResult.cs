using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs
{
    public sealed record DownloadResult: FileBase
    {
        //public string OriginalFileName { get; init; } = string.Empty;
        public string ReadableFileSize => GetHumanReadableFileSize();
        public DateTime DownloadedAt { get; init; } = DateTime.UtcNow;

 
        // 📦 حجم ملف مقروء
        public string GetHumanReadableFileSize()
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            int order = 0;
            double len = FileSize;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }

}
