using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Mastersession.Command;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Mastersession.Handler
{
    public class CreateMasterUploadSessionHandler : IRequestHandler<CreateMasterUploadSessionCommand, Guid>
    {
        private readonly IChunkedUploadService _uploadService;

        public CreateMasterUploadSessionHandler(IChunkedUploadService uploadService)
        {
            _uploadService = uploadService;
        }

        public async Task<Guid> Handle(CreateMasterUploadSessionCommand request, CancellationToken cancellationToken)
        {
            var masterSession = await _uploadService.CreateMasterUploadSessionAsync(request.CourseId, request.OwnerId, cancellationToken);
            return masterSession.Id;
        }
    }

}
