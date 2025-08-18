using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command
{
    public class CancelUploadCommand : IRequest<RequestResponse<bool>>
    {
        public Guid SessionId { get; set; }
    }
}
