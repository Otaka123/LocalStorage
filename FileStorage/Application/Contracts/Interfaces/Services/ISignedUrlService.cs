using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{
    public interface ISignedUrlService
    {
        Task<RequestResponse<string>> GeneratePreSignedUrlAsync(
            string fileId,
            DateTime expiration,
            string? contentType = null,
            Dictionary<string, string>? additionalMetadata = null);
    }
}
