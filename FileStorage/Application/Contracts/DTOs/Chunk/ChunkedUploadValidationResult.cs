using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Chunk
{
    public class ChunkedUploadValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
        public int RecommendedChunkSize { get; set; }
        public int RecommendedChunkCount { get; set; }
        public Dictionary<string, object> ValidationData { get; } = new Dictionary<string, object>();
    }
}
