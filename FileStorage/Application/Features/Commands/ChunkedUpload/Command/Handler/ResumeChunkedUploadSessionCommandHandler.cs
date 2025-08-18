using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Domain.FileStorage.Application.Domain;
using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Handler
{
    public class ResumeChunkedUploadSessionCommandHandler : IRequestHandler<ResumeChunkedUploadSessionCommand, ChunkedUploadSession>
    {
        private readonly IChunkedUploadService _uploadService;
        private readonly ILogger<ResumeChunkedUploadSessionCommandHandler> _logger;

        public ResumeChunkedUploadSessionCommandHandler(
            IChunkedUploadService uploadService,
            ILogger<ResumeChunkedUploadSessionCommandHandler> logger)
        {
            _uploadService = uploadService;
            _logger = logger;
        }

        public async Task<ChunkedUploadSession> Handle(
            ResumeChunkedUploadSessionCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Resuming upload session {SessionId}", request.SessionId);

                // Validate missing chunks are within expected range
                var session = await _uploadService.GetChunkedUploadSessionAsync(request.SessionId, cancellationToken);
                if (request.MissingChunks.Any(c => c >= session.TotalChunks))
                {
                    throw new ArgumentOutOfRangeException(nameof(request.MissingChunks),
                        "Some chunk indexes exceed total chunks count");
                }

                return await _uploadService.ResumeChunkedUploadSessionAsync(
                    request.SessionId,
                    request.MissingChunks,
                    cancellationToken);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Session not found: {SessionId}", request.SessionId);
                throw;
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("expired"))
            {
                _logger.LogWarning(ex, "Cannot resume expired session {SessionId}", request.SessionId);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resuming session {SessionId}", request.SessionId);
                throw;
            }
        }
    }
}
