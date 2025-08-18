using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File;
using MediatR;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Handler.File
{
    public class DownloadFileQueryHandler : IRequestHandler<DownloadFileQuery, RequestResponse<DownloadResult>>
    {
        private readonly IFileDownloadService _fileService;
        private readonly ISharedMessageLocalizer _localizer;

        public DownloadFileQueryHandler(
            IFileDownloadService fileService,
            ISharedMessageLocalizer localizer)
        {
            _fileService = fileService;
            _localizer = localizer;
        }

        public async Task<RequestResponse<DownloadResult>> Handle(
            DownloadFileQuery request,
            CancellationToken cancellationToken)
        {
           

            try
            {
                var downloadResult = await _fileService.DownloadAsync(request.FileId, cancellationToken);
                if (downloadResult != null)
                {
                    return RequestResponse<DownloadResult>.Success(downloadResult);

                }
                return RequestResponse<DownloadResult>.NotFound(_localizer["FileNotFound", request.FileId]);
            }
            catch (FileNotFoundException ex)
            {
                return RequestResponse<DownloadResult>.NotFound(_localizer["FileNotFound", request.FileId]);
            }
            catch (Exception ex)
            {
                return RequestResponse<DownloadResult>.InternalServerError(
                    _localizer["FailedToDownloadFile", ex.Message]);
            }
        }
    }
}
