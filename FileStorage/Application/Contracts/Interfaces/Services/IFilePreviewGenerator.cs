using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{
    public interface IFilePreviewGenerator
    {
        Task<string> GeneratePreviewAsync(string originalFilePath, string targetContentType);
        bool CanGeneratePreviewFor(string contentType);
    }
}
