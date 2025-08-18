using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Domain;
using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Command;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Handler
{
    public class CreateVideoThumbnailCommandHandler : IRequestHandler<CreateVideoThumbnailCommand, RequestResponse<Thumbnail>>
    {
        private readonly IVideoProcessingService _videoService;
        private readonly ISharedMessageLocalizer _localizer;

        public CreateVideoThumbnailCommandHandler(
            IVideoProcessingService videoService,
            ISharedMessageLocalizer localizer)
        {
            _videoService = videoService;
            _localizer = localizer;
        }

        public async Task<RequestResponse<Thumbnail>> Handle(
            CreateVideoThumbnailCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var thumbnail = await _videoService.CreateVideoThumbnailAsync(
                    request.VideoFileId,
                    request.ThumbnailPath,
                    request.Width,
                    request.Height,
                    request.CaptureTime,
                    cancellationToken);

                return thumbnail;
            }
            catch (Exception ex)
            {
                return RequestResponse<Thumbnail>.InternalServerError(
                    _localizer["thumbnail.create.error", ex.Message]);
            }
        }
    }
}
