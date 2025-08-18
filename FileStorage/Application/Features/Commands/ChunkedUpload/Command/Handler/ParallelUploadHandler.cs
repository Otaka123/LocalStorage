using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Handler
{
    public class ParallelUploadHandler : IRequestHandler<ParallelUploadCommand, RequestResponse<ParallelUploadResult>>
    {
        private readonly IFileUploadService _storageService;
        private readonly ILogger<ParallelUploadHandler> _logger;

        public ParallelUploadHandler(
            IFileUploadService storageService,
            ILogger<ParallelUploadHandler> logger)
        {
            _storageService = storageService;
            _logger = logger;
        }

        public async Task<RequestResponse<ParallelUploadResult>> Handle(
            ParallelUploadCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _storageService.ParallelUploadAsync(request.Files, request.FolderId, request.MaxParallelism, cancellationToken);
                if (request != null)
                {
                    return  RequestResponse<ParallelUploadResult>.Success(result, "Files uploaded successfully.");
                }
                else
                {
                    return RequestResponse<ParallelUploadResult>.Fail("Error while uploading files.");
                }

            }
            catch (Exception ex)
            {
                return RequestResponse<ParallelUploadResult>.InternalServerError(ex.Message);
            }


        }
    

    }
}