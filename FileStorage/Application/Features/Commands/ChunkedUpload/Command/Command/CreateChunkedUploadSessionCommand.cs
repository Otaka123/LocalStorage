using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Domain.FileStorage.Application.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command
{
    public class CreateChunkedUploadSessionCommand : IRequest<RequestResponse <ChunkedUploadSession>>
    {
        
        public required string OriginalFileName { get; set; }


        public string ContentType { get; set; }

        public required long TotalFileSize { get; set; }


        public  int TotalChunks { get; set; } 

        public Guid CourseId { get; set; }


        //public Dictionary<string, object>? Metadata { get; set; }

        //public required IFormFile File { get; set; }
        //public FolderStracture? FolderStracture { get; set; }

        //// مستخرجة تلقائيًا من الملف
        //public const int DefaultChunkSize = 5 * 1024 * 1024; // 5MB

        //public string OriginalFileName => File.FileName;
        //public string ContentType => File.ContentType ?? "application/octet-stream";
        //public long TotalFileSize => File.Length;
        //public int TotalChunks => (int)Math.Ceiling((double)File.Length / DefaultChunkSize);
    }
}
