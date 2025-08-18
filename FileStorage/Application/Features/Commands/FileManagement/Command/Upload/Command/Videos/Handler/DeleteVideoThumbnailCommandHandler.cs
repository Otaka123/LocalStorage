using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Command;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Handler
{
    public class DeleteVideoThumbnailCommandHandler : IRequestHandler<DeleteVideoThumbnailCommand, RequestResponse<bool>>
    {
        private readonly IVideoProcessingService _videoService;
        private readonly ISharedMessageLocalizer _localizer;

        public DeleteVideoThumbnailCommandHandler(
            IVideoProcessingService videoService,
            ISharedMessageLocalizer localizer)
        {
            _videoService = videoService;
            _localizer = localizer;
        }

        public async Task<RequestResponse<bool>> Handle(
            DeleteVideoThumbnailCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _videoService.DeleteVideoThumbnailAsync(
                    request.ThumbnailId,
                    cancellationToken);

                return result;
                  
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError(
                    _localizer["thumbnail.delete.error", ex.Message]);
            }
        }
    }
}
