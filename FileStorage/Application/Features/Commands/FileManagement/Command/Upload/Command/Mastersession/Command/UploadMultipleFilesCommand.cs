using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using FileStorage.Application.Contracts.Enum;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Mastersession.Command
{
    public class UploadMultipleFilesCommand : IRequest<RequestResponse<BulkUploadResult>>
    {
       
        public required List<IFormFile> Files { get; set; }


        public Guid MasterSessionId { get; set; }

    }
}
