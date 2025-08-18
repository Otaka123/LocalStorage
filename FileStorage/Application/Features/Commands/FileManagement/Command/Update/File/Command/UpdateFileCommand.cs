using FileStorage.Application.Contracts.DTOs.Files;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Update.File.Command
{
    public class UpdateFileCommand : IRequest<RequestResponse<FileUpdateResult>>
    {
        public required Guid FileId { get; set; }

        public Stream? NewFileStream { get; set; }

        public string? NewFileName { get; set; }

        public required string ModificationReason { get; set; }
    }
}
