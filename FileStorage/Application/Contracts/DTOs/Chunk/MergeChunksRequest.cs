using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Chunk
{
    public class MergeChunksRequest
    {
        public string SessionId { get; set; }
        public bool VerifyIntegrity { get; set; } = true;
    }
}
