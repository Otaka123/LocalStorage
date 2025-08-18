using FileStorage.Application.Contracts.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Service.Helper
{
    public class FileMetadataExtractor : IFileMetadataExtractor
    {
        public async Task<Dictionary<string, object>> ExtractAsync(string filePath, string contentType)
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(contentType))
                        throw new ArgumentException("Content type cannot be null or empty.", nameof(contentType));
                    if (string.IsNullOrWhiteSpace(filePath))
                        throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

                    if (!File.Exists(filePath))
                        throw new FileNotFoundException("File not found.", filePath);

                    var fileInfo = new FileInfo(filePath);
                    var metadata = new Dictionary<string, object>
                    {
                { "FileName", fileInfo.Name },
                { "FileSize", fileInfo.Length },
                { "CreationTime", fileInfo.CreationTime },
                { "LastModified", fileInfo.LastWriteTime },
                { "ContentType", contentType },
                { "Extension", fileInfo.Extension.ToLowerInvariant() }
                        };

                    // Add additional metadata based on content type
                    if (contentType.StartsWith("image/"))
                    {
                        await AddImageMetadata(filePath, metadata);
                    }
                    else if (contentType == "application/pdf")
                    {
                        await AddPdfMetadata(filePath, metadata);
                    }

                    return metadata;


                }
                catch (OperationCanceledException)
                {
                    return new Dictionary<string, object> { ["Error"] = "Metadata extraction timed out" };
                }


            } 

           
        }

        private async Task AddImageMetadata(string filePath, Dictionary<string, object> metadata)
        {
            try
            {
                using var image = await SixLabors.ImageSharp.Image.LoadAsync(filePath);
                metadata.Add("Width", image.Width);
                metadata.Add("Height", image.Height);
                metadata.Add("PixelFormat", image.PixelType.ToString());
            }
            catch (Exception ex)
            {
                metadata.Add("ImageMetadataError", ex.Message);
            }
        }

        private async Task AddPdfMetadata(string filePath, Dictionary<string, object> metadata)
        {
            try
            {
                // This would require a PDF library like iTextSharp or PdfSharp
                // Placeholder for actual PDF metadata extraction
                metadata.Add("PdfVersion", "1.4"); // Example
                metadata.Add("PageCount", 0); // Would be actual page count
            }
            catch (Exception ex)
            {
                metadata.Add("PdfMetadataError", ex.Message);
            }
        }
    }
}
