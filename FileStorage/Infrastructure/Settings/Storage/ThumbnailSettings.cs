using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Settings.Storage
{
    public class ThumbnailSettings
    {
        public int Width { get; set; } = 320;
        public int Height { get; set; } = 180;
        public string Format { get; set; } = "jpg";
        public int Quality { get; set; } = 85;
        public bool GenerateForImages { get; set; } = true;
        public bool GenerateForVideos { get; set; } = true;
    }
}
