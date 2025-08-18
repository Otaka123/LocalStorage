using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Domain.FileStorage.Application.Domain;
using FileStorage.Application.Features.Commands.ChunkedUpload.Queries.Queries;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Queries.Handler
{
    public class GetChunkedUploadSessionQueryHandler : IRequestHandler<GetChunkedUploadSessionQuery, ChunkedUploadSession>
    {
        private readonly IChunkedUploadService _uploadService;
        private readonly ILogger<GetChunkedUploadSessionQueryHandler> _logger;

        public GetChunkedUploadSessionQueryHandler(
            IChunkedUploadService uploadService,
            ILogger<GetChunkedUploadSessionQueryHandler> logger)
        {
            _uploadService = uploadService;
            _logger = logger;
        }

        public async Task<ChunkedUploadSession> Handle(
            GetChunkedUploadSessionQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Fetching upload session {SessionId}", request.SessionId);
                return await _uploadService.GetChunkedUploadSessionAsync(request.SessionId, cancellationToken);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Session not found: {SessionId}", request.SessionId);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching session {SessionId}", request.SessionId);
                throw;
            }
        }
    }
}
