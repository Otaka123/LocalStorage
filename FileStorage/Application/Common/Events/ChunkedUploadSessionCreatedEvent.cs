using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Common.Events
{
    public record ChunkedUploadSessionCreatedEvent(
       Guid SessionId,
       string FileName,
       long FileSize) : INotification;
}
