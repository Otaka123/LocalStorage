using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Enum
{
    public enum FileDeletionReason
    {
        Unknown = 0,
        UserRequested = 1,
        DuplicateFile = 2,
        InvalidContent = 3,
        Expired = 4,
        ViolatesPolicy = 5
    }

}
