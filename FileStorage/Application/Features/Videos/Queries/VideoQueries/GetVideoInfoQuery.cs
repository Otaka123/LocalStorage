using FileStorage.Application.Contracts.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Videos.Queries.VideoQueries
{
    public record GetVideoInfoQuery(Guid FileId) : IRequest<RequestResponse<VideoInfoDto>>;

}
