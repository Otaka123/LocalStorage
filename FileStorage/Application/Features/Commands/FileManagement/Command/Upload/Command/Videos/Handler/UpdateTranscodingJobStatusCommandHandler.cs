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
    public class UpdateTranscodingJobStatusCommandHandler : IRequestHandler<UpdateTranscodingJobStatusCommand, RequestResponse<bool>>
    {
        private readonly IVideoProcessingService _videoService;
        private readonly ISharedMessageLocalizer _localizer;

        public UpdateTranscodingJobStatusCommandHandler(
            IVideoProcessingService videoService,
            ISharedMessageLocalizer localizer)
        {
            _videoService = videoService;
            _localizer = localizer;
        }

        public async Task<RequestResponse<bool>> Handle(
            UpdateTranscodingJobStatusCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _videoService.UpdateTranscodingJobStatusAsync(
                    request.JobId,
                    request.Status,
                    request.ErrorMessage,
                    cancellationToken);

                return result;
                  
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError(
                    _localizer["transcoding.status.update.error", ex.Message]);
            }
        }
    }
}
