using FileStorage.Application.Contracts.DTOs.File.Resalt;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File.NewFeatures
{
    public class GetFileVersionHistoryQuery : IRequest<RequestResponse<FileVersionHistoryResult>>
    {
        public required string FileId { get; set; }

        public int Limit { get; set; } = 10;
    }
}
