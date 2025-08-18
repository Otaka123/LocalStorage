using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.File.Resalt
{
    public class StorageUsageInfo
    {
        public long TotalUsedBytes { get; set; }
        public long TotalAvailableBytes { get; set; }
        public Dictionary<FileCategory, long>? CategoryBreakdown { get; set; }
        public Dictionary<string, long>? UserBreakdown { get; set; }
    }
}
