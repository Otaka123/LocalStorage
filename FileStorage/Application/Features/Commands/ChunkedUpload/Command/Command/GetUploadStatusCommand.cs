using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command
{
    public class GetUploadStatusCommand : IRequest<ChunkedUploadStatus>
    {
        public Guid SessionId { get; set; }
    }
}
