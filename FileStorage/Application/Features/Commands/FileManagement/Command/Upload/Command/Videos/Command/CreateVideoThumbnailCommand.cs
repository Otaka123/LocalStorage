using FileStorage.Application.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Command
{
    public record CreateVideoThumbnailCommand(
      Guid VideoFileId,
      string ThumbnailPath,
      int Width,
      int Height,
      TimeSpan CaptureTime) : IRequest<RequestResponse<Thumbnail>>;
}
