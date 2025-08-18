using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Commands.ChunkedUpload.Queries.Queries;
using FileStorage.Infrastructure.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Queries.Handler
{
    public class GetAllActiveUploadSessionsQueryHandler : IRequestHandler<GetAllActiveUploadSessionsQuery, List<UploadSessionDto>>
    {
        private readonly IChunkedUploadService _service;

        public GetAllActiveUploadSessionsQueryHandler(IChunkedUploadService context)
        {
            _service = context;
        }

        public async Task<List<UploadSessionDto>> Handle(GetAllActiveUploadSessionsQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetAllActiveUploadSessions(cancellationToken);
        }
    }

}
