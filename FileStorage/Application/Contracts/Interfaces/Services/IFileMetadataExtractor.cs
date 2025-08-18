using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{
    public interface IFileMetadataExtractor
    {
        Task<Dictionary<string, object>> ExtractAsync(string filePath, string contentType);
    }
}
