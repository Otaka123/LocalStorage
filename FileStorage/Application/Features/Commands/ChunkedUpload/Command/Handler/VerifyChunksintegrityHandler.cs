using Common.Application.Contracts.interfaces;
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
    public class VerifyChunksintegrityHandler : IRequestHandler<VerifyChunksIntegrityCommand, RequestResponse<bool>>
    {
        private readonly IChunkedUploadService _uploadService;
        private readonly IAppLogger<VerifyChunksintegrityHandler> _logger;

        public VerifyChunksintegrityHandler(
            IChunkedUploadService uploadService,
            IAppLogger<VerifyChunksintegrityHandler> logger)
        {
            _uploadService = uploadService;
            _logger = logger;
        }

        public async Task<RequestResponse<bool>> Handle(
            VerifyChunksIntegrityCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Canceling upload session {SessionId}", request.SessionId);
               bool isverify= await _uploadService.VerifyChunksIntegrityAsync(request.SessionId,cancellationToken);
                if (isverify)
                    {
                    _logger.LogInformation("Upload session {SessionId} verified successfully", request.SessionId);
                    return RequestResponse<bool>.Success(true);
                }
                else
                {
                    _logger.LogWarning("Upload session {SessionId} not found or already completed", request.SessionId);
                    return RequestResponse<bool>.NotFound($"Upload session {request.SessionId} not found or already completed.");
                }


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error canceling upload session {SessionId}", request.SessionId);
                return RequestResponse<bool>.InternalServerError();
            }
        }
    }
}
