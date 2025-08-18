using FileStorage.Application.Contracts.DTOs.File.Resalt;
using FileStorage.Application.Contracts.Enum;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File.NewFeatures
{
    public class SearchFilesQuery : IRequest<RequestResponse<FileSearchResult>>
    {
        public string? Query { get; set; }
        public FileCategory? Category { get; set; }
        public DateTime? UploadedAfter { get; set; }
        public DateTime? UploadedBefore { get; set; }
        public long? MinSize { get; set; }
        public long? MaxSize { get; set; }

        [Range(1, 1000, ErrorMessage = "Page size must be 1-1000")]
        public int PageSize { get; set; } = 50;

        [Range(1, int.MaxValue, ErrorMessage = "Page number must be positive")]
        public int PageNumber { get; set; } = 1;

        public string? SortBy { get; set; } = "UploadDate";
        public bool SortDescending { get; set; } = true;
    }
}
