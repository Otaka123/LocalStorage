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
//    public class AddFileToMasterSessionHandler : IRequestHandler<AddFileToMasterSessionCommand, Guid>
//    {
//        private readonly IChunkedUploadService _uploadService;

//        public AddFileToMasterSessionHandler(IChunkedUploadService uploadService)
//        {
//            _uploadService = uploadService;
//        }

//        public async Task<Guid> Handle(AddFileToMasterSessionCommand request, CancellationToken cancellationToken)
//        {
//            var session = await _uploadService.AddFileToMasterSessionAsync(request.MasterSessionId, request.UploadCommand, cancellationToken);
//            return session.SessionId;
//        }
//    }

//}
