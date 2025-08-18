// MediaType.cs
using Common.Application.Common;
using System.Collections.Immutable;

namespace FileStorage.Application.Contracts.Enum
{
    /// <summary>
    /// يمثل نوع الوسائط مع امتدادات الملفات و MIME types المرتبطة
    /// </summary>
    public sealed record MediaType : Enumeration
    {
        // أنواع الوسائط الأساسية
        public static readonly MediaType Text = new(
            "text/html",
            nameof(Text),
            [".html", ".htm", ".txt"],
            ["text/html", "text/plain"]);

        public static readonly MediaType Video = new(
            "video/mp4",
            nameof(Video),
            [".mp4", ".mov", ".avi", ".mkv"],
            ["video/mp4", "video/quicktime", "video/x-msvideo"]);

        public static readonly MediaType Audio = new(
            "audio/mp3",
            nameof(Audio),
            [".mp3", ".wav", ".ogg", ".aac"],
            ["audio/mpeg", "audio/wav", "audio/ogg"]);

        public static readonly MediaType Image = new(
            "image/jpeg",
            nameof(Image),
            [".jpg", ".jpeg", ".png", ".gif", ".webp"],
            ["image/jpeg", "image/png", "image/gif", "image/webp"]);

        public static readonly MediaType Pdf = new(
            "application/pdf",
            nameof(Pdf),
            [".pdf"],
            ["application/pdf"]);

        public static readonly MediaType Word = new(
            "application/msword",
            nameof(Word),
            [".doc", ".docx"],
            ["application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document"]);

        public static readonly MediaType Excel = new(
            "application/vnd.ms-excel",
            nameof(Excel),
            [".xls", ".xlsx"],
            ["application/vnd.ms-excel", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"]);

        public static readonly MediaType PowerPoint = new(
            "application/vnd.ms-powerpoint",
            nameof(PowerPoint),
            [".ppt", ".pptx"],
            ["application/vnd.ms-powerpoint", "application/vnd.openxmlformats-officedocument.presentationml.presentation"]);

        public static readonly MediaType Archive = new(
            "application/zip",
            nameof(Archive),
            [".zip", ".rar", ".7z"],
            ["application/zip", "application/x-rar-compressed", "application/x-7z-compressed"]);

        public ImmutableArray<string> AllowedExtensions { get; }
        public ImmutableArray<string> MimeTypes { get; }

        private MediaType(string value, string name,
            IEnumerable<string> allowedExtensions,
            IEnumerable<string> mimeTypes) : base(value, name)
        {
            AllowedExtensions = allowedExtensions.ToImmutableArray();
            MimeTypes = mimeTypes.ToImmutableArray();
        }

        public static MediaType FromMimeType(string mimeType)
        {
            return AllTypes.FirstOrDefault(t => t.MimeTypes.Contains(mimeType, StringComparer.OrdinalIgnoreCase))
                ?? throw new ArgumentException($"Unsupported MIME type: {mimeType}");
        }

        public static MediaType FromExtension(string fileExtension)
        {
            var extension = fileExtension.StartsWith('.') ? fileExtension : $".{fileExtension}";
            return AllTypes.FirstOrDefault(t => t.AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                ?? throw new ArgumentException($"Unsupported file extension: {fileExtension}");
        }

        public bool SupportsMimeType(string mimeType) =>
            MimeTypes.Contains(mimeType, StringComparer.OrdinalIgnoreCase);

        public static ImmutableArray<MediaType> AllTypes { get; } = ImmutableArray.Create(
            Text, Video, Audio, Image, Pdf, Word, Excel, PowerPoint, Archive
        );

        public bool IsMedia => this == Video || this == Audio || this == Image;
        public bool IsDocument => this == Pdf || this == Word || this == Excel || this == PowerPoint;
        public bool IsArchive => this == Archive;
    }
}