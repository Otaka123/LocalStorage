using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.File.Result;
using MediatR;
using Microsoft.Net.Http.Headers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Videos.Queries.VideoQueries
{
    public record StreamVideoQuery(
        Guid FileId,
        string? Quality = null,
        RangeItemHeaderValue? Range = null,
        CancellationToken CancellationToken = default)
        : IRequest<FileStreamResponse>;
}
