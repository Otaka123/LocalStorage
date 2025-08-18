using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Queries.Queries
{
    public class GetUploadstatusQuery : IRequest<UploadProgressDto>
    {
        public Guid SessionId { get; set; }
    }
}
