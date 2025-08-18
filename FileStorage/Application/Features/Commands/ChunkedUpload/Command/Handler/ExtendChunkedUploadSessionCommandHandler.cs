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
    public class ExtendChunkedUploadSessionCommandHandler : IRequestHandler<ExtendChunkedUploadSessionCommand , RequestResponse<bool>>
    {
        private readonly IChunkedUploadService _uploadService;

        public ExtendChunkedUploadSessionCommandHandler(IChunkedUploadService uploadService)
        {
            _uploadService = uploadService;
        }

        public async Task<RequestResponse<bool>> Handle(ExtendChunkedUploadSessionCommand request, CancellationToken cancellationToken)
        {
          bool isExtended=  await _uploadService.ExtendSessionAsync(request.SessionId, request.AdditionalTime, cancellationToken);
            if (isExtended)
            {
                return RequestResponse<bool>.Success(true);
            }
            return RequestResponse<bool>.Fail();
        }
    }

}
