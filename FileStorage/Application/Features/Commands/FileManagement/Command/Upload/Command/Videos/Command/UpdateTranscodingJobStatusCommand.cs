using FileStorage.Application.Contracts.Enum;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Command
{
    public record UpdateTranscodingJobStatusCommand(
    string JobId,
    TranscodingStatus Status,
    string? ErrorMessage = null) : IRequest<RequestResponse<bool>>;

}
