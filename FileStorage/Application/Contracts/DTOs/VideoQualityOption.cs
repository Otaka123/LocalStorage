using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs
{
    public class VideoQualityOption
    {
        public string Quality { get; set; } // مثل "1080p", "720p"
        public string StreamUrl { get; set; }
        public string ContentType { get; set; }
    }
}
