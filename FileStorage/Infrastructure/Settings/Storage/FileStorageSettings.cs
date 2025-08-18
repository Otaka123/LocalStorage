using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Settings.Storage
{
    public class FileStorageSettings
    {
        public string RootPath { get; set; } = default!;
        public string BaseUrl { get; set; } = default!;
        public FolderStructureSettings FolderStructure { get; set; } = new();
        public string DefaultPermissions { get; set; } = "755";
        public string SecretKey { get; set; } = default!;
        public StorageType StorageType { get; set; } = StorageType.Local;
        public TimeSpan DefaultExpiry { get; set; } = TimeSpan.FromMinutes(30);
        public ThumbnailSettings Thumbnail { get; set; } = new();
        public int PreviewQuality { get; set; } = 75;
        public long MaxFileSize { get; set; } = 100 * 1024 * 1024; // قيمة افتراضية 100MB
        public string TempPath { get; set; } = default!;

        public CloudStorageSettings CloudStorage { get; set; } = new();
    }
}
