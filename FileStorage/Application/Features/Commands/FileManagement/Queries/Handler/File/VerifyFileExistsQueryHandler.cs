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
    public class VerifyFileExistsQueryHandler : IRequestHandler<VerifyFileExistsQuery, RequestResponse<FileExistenceResult>>
    {
        private readonly IFileDownloadService _fileDownloadService;

        public VerifyFileExistsQueryHandler(IFileDownloadService fileDownloadService)
        {
            _fileDownloadService = fileDownloadService ?? throw new ArgumentNullException(nameof(fileDownloadService));
        }

        public async Task<RequestResponse<FileExistenceResult>> Handle(VerifyFileExistsQuery request, CancellationToken cancellationToken)
        {
            var resalt= await _fileDownloadService.FileExistsAsync(request.FileId);
            if (resalt != null)
            {
                return RequestResponse<FileExistenceResult>.Success(resalt);
            }
            else
            {
                return RequestResponse<FileExistenceResult>.Fail("File not found or an error occurred while checking file existence.");
            }
        }
    }

}
