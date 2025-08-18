//using Common.Application.Contracts.interfaces;
//using FileStorage.Application.Contracts.Interfaces.Services;
//using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
//using MediatR;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Handler
//{
//    public class MergeChunksHandler : IRequestHandler<MergeChunksCommand, RequestResponse<bool>>
//    {
//        private readonly IChunkedUploadService _uploadService;
//        private readonly IAppLogger<MergeChunksHandler> _logger;

//        public MergeChunksHandler(
//            IChunkedUploadService uploadService,
//            IAppLogger<MergeChunksHandler> logger)
//        {
//            _uploadService = uploadService;
//            _logger = logger;
//        }

//        public async Task<RequestResponse<bool>> Handle(
//            MergeChunksCommand request,
//            CancellationToken cancellationToken)
//        {
//            try
//            {
//                _logger.LogInformation("Canceling upload session {SessionId}", request.SessionId);
//                bool ismarged= await _uploadService.CompleteUploadAsync(request.SessionId);
//                if (ismarged)
//                {
//                    _logger.LogInformation("Upload session {SessionId} merged successfully", request.SessionId);
//                    return RequestResponse<bool>.Success(true);
//                }
//                else
//                {
//                    _logger.LogWarning("Upload session {SessionId} not found or already completed", request.SessionId);
//                    return RequestResponse<bool>.NotFound($"Upload session {request.SessionId} not found or already completed.");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error canceling upload session {SessionId}", request.SessionId);
//                return RequestResponse<bool>.InternalServerError();
//            }
//        }
//    }
//}
