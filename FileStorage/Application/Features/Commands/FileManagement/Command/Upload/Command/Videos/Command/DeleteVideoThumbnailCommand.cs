using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Command
{
    public record DeleteVideoThumbnailCommand(string ThumbnailId) : IRequest<RequestResponse<bool>>;

}
