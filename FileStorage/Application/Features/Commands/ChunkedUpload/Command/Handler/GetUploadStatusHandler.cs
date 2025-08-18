using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Handler
{
     public class GetUploadStatusHandler : IRequestHandler<GetUploadStatusCommand, ChunkedUploadStatus>
    {
        private readonly IChunkedUploadService _uploadService;
        private readonly IAppLogger<GetUploadStatusHandler> _logger;

        public GetUploadStatusHandler(
            IChunkedUploadService uploadService,
            IAppLogger<GetUploadStatusHandler> logger)
        {
            _uploadService = uploadService;
            _logger = logger;
        }

        public async Task<ChunkedUploadStatus> Handle(
            GetUploadStatusCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("success to Get UploadStatus session {SessionId}", request.SessionId);
                var result = await _uploadService.GetUploadStatusAsync(request.SessionId,cancellationToken);
                if (result!=null)
                {
                    _logger.LogInformation("Upload session {SessionId} canceled successfully", request.SessionId);
                    return result;
                }
                else
                {
                    _logger.LogWarning("fial to Get UploadStatus {SessionId} not found or already completed", request.SessionId);
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error canceling upload session {SessionId}", request.SessionId);
                return null;
            }
        }
    }
}
