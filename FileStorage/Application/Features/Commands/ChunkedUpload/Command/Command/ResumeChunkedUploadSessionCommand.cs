using FileStorage.Application.Domain.FileStorage.Application.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command
{
    public class ResumeChunkedUploadSessionCommand : IRequest<ChunkedUploadSession>
    {
        public Guid SessionId { get; set; }
        public int[] MissingChunks { get; set; }
    }
}
