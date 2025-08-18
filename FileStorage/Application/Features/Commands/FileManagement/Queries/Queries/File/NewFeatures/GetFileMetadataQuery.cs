using FileStorage.Application.Contracts.DTOs.File.Resalt;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File.NewFeatures
{
    public class GetFileMetadataQuery : IRequest<RequestResponse<FileMetadataDto>>
    {
        public required string FileId { get; set; }

        public List<string>? FilterFields { get; set; } // For selective metadata retrieval
    }
}
