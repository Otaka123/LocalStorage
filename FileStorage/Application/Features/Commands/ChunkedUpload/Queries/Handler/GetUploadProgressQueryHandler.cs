using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using FileStorage.Application.Contracts.Interfaces.Services;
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
    public class GetUploadstatusQueryHandler : IRequestHandler<GetUploadstatusQuery, UploadProgressDto>
    {
        private readonly IChunkedUploadService _uploadService;
        private readonly IAppLogger<GetUploadstatusQueryHandler> _logger;

        public GetUploadstatusQueryHandler(
            IChunkedUploadService uploadService,
            IAppLogger<GetUploadstatusQueryHandler> logger)
        {
            _uploadService = uploadService;
            _logger = logger;
        }

        public async Task<UploadProgressDto> Handle(
            GetUploadstatusQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogDebug("Getting progress for session {SessionId}", request.SessionId);
                var status = await _uploadService.GetUploadStatusAsync(request.SessionId, cancellationToken);

                return new UploadProgressDto
                {
                    SessionId = status.SessionId.ToString(),
                    UploadedChunks = status.UploadedChunks,
                    TotalChunks = status.TotalChunks,
                    ProgressPercentage = status.ProgressPercentage,
                    Status = status.Status,
                    LastActivity = status.LastActivity
                };
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Session not found: {SessionId}", request.SessionId);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting progress for session {SessionId}", request.SessionId);
                throw;
            }
        }
    }
}
