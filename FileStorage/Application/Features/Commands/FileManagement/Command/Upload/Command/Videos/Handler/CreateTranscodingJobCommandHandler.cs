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
    public class CreateTranscodingJobCommandHandler : IRequestHandler<CreateTranscodingJobCommand, RequestResponse<VideoTranscodingJob>>
    {
        private readonly IVideoProcessingService _videoService;
        private readonly ISharedMessageLocalizer _localizer;

        public CreateTranscodingJobCommandHandler(
            IVideoProcessingService videoService,
            ISharedMessageLocalizer localizer)
        {
            _videoService = videoService;
            _localizer = localizer;
        }

        public async Task<RequestResponse<VideoTranscodingJob>> Handle(
            CreateTranscodingJobCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var job = await _videoService.CreateTranscodingJobAsync(request.SourceFileId, cancellationToken);


                return job;
            }
            catch (Exception ex)
            {
                return RequestResponse<VideoTranscodingJob>.InternalServerError(
                    _localizer["transcoding.job.create.error", ex.Message]);
            }
        }
    }
}
