using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Mastersession.Command
{
    public record CreateMasterUploadSessionCommand(Guid CourseId, Guid? OwnerId) : IRequest<Guid>;

}
