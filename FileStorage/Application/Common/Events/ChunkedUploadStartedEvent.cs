using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Common.Events
{
    public class ChunkedUploadStartedEvent : INotification
    {
        public string SessionId { get; }
        //public string UserId { get; }
        public string FileName { get; }
        public long FileSize { get; }

        public ChunkedUploadStartedEvent(string sessionId, string fileName, long fileSize)
        {
            SessionId = sessionId;
            //UserId = userId;
            FileName = fileName;
            FileSize = fileSize;
        }
    }
}
