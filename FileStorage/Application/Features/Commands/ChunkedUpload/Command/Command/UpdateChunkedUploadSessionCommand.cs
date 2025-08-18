using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command
{
    public sealed record UpdateChunkedUploadSessionCommand(Guid SessionId) : IRequest<RequestResponse<bool>>;

}
