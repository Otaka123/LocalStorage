using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Settings.Storage
{
    public class ImageValidationSettings
    {
        public ImageCategorySettings Default { get; set; } = new();
        public Dictionary<string, ImageCategorySettings> PerCategory { get; set; } = new();
    }
}
