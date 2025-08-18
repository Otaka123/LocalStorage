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
    public class UpdateChunkedUploadSessionCommandHandler : IRequestHandler<UpdateChunkedUploadSessionCommand, RequestResponse<bool>>
    {
        private readonly IChunkedUploadService _uploadService;

        public UpdateChunkedUploadSessionCommandHandler(IChunkedUploadService uploadService)
        {
            _uploadService = uploadService;
        }

        public async Task<RequestResponse<bool>> Handle(UpdateChunkedUploadSessionCommand request, CancellationToken cancellationToken)
        {
         bool isupdate=   await _uploadService.UpdateChunkedUploadSessionAsync(request.SessionId, cancellationToken);
            if (isupdate)
            {
                return RequestResponse<bool>.Success(true);
            }
            return RequestResponse<bool>.Fail("Failed to update the session");
        }
    }

}
