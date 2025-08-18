using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Settings.Storage
{
    public class FileValidationSettings
    {
        public Dictionary<string, long> MaxFileSizes { get; set; } = new();
        public Dictionary<string, string[]> AllowedMimeTypes { get; set; } = new();
        public Dictionary<string, string[]> AllowedExtensions { get; set; } = new();
        public bool VirusScanEnabled { get; set; } = true;
        public int ScanTimeoutInSeconds { get; set; } = 30;
        public ImageValidationSettings ImageSettings { get; set; } = new();
    }
}
