using FileStorage.Application.Contracts.DTOs.File.Resalt;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File
{
    public class VerifyFileExistsQuery : IRequest<RequestResponse<FileExistenceResult>>
    {
        public required Guid FileId { get; set; }

    }
}
