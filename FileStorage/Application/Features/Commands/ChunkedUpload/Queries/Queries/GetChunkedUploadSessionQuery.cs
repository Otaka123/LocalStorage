using FileStorage.Application.Domain.FileStorage.Application.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Queries.Queries
{
    public class GetChunkedUploadSessionQuery : IRequest<ChunkedUploadSession>
    {
        public Guid SessionId { get; set; }
    }
}
