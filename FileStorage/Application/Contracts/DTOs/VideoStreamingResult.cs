using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs
{
    public sealed record class VideoStreamingResult:FileBase
    {
        public DateTime UploadDate { get; set; }
        public bool SupportsRangeProcessing { get; set; } = true;
        public string VideoQuality { get; set; }
        public TimeSpan Duration { get; set; }
    }
}
