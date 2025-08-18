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
    public class GetFileDownloadUrlQuery() : IRequest<RequestResponse<FileDownloadUrlResult>>
    {
        public Guid FileId { get; init; } = default!;

        /// <summary>
        /// مدة صلاحية الرابط المؤقت (مثال: TimeSpan.FromMinutes(15))
        /// </summary>
        //[No]
        //public TimeSpan Expiration { get; init; } = TimeSpan.FromMinutes(15);

        //public string? ContentType = null;
        //public Dictionary<string, string>? AdditionalMetadata = null;

    }
}
