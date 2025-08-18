using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Common.Events
{
    public class MasterUploadStartedEvent : INotification
    {
        public Guid MasterSessionId { get; }
        public string SessionName { get; }
        public int TotalFiles { get; }

        public MasterUploadStartedEvent(Guid masterSessionId, string sessionName, int totalFiles)
        {
            MasterSessionId = masterSessionId;
            SessionName = sessionName;
            TotalFiles = totalFiles;
        }
    }
}
