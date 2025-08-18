using FileStorage.Application.Contracts.Enum;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Delete.Command
{
    public class DeleteFileByIdCommand : IRequest<RequestResponse<bool>>
    {
        public Guid FileId { get; set; }
        public string DeletedBy { get; set; }
        public FileDeletionReason Reason { get; set; } = FileDeletionReason.Unknown;
    }

}
