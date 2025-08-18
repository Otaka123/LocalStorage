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
    public class DeleteFileByIdCommandHandler : IRequestHandler<DeleteFileByIdCommand, RequestResponse<bool>>
    {
        private readonly IFileDeleteService _fileDeleteService;
        private readonly IAppLogger<DeleteFileByIdCommandHandler> _logger;
        private readonly ISharedMessageLocalizer _localizer;

        public DeleteFileByIdCommandHandler(
            IFileDeleteService fileDeleteService,
            IAppLogger<DeleteFileByIdCommandHandler> logger,
            ISharedMessageLocalizer localizer)
        {
            _fileDeleteService = fileDeleteService;
            _logger = logger;
            _localizer = localizer;
        }

        public async Task<RequestResponse<bool>> Handle(
            DeleteFileByIdCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _fileDeleteService.DeleteFileByIDAsync(request.FileId, request.DeletedBy, request.Reason, cancellationToken);

                return result;
                   
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file by ID: {FileId}", request.FileId);
                return RequestResponse<bool>.InternalServerError(_localizer["file.delete.error"]);
            }
        }
    }
}
