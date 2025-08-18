using FileStorage.Application.Contracts.DTOs;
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
    public class GetFileByIdQueryHandler : IRequestHandler<GetFileByIdQuery, RequestResponse<FileInfoDto>>
    {
        private readonly IFileDownloadService _fileDownloadService;

        public GetFileByIdQueryHandler(IFileDownloadService fileDownloadService)
        {
            _fileDownloadService = fileDownloadService ?? throw new ArgumentNullException(nameof(fileDownloadService));
        }

        public async Task<RequestResponse<FileInfoDto>> Handle(GetFileByIdQuery request, CancellationToken cancellationToken)
        {
            var resalt= await _fileDownloadService.GetFileInfoAsync(request.FileId);
            if (resalt != null)
            {
                return RequestResponse<FileInfoDto>.Success(resalt);
            }
            else
            {
                return RequestResponse<FileInfoDto>.Fail("File not found or an error occurred while retrieving file information.");
            }
        }
    }
}
