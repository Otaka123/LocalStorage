using FileStorage.Application.Contracts.Enum;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs
{
    public class UploadFileFormRequest
    {
        public IFormFile File { get; set; } = null!;
        public Dictionary<string, string>? Metadata { get; set; } // لو أردت دعمها
    }

}
