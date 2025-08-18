using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Common.Events
{
    public class MasterUploadCompletedEvent : INotification
    {
        public Guid MasterSessionId { get; }

        public MasterUploadCompletedEvent(Guid masterSessionId)
        {
            MasterSessionId = masterSessionId;
        }
    }
}
