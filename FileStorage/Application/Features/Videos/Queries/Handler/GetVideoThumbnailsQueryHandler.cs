using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Domain;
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
    public class GetVideoThumbnailsQueryHandler : IRequestHandler<GetVideoThumbnailsQuery, RequestResponse<List<Thumbnail>>>
    {
        private readonly IVideoProcessingService _videoService;
        private readonly ISharedMessageLocalizer _localizer;

        public GetVideoThumbnailsQueryHandler(
            IVideoProcessingService videoService,
            ISharedMessageLocalizer localizer)
        {
            _videoService = videoService;
            _localizer = localizer;
        }

        public async Task<RequestResponse<List<Thumbnail>>> Handle(
            GetVideoThumbnailsQuery request,
            CancellationToken cancellationToken)
        {
            

          

            try
            {
                var thumbnails = await _videoService.GetVideoThumbnailsAsync(request.VideoFileId, cancellationToken);
                return thumbnails;
            }
            catch (FileNotFoundException ex)
            {
                return RequestResponse<List<Thumbnail>>.NotFound(_localizer["VideoNotFound", request.VideoFileId]);
            }
            catch (Exception ex)
            {
                return RequestResponse<List<Thumbnail>>.InternalServerError(
                    _localizer["FailedToGetThumbnails", ex.Message]);
            }
        }
    }
}
