using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.File.Resalt
{
    public class FileMetadataDto
    {
        public CoreMetadata Core { get; set; } = new();
        public TechnicalMetadata Technical { get; set; } = new();
        public BusinessMetadata Business { get; set; } = new();
        public Dictionary<string, object> Custom { get; set; } = new();

        public class CoreMetadata
        {
            public DateTime UploadDate { get; set; }
            public DateTime LastModified { get; set; }
            public string UploadedBy { get; set; }
            public string FileType { get; set; }
            public string FileStatus { get; set; }
        }

        public class TechnicalMetadata
        {
            public string MimeType { get; set; }
            public long SizeInBytes { get; set; }
            public string Checksum { get; set; }
            public string Encoding { get; set; }

            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public ImageMetadata? ImageData { get; set; }

            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public VideoMetadata? VideoData { get; set; }
        }

        public class BusinessMetadata
        {
            public string Department { get; set; }
            public string ProjectCode { get; set; }
            public string ConfidentialityLevel { get; set; }
            public DateTime? RetentionDate { get; set; }
        }
    }

    // نماذج متخصصة لأنواع الملفات
    public class ImageMetadata
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public string ColorSpace { get; set; }
        public double DPI { get; set; }
    }

    public class VideoMetadata
    {
        public TimeSpan Duration { get; set; }
        public string Resolution { get; set; }
        public string Codec { get; set; }
        public double FrameRate { get; set; }
    }
}

