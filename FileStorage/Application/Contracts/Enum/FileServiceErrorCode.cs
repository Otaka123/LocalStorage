using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Enum
{
    public enum FileServiceErrorCode
    {
        SessionNotFound,
        ChunkValidationFailed,
        FileOperationFailed,
        StorageLimitExceeded
    }
}
