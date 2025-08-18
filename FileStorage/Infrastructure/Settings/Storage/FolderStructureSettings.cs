using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Settings.Storage
{
    public class FolderStructureSettings
    {
        public string Images { get; set; } = "images/{yyyy}/{MM}/{dd}";
        public string Videos { get; set; } = "videos/{yyyy}/{MM}/{dd}";
        public string Documents { get; set; } = "docs/{yyyy}/{MM}/{dd}";
        public string Audio { get; set; } = "audio/{yyyy}/{MM}/{dd}";
        public string Thumbnails { get; set; } = "thumbnails/{yyyy}/{MM}/{dd}";
        public string Archives { get; set; } = "archives/{yyyy}/{MM}/{dd}";
        public string Data { get; set; } = "data/{yyyy}/{MM}/{dd}";
    }

}
