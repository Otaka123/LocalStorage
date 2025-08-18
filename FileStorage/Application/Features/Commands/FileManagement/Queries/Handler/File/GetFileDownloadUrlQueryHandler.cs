using FileStorage.Application.Contracts.DTOs.File.Resalt;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Handler.File
{
    public class GetFileDownloadUrlQueryHandler : IRequestHandler<GetFileDownloadUrlQuery, RequestResponse<FileDownloadUrlResult>>
    {
        private readonly IFileDownloadService _fileDownloadService;

        public GetFileDownloadUrlQueryHandler(IFileDownloadService fileDownloadService)
        {
            _fileDownloadService = fileDownloadService ?? throw new ArgumentNullException(nameof(fileDownloadService));
        }

        public async Task<RequestResponse<FileDownloadUrlResult>> Handle(GetFileDownloadUrlQuery request, CancellationToken cancellationToken)
        {
            var expiryTime = DateTime.UtcNow.Add(TimeSpan.FromMinutes(15));
            var urlResponse = await _fileDownloadService.GeneratePreSignedUrlAsync(
                fileId: request.FileId,
                expiration: expiryTime
             );

            if (string.IsNullOrEmpty(urlResponse))
                return RequestResponse<FileDownloadUrlResult>.Fail("Fali");

            var result = new FileDownloadUrlResult
            {
                DownloadUrl = urlResponse!,
                ExpiryTime = expiryTime,
                FileId = request.FileId.ToString(),
             
            };

            return RequestResponse<FileDownloadUrlResult>.Success(result);
        }
    }
}
