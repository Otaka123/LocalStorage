using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.File.Result;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Videos.Queries.VideoQueries;
using MediatR;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Videos.Queries.Handler
{
    public class StreamVideoQueryHandler : IRequestHandler<StreamVideoQuery, FileStreamResponse>
    {
        private readonly IVideoStreamingService _videoService;
        private readonly ISharedMessageLocalizer _localizer;

        public StreamVideoQueryHandler(
            IVideoStreamingService videoService,
            ISharedMessageLocalizer localizer)
        {
            _videoService = videoService;
            _localizer = localizer;
        }

        public async Task<FileStreamResponse> Handle(
            StreamVideoQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                var response = await _videoService.StreamVideoAsync(
                    request.FileId,
                    request.Quality,
                    request.Range,
                    cancellationToken);

                return response;
            }
            catch (FileNotFoundException ex)
            {
                throw new FileNotFoundException(
                    _localizer["VideoNotFound", request.FileId], ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    _localizer["FailedToStreamVideo", ex.Message], ex);
            }
        }
    }

}
