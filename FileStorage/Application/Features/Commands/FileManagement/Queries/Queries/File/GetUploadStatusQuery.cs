using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File
{
    public class GetUploadStatusQuery : IRequest<RequestResponse<ChunkedUploadStatus>>
    {
        public Guid SessionId { get; set; }
    }
}
