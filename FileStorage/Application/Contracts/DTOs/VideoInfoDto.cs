using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs
{
    public class VideoInfoDto
    {
        public string FileId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public TimeSpan Duration { get; set; }
        public string ThumbnailUrl { get; set; }
        public List<VideoQualityOption> AvailableQualities { get; set; }
        public Dictionary<string, string> Metadata { get; set; }
    }
}
