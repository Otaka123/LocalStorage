using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Common
{
    public class FileServiceException : Exception
    {
        public FileServiceErrorCode ErrorCode { get; }

        public FileServiceException(string message, FileServiceErrorCode errorCode)
            : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}
