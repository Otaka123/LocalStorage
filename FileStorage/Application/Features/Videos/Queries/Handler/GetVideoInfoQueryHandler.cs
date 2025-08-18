using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.DTOs;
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
    public class GetVideoInfoQueryHandler : IRequestHandler<GetVideoInfoQuery, RequestResponse<VideoInfoDto>>
    {
        private readonly IVideoStreamingService _videoService;
        private readonly ISharedMessageLocalizer _localizer;

        public GetVideoInfoQueryHandler(
            IVideoStreamingService videoService,
            ISharedMessageLocalizer localizer)
        {
            _videoService = videoService;
            _localizer = localizer;
        }

        public async Task<RequestResponse<VideoInfoDto>> Handle(
            GetVideoInfoQuery request,
            CancellationToken cancellationToken)
        {
            

            try
            {
                var videoInfo = await _videoService.GetVideoInfoAsync(request.FileId);
                if(videoInfo == null)
                {
                    return RequestResponse<VideoInfoDto>.NotFound(_localizer["VideoNotFound", request.FileId]);
                }
                
                return RequestResponse < VideoInfoDto >.Success( videoInfo);
            }
            catch (FileNotFoundException ex)
            {
                return RequestResponse<VideoInfoDto>.NotFound(_localizer["VideoNotFound", request.FileId]);
            }
            catch (Exception ex)
            {
                return RequestResponse<VideoInfoDto>.InternalServerError(
                    _localizer["FailedToGetVideoInfo", ex.Message]);
            }
        }
    }

}
