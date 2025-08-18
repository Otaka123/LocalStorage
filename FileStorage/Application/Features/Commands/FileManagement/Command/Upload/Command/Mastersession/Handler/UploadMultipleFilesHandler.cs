//using FileStorage.Application.Contracts.DTOs;
//using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
//using FileStorage.Application.Contracts.Interfaces.Services;
//using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Mastersession.Command;
//using MediatR;
//using System;
//using System.Collections.Generic;
//using System.Threading;
//using System.Threading.Tasks;

//namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Mastersession.Handler
//{
//    public class UploadMultipleFilesHandler : IRequestHandler<UploadMultipleFilesCommand, RequestResponse<BulkUploadResult>>
//    {
//        private readonly IChunkedUploadService _storageService;

//        public UploadMultipleFilesHandler(IChunkedUploadService storageService)
//        {
//            _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
//        }

//        public async Task<RequestResponse<BulkUploadResult>> Handle(UploadMultipleFilesCommand request, CancellationToken cancellationToken)
//        {
//            var uploadResult = await _storageService.UploadMultipleFilesAsync(
//                request.Files,
//                request.MasterSessionId,
//                cancellationToken
//                   );
                
//            if(uploadResult!=null)

//            {
//                return RequestResponse<BulkUploadResult>.Success(uploadResult, "Files uploaded successfully.");
//            }



//            return RequestResponse<BulkUploadResult>.InternalServerError( );
//        }
//    }
//}
