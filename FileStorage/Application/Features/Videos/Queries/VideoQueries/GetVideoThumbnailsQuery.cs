using FileStorage.Application.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Videos.Queries.VideoQueries
{
    public record GetVideoThumbnailsQuery(Guid VideoFileId) : IRequest<RequestResponse<List<Thumbnail>>>;

}
