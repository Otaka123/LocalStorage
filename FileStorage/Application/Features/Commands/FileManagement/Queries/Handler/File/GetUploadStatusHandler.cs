using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Handler.File
{
    public class GetUploadStatusHandler : IRequestHandler<GetUploadStatusQuery, RequestResponse<ChunkedUploadStatus>>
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

        public async Task<RequestResponse<ChunkedUploadStatus>> Handle(
            GetUploadStatusQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogDebug("Getting upload status for session {SessionId}", request.SessionId);
                var result= await _uploadService.GetUploadStatusAsync(request.SessionId);
                if(result == null)
                {
                    _logger.LogWarning("Upload session {SessionId} not found", request.SessionId);
                    return RequestResponse<ChunkedUploadStatus>.NotFound($"Upload session {request.SessionId} not found.");
                }
                return RequestResponse<ChunkedUploadStatus>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting upload status for session {SessionId}", request.SessionId);
                return RequestResponse<ChunkedUploadStatus>.InternalServerError();
            }
        }
    }
}
