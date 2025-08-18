//using FileStorage.Application.Contracts.Interfaces.Services;
//using FileStorage.Application.Domain.FileStorage.Application.Domain;
//using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
//using MediatR;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Handler
//{
//    public class CreateChunkedUploadSessionHandler : IRequestHandler<CreateChunkedUploadSessionCommand, RequestResponse<ChunkedUploadSession>>
//    {
//        private readonly IChunkedUploadService _chunkedUploadService;
//        private readonly ILogger<CreateChunkedUploadSessionHandler> _logger;

//        public CreateChunkedUploadSessionHandler(
//            IChunkedUploadService chunkedUploadService,
//            ILogger<CreateChunkedUploadSessionHandler> logger)
//        {
//            _chunkedUploadService = chunkedUploadService;
//            _logger = logger;
//        }

//        public async Task<RequestResponse<ChunkedUploadSession>> Handle(
//            CreateChunkedUploadSessionCommand request,
//            CancellationToken cancellationToken)
//        {
//            try
//            {
//                _logger.LogInformation(
//                    "بدء إنشاء جلسة رفع جديدة للملف: {FileName} بحجم: {FileSize} بايت",
//                    request.OriginalFileName,
//                    request.TotalFileSize);

//                var result = await _chunkedUploadService.CreateChunkedUploadSessionAsync(request, cancellationToken);

//                if (result==null)
//                {
//                    _logger.LogWarning("فشل في إنشاء جلسة الرفع. الخطأ");
                     
//                    return RequestResponse<ChunkedUploadSession>.InternalServerError("فشل في إنشاء جلسة الرفع");

//                }
//                else
//                {
//                    _logger.LogInformation("تم إنشاء جلسة الرفع بنجاح. معرف الجلسة");
//                    _logger.LogInformation("SessionId: {SessionId}", result.SessionId);
//                    return RequestResponse<ChunkedUploadSession>.Success(result);
//                }

//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(
//                    ex,
//                    "حدث خطأ أثناء إنشاء جلسة الرفع للملف: {FileName}",
//                    request.OriginalFileName);
//                return RequestResponse<ChunkedUploadSession>.InternalServerError("حدث خطأ أثناء إنشاء جلسة الرفع");
//            }
//        }
//    }
//}
