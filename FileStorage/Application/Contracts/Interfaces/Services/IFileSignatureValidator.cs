using FileStorage.Application.Contracts.DTOs.Files.Type;
using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{
    public interface IFileSignatureValidator
    {
        bool Validate(Stream fileStream, string fileExtension, string contentType);
        string? DetectExtension(Stream fileStream);
        Dictionary<string, object> MergeMetadata(
           Dictionary<string, object> original,
           Dictionary<string, object> additional);
        string? DetectMimeType(Stream fileStream);
        FileTypeDetectionResult? DetectFileType(Stream fileStream);



    }
}
