using FileStorage.Application.Contracts.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command
{
    public class CompleteChunkedUploadCommand : IRequest<RequestResponse<FileUploadResult>>
    {
        public required Guid SessionId { get; set; }

        public required Guid FileId { get; set; }

        public required string FileHash { get; set; }
    }
}
