using FileStorage.Application.Contracts;
using FileStorage.Application.Contracts.DTOs.File.Resalt;
using FileStorage.Application.Contracts.DTOs.Files.Type;
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Contracts.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Service.Helper
{
    public class FileSignatureValidator : IFileSignatureValidator
    {
        private static readonly Dictionary<string, List<byte[]>> _fileSignatures = new()
    {
        // Images
        { ".jpeg", new List<byte[]> { new byte[] { 0xFF, 0xD8, 0xFF } } },
        { ".jpg",  new List<byte[]> { new byte[] { 0xFF, 0xD8, 0xFF } } },
        { ".png",  new List<byte[]> { new byte[] { 0x89, 0x50, 0x4E, 0x47 } } },
        { ".gif",  new List<byte[]> { new byte[] { 0x47, 0x49, 0x46, 0x38 } } },
        { ".bmp",  new List<byte[]> { new byte[] { 0x42, 0x4D } } },
        { ".webp", new List<byte[]> { new byte[] { 0x52, 0x49, 0x46, 0x46 } } },

        // Documents
        { ".pdf",  new List<byte[]> { new byte[] { 0x25, 0x50, 0x44, 0x46 } } },
        { ".doc",  new List<byte[]> { new byte[] { 0xD0, 0xCF, 0x11, 0xE0 } } }, // old Office
        { ".docx", new List<byte[]> { new byte[] { 0x50, 0x4B, 0x03, 0x04 } } }, // zip based
        { ".xls",  new List<byte[]> { new byte[] { 0xD0, 0xCF, 0x11, 0xE0 } } },
        { ".xlsx", new List<byte[]> { new byte[] { 0x50, 0x4B, 0x03, 0x04 } } },
        { ".ppt",  new List<byte[]> { new byte[] { 0xD0, 0xCF, 0x11, 0xE0 } } },
        { ".pptx", new List<byte[]> { new byte[] { 0x50, 0x4B, 0x03, 0x04 } } },

        // Videos
        { ".mp4",  new List<byte[]> { new byte[] { 0x00, 0x00, 0x00, 0x18 }, new byte[] { 0x66, 0x74, 0x79, 0x70 },new byte[]{ 0x00, 0x00, 0x00, 0x20 } } },
        { ".mov",  new List<byte[]> { new byte[] { 0x00, 0x00, 0x00, 0x14 }, new byte[] { 0x66, 0x74, 0x79, 0x70 } } },
        { ".avi",  new List<byte[]> { new byte[] { 0x52, 0x49, 0x46, 0x46 } } },

        // Audio
        { ".mp3",  new List<byte[]> { new byte[] { 0x49, 0x44, 0x33 } } },
        { ".wav",  new List<byte[]> { new byte[] { 0x52, 0x49, 0x46, 0x46 } } },
        { ".ogg",  new List<byte[]> { new byte[] { 0x4F, 0x67, 0x67, 0x53 } } },

        // Archives
        { ".zip",  new List<byte[]> { new byte[] { 0x50, 0x4B, 0x03, 0x04 } } },
        { ".rar",  new List<byte[]> { new byte[] { 0x52, 0x61, 0x72, 0x21 } } },
        { ".7z",   new List<byte[]> { new byte[] { 0x37, 0x7A, 0xBC, 0xAF } } },
    };
        public string? DetectExtension(Stream fileStream)
        {
            if (fileStream == null || !fileStream.CanRead)
                return null;

            if (fileStream.CanSeek)
                fileStream.Position = 0;

            using var reader = new BinaryReader(fileStream, Encoding.Default, leaveOpen: true);
            var maxSignatureLength = _fileSignatures.Values.Max(sigs => sigs.Max(sig => sig.Length));
            var headerBytes = reader.ReadBytes(maxSignatureLength);

            foreach (var kvp in _fileSignatures)
            {
                var extension = kvp.Key;
                var signatures = kvp.Value;

                foreach (var signature in signatures)
                {
                    if (headerBytes.Length >= signature.Length &&
                        headerBytes.Take(signature.Length).SequenceEqual(signature))
                    {
                        return extension;
                    }
                }
            }

            return null;
        }


        public bool Validate(Stream fileStream, string fileExtension, string contentType)
        {
            if (fileStream == null || !fileStream.CanRead)
                return false;

            if (!_fileSignatures.TryGetValue(fileExtension.ToLower(), out var signatures) || signatures == null || signatures.Count == 0)
                return false;

            if (fileStream.CanSeek)
                fileStream.Position = 0;

            using var reader = new BinaryReader(fileStream);
            var maxSignatureLength = signatures.Max(s => s.Length);
            var headerBytes = reader.ReadBytes(maxSignatureLength);

            foreach (var signature in signatures)
            {
                if (headerBytes.Length >= signature.Length &&
                    headerBytes.Take(signature.Length).SequenceEqual(signature))
                    return true;
            }

            return false;
        }
        public string? DetectMimeType(Stream fileStream)
        {
            var extension = DetectExtension(fileStream);
            if (extension == null)
                return null;

            // مصفوفة بسيطة من الامتدادات وأنواع MIME
            return extension.ToLower() switch
            {
                ".jpeg" or ".jpg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".mp4" => "video/mp4",
                ".mov" => "video/quicktime",
                ".avi" => "video/x-msvideo",
                ".mp3" => "audio/mpeg",
                ".wav" => "audio/wav",
                ".ogg" => "audio/ogg",
                ".zip" => "application/zip",
                ".rar" => "application/vnd.rar",
                ".7z" => "application/x-7z-compressed",
                _ => null
            };
        }

        public Dictionary<string, object> MergeMetadata(
            Dictionary<string, object> original,
            Dictionary<string, object> additional)
        {
            var result = new Dictionary<string, object>(original);

            foreach (var kvp in additional)
            {
                result[kvp.Key] = kvp.Value; // overwrite if exists
            }

            return result;
        }
        //    public (string Extension, string MimeType, FileCategory Category) DetectFileMetadata(
        //Stream fileStream)
        //    {
        //        // 1. استخرج الامتداد من البصمة
        //        var detectedExtension = DetectExtension(fileStream);
        //        if (detectedExtension == null)
        //            throw new InvalidOperationException("نوع الملف غير معروف أو غير مدعوم.");

        //        // 2. استخرج نوع المحتوى الحقيقي
        //        var mimeType = DetectMimeType(fileStream);
        //        if (mimeType == null)
        //            throw new InvalidOperationException("تعذر تحديد MIME Type.");

        //        // 3. استخدم FileTypeSystem لتحديد الفئة
        //        var fileTypeSystem = new FileTypeSystem(detectedExtension, mimeType);
        //        var category = fileTypeSystem.Category;

        //        return (detectedExtension, mimeType, category);
        //    }
        //public FileMetadataDto DetectFileMetadata(Stream fileStream)
        //{
        //    if (fileStream == null || !fileStream.CanRead)
        //        throw new ArgumentException("Stream غير صالح أو لا يمكن قراءته.");

        //    // احصل على الامتداد والمحتوى الحقيقي
        //    var (extension, mimeType) = signatureValidator.DetectFileType(fileStream)
        //        ?? throw new InvalidOperationException("نوع الملف غير معروف أو غير مدعوم.");

        //    // تحديد الفئة حسب النوع والمحتوى
        //    var fileTypeSystem = new FileTypeSystem(extension, mimeType);

        //    // تحديد الحجم الكلي من الـ stream
        //    long totalSize = 0;
        //    if (fileStream.CanSeek)
        //    {
        //        totalSize = fileStream.Length;
        //        fileTypeSystem.TotalFileSize = totalSize;
        //    }

        //    // تحقق من السماحية
        //    bool isExtensionAllowed = fileTypeSystem.IsExtensionAllowed();
        //    bool isSizeAllowed = fileTypeSystem.IsSizeAllowed();

        //    return new FileMetadataDto
        //    {
        //        Extension = extension,
        //        MimeType = mimeType,
        //        Category = fileTypeSystem.Category,
        //        TotalSize = totalSize,
        //        IsExtensionAllowed = isExtensionAllowed,
        //        IsSizeAllowed = isSizeAllowed
        //    };
        //}
        public FileTypeDetectionResult? DetectFileType(Stream fileStream)
        {
            if (fileStream == null || !fileStream.CanRead)
                return null;

            long originalPosition = 0;
            if (fileStream.CanSeek)
            {
                originalPosition = fileStream.Position;
                fileStream.Position = 0;
            }

            using var reader = new BinaryReader(fileStream, Encoding.Default, leaveOpen: true);
            int maxSignatureLength = _fileSignatures.Values.Max(sigs => sigs.Max(sig => sig.Length));
            byte[] headerBytes = reader.ReadBytes(maxSignatureLength);

            if (fileStream.CanSeek)
                fileStream.Position = originalPosition;

            foreach (var kvp in _fileSignatures)
            {
                string extension = kvp.Key;
                foreach (var signature in kvp.Value)
                {
                    if (headerBytes.Length >= signature.Length &&
                        headerBytes.AsSpan(0, signature.Length).SequenceEqual(signature))
                    {
                        string? mime = DetectMimeFromExtension(extension);
                        if (mime == null) continue;

                        var fileTypeSystem = new FileTypeSystem(extension, mime);

                        return new FileTypeDetectionResult
                        {
                            Extension = extension,
                            MimeType = mime,
                            Category = fileTypeSystem.Category,
                            FileSize = fileStream.CanSeek ? fileStream.Length : default(long)

                        };
                    }
                }
            }

            return null;
        }
        private string? DetectMimeFromExtension(string extension)
        {
            return extension.ToLower() switch
            {
                ".jpeg" or ".jpg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".mp4" => "video/mp4",
                ".mov" => "video/quicktime",
                ".avi" => "video/x-msvideo",
                ".mp3" => "audio/mpeg",
                ".wav" => "audio/wav",
                ".ogg" => "audio/ogg",
                ".zip" => "application/zip",
                ".rar" => "application/vnd.rar",
                ".7z" => "application/x-7z-compressed",
                _ => null
            };
        }


    }

}
