using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.Enum;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.File.Command
{
    public sealed record UploadFileCommand : IRequest<RequestResponse<FileUploadResult>>
    {
        public IFormFile File { get; init; }
        public Guid FolderId { get; init; } = Guid.Empty;
    }
}
