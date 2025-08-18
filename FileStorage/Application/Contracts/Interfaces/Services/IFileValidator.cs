using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.Enum;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{
    public interface IFileValidator
    {
        Task<FileValidationResult> ValidateAsync(
                   IFormFile file,
                   FileTypeSystem fileType
                   );
        bool IsSupportedType(FileTypeSystem fileType);
        //bool IsSupportedType(string fileExtension);
        //bool IsSupportedType(string fileExtension, FileCategory category);
    }
}
