using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Common.Events
{
    public class UploadCancelledEvent : INotification
    {
        public Guid SessionId { get; }

        public UploadCancelledEvent(Guid sessionId)
        {
            SessionId = sessionId;
        }
    }
}
