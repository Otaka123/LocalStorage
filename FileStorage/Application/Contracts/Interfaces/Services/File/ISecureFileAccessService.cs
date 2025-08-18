using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.File.Access;
using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Application.Contracts.DTOs.Files.permission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services.File
{
    public interface ISecureFileAccessService
    {
        Task<RequestResponse<FileAccessResult>> GetFileWithAccessAsync(
            Guid fileId,
            string? authToken = null,
            CancellationToken cancellationToken = default);

        Task<RequestResponse<FileInfoDto>> GetFileInfoWithAccessAsync(
            Guid fileId,
            string? authToken = null,
            CancellationToken cancellationToken = default);

        Task<bool> VerifyFileAccessAsync(Guid fileId, string? authToken, bool basicInfoOnly = false);
        string GenerateAccessToken(Guid fileId, TimeSpan validity);
        bool ValidateAccessToken(string token, Guid fileId);
        Task<RequestResponse<FilePermissionResponse>> ChangeFilePermissionsAsync(
        Guid fileId,
        UpdateFilePermissionsRequest request,
        string modifiedBy,
        CancellationToken cancellationToken = default);
    }
}
