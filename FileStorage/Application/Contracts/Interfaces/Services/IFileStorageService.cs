using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{
    public interface IFileStorageService
    {
        Task<FileUploadResult> SaveFinalFileAsync(
      Stream fileStream,
      string originalFileName,
      string contentType,
      long fileSize,
      Guid courseId,
      FileCategory category,
      Guid fileId);
        Task<FileUploadResult> UploadAsync(
    Stream fileStream,
    string FileName,
    FileCategory category,
    Guid FolderId
    );

        Task<RequestResponse<FileUpdateResult>> UpdateFileAsync(
            Guid fileId,
            Stream newFileStream,
            string newFileName
        );

        Task<Stream> GetFileStreamAsync(string relativePath);

        Task<FileInfoDto> GetFileInfoAsync(string relativePath);

        Task<bool> ExistsAsync(string relativePath);


        Task<string> GeneratePreSignedUrlAsync(
            string relativePath,
            DateTime expiration,
            string contentType
         );

        string GenerateSafeFileName(string originalFileName);

        //Task<RequestResponse<bool>> UpdateMetadataAsync(string fileId, Dictionary<string, object> metadata, string updateBy);
        bool ValidateSignature(string url);
    }

}
