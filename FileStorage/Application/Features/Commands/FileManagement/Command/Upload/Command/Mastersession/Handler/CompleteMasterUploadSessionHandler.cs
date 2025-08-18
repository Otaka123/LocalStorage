//using FileStorage.Application.Contracts.Interfaces.Services;
//using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Mastersession.Command;
//using MediatR;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Mastersession.Handler
//{
//    public class CompleteMasterUploadSessionHandler : IRequestHandler<CompleteMasterUploadSessionCommand<>>
//    {
//        private readonly IChunkedUploadService _uploadService;

//        public CompleteMasterUploadSessionHandler(IChunkedUploadService uploadService)
//        {
//            _uploadService = uploadService;
//        }

//        public async Task<Unit> Handle(CompleteMasterUploadSessionCommand request, CancellationToken cancellationToken)
//        {
//            await _uploadService.CompleteMasterUploadSessionAsync(request.MasterSessionId, cancellationToken);
//            return Unit.Value;
//        }
//    }

//}
