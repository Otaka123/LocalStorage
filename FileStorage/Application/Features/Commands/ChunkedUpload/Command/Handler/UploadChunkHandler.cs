using Common.Application.Common;
using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Domain.FileStorage.Application.Domain;
using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Handler
{
    public class UploadChunkHandler : IRequestHandler<UploadChunkCommand, RequestResponse<ChunkUploadResult>>
    {
        private readonly IChunkedUploadService _storageService;

        public UploadChunkHandler(IChunkedUploadService storageService)
        {
            _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        }

        public async Task<RequestResponse<ChunkUploadResult>> Handle(UploadChunkCommand request, CancellationToken cancellationToken)
        {
            var uploadResult = await _storageService.UploadChunkAsync(
                request.SessionId,
                request.ChunkIndex,
                request.Chunk,
                request.ChunkHash,
                request.IsCompressed);
            if (uploadResult == null)
            {

                return RequestResponse<ChunkUploadResult>.InternalServerError("فشل في الرفع");

            }
            else
            {
              
                return RequestResponse<ChunkUploadResult>.Success(uploadResult);
            }

        }
    }
}