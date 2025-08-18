using FileStorage.Application.Contracts.DTOs.File.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File
{
    public class GetFileStreamQuery : IRequest<RequestResponse<FileStreamResponse?>>
    {
        public required Guid FileId { get; set; }

        public string? RangeHeader { get; set; } // For partial content support
        public bool EnableCaching { get; set; } = true;
    }
}
