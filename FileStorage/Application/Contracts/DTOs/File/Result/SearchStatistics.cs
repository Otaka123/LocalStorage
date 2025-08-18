using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.File.Resalt
{
    public class SearchStatistics
    {
        public Dictionary<FileCategory, int> CategoryCounts { get; set; } = new();
        public Dictionary<string, int> ExtensionCounts { get; set; } = new();
        public TimeSpan SearchDuration { get; set; }
    }
}
