using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Settings.Storage
{
    public class ImageCategorySettings
    {
        public int MaxWidth { get; set; } = 1920;
        public int MaxHeight { get; set; } = 1080;
        public double MinAspectRatio { get; set; } = 0.5;
        public double MaxAspectRatio { get; set; } = 2.0;
        public List<string> AllowedColorSpaces { get; set; } = new() { "sRGB" };
    }
}
