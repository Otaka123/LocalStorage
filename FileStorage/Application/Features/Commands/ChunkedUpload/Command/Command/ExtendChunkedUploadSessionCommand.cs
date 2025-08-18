using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command
{
    public sealed record ExtendChunkedUploadSessionCommand(Guid SessionId, TimeSpan AdditionalTime) : IRequest<RequestResponse<bool>>;
   
}
