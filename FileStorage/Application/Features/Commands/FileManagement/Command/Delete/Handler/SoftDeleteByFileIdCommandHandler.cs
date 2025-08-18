using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Commands.FileManagement.Command.Delete.Command;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Delete.Handler
{
    public class SoftDeleteByFileIdCommandHandler : IRequestHandler<SoftDeleteByFileIdCommand, RequestResponse<bool>>
    {
        private readonly IFileDeleteService _fileStorageService;
        private readonly IAppLogger<SoftDeleteByFileIdCommandHandler> _logger;
        private readonly ISharedMessageLocalizer _localizer;

        public SoftDeleteByFileIdCommandHandler(
            IFileDeleteService fileStorageService,
            IAppLogger<SoftDeleteByFileIdCommandHandler> logger,
            ISharedMessageLocalizer localizer)
        {
            _fileStorageService = fileStorageService;
            _logger = logger;
            _localizer = localizer;
        }

        public async Task<RequestResponse<bool>> Handle(
            SoftDeleteByFileIdCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
              
                var result = await _fileStorageService.SoftDeleteFileByIDAsync(request.FileId, request.DeletedBy, request.Reason, cancellationToken);

                return result;
                  
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error soft deleting file: {FileId}", request.FileId);
                return RequestResponse<bool>.InternalServerError(_localizer["file.softdelete.error"]);
            }
        }
    }
}
