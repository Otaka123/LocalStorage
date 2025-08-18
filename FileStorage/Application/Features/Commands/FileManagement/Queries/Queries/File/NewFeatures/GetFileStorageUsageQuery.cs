using FileStorage.Application.Contracts.DTOs.File.Resalt;
using FileStorage.Application.Contracts.Enum;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File.NewFeatures
{
    public class GetFileStorageUsageQuery : IRequest<RequestResponse<StorageUsageInfo>>
    {
        public FileCategory? Category { get; set; }
        public string? UserId { get; set; }
        public bool IncludeBreakdown { get; set; } = false;
    }
}
