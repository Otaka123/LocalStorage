using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Application.Contracts.Enum;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command
{
    public class ParallelUploadCommand : IRequest<RequestResponse<ParallelUploadResult>>
    {
     
        public required List<FileUploadRequest> Files { get; set; }

        public required FileCategory Category { get; set; }
        public required Guid FolderId { get; set; }

        public int MaxParallelism { get; set; } = 4;
    }
}
