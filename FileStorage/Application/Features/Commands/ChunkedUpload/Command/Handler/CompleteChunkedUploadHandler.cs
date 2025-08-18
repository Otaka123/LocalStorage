using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.Interfaces.Services;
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
    public class CompleteChunkedUploadHandler : IRequestHandler<CompleteChunkedUploadCommand, RequestResponse<FileUploadResult>>
    {
        private readonly IChunkedUploadService _chunkedUploadService;
        private readonly ILogger<CompleteChunkedUploadHandler> _logger;

        public CompleteChunkedUploadHandler(
            IChunkedUploadService chunkedUploadService,
            ILogger<CompleteChunkedUploadHandler> logger)
        {
            _chunkedUploadService = chunkedUploadService;
            _logger = logger;
        }

        public async Task<RequestResponse<FileUploadResult>> Handle(CompleteChunkedUploadCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _chunkedUploadService.CompleteUploadAsync(request.SessionId,request.FileHash,cancellationToken);

                if (result is null)
                    return RequestResponse<FileUploadResult>.Fail("Upload completion failed. File may be corrupted or session is invalid.");

                return RequestResponse<FileUploadResult>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error completing chunked upload for session {SessionId}", request.SessionId);
                return RequestResponse<FileUploadResult>.InternalServerError("Unexpected error while completing upload.");
            }
        }
    }
}
