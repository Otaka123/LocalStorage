using FileStorage.Application.Contracts;
using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.File.Command;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.File.UploadHandler
{
    public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, RequestResponse<FileUploadResult>>
    {
        private readonly IFileUploadService _storageService;
        private readonly ILogger<UploadFileCommandHandler> _logger;

        public UploadFileCommandHandler(IFileUploadService storageService, ILogger<UploadFileCommandHandler> logger)
        {
            _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<RequestResponse<FileUploadResult>> Handle(UploadFileCommand request, CancellationToken cancellationToken)
        {
            try
            {
               

             
                var uploadResult = await _storageService.UploadFileAsync(
                 request.File,request.FolderId);
                if (uploadResult != null)
                {
                    return  RequestResponse<FileUploadResult>.Success(uploadResult);
                }

                return RequestResponse<FileUploadResult>.Fail("Erorr while upload");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file {FileName}", request.File?.FileName);
                return RequestResponse<FileUploadResult>.InternalServerError();
            }
        }


    }
}
