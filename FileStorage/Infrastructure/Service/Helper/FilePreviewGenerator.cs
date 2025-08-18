using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Infrastructure.Settings.Storage;
using Microsoft.Extensions.Options;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Service.Helper
{
    public class FilePreviewGenerator : IFilePreviewGenerator
    {
        private readonly string[] _supportedImageTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/bmp" };
        private readonly string[] _supportedDocumentTypes = new[] { "application/pdf" };
        private readonly FileStorageSettings _settings;
        public bool CanGeneratePreviewFor(string contentType)
        {
            return _supportedImageTypes.Contains(contentType) ||
                   _supportedDocumentTypes.Contains(contentType);
        }
        public FilePreviewGenerator(IOptions<FileStorageSettings> settings)
        {
            _settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
        }
        public async Task<string> GeneratePreviewAsync(string originalFilePath, string targetContentType)
        {
            if (!CanGeneratePreviewFor(targetContentType))
                throw new NotSupportedException($"Preview generation for {targetContentType} is not supported.");

            var fileExtension = targetContentType switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                _ => ".jpg" // default to jpeg
            };

            var previewFilePath = Path.ChangeExtension(originalFilePath, $".preview{fileExtension}");

            if (_supportedImageTypes.Contains(targetContentType))
            {
                await GenerateImagePreview(originalFilePath, previewFilePath);
            }
            else if (_supportedDocumentTypes.Contains(targetContentType))
            {
                await GenerateDocumentPreview(originalFilePath, previewFilePath);
            }

            return previewFilePath;
        }

        private async Task GenerateImagePreview(string originalPath, string previewPath)
        {
            var encoder = new JpegEncoder
            {
                Quality = _settings.PreviewQuality // مثلاً 75
            };
            using var image = await Image.LoadAsync(originalPath);

            // Resize to a maximum of 800px while maintaining aspect ratio
            image.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(800, 800),
                Mode = ResizeMode.Max
            }));

            // Save as JPEG with 75% quality
            await image.SaveAsync(previewPath, new JpegEncoder { Quality = 75 });
        }

        private async Task GenerateDocumentPreview(string originalPath, string previewPath)
        {
            // This would require a PDF library to generate previews
            // Placeholder implementation - in reality you would:
            // 1. Convert first page of PDF to image
            // 2. Save as the preview image

            // For now, we'll just create a placeholder image
            using var image = new Image<Rgba32>(800, 600);
            image.Mutate(x => x.BackgroundColor(Color.LightGray));

            // Add some text indicating this is a document preview
            image.Mutate(x => x.DrawText(
                "PDF Preview\n(Actual implementation would render first page)",
                SystemFonts.CreateFont("Arial", 24),
                Color.Black,
                new PointF(50, 50)));

            await image.SaveAsync(previewPath, new JpegEncoder { Quality = 75 });
        }
    }
}
