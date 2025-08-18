using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.File.Resalt
{
    public class FileSearchResult
    {
        public List<FileInfoDto> Results { get; set; } = new();
        public SearchPagination Pagination { get; set; } = new();
        public SearchStatistics Statistics { get; set; } = new();

        public class SearchPagination
        {
            public int TotalItems { get; set; }
            public int PageSize { get; set; }
            public int CurrentPage { get; set; }
            public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
        }

        public class SearchStatistics
        {
            public Dictionary<FileCategory, int> CategoryCounts { get; set; } = new();
            public Dictionary<string, int> ExtensionCounts { get; set; } = new();
            public TimeSpan SearchDuration { get; set; }
        }
    }
}
