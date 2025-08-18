using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Infrastructure.Settings.Storage;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Update.permission.Command
{
    public class ChangeFilePermissionsCommand : IRequest<RequestResponse<bool>>
    {
        public required Guid FileId { get; set; }

        public required UpdateFilePermissionsRequest PermissionsRequest { get; set; }

         public required string ModuifiBy { get; set; }
    }
}
