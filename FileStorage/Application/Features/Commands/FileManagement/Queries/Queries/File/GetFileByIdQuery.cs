using FileStorage.Application.Contracts.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File
{
    public class GetFileByIdQuery : IRequest<RequestResponse<FileInfoDto>>
    {
        public required Guid FileId { get; set; }

        public bool IncludeAccessInfo { get; set; } = false;
    }
}
