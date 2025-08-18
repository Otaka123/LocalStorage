//using FileStorage.Application.Contracts.DTOs.File.Result;
//using FileStorage.Application.Contracts.Interfaces.Services;
//using FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File;
//using FileStorage.Application.Features.Response.FileStorage.Application.Contracts.DTOs.File.Result;
//using FileStorage.Infrastructure.Persistence;
//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Handler.File
//{
//    public class GetFileStreamQueryHandler : IRequestHandler<GetFileStreamQuery, RequestResponse<FileStreamResponse?>>
//    {
//        private readonly IFileDownloadService _fileDownloadService;
//        private readonly FileDbContext _context;
//        public GetFileStreamQueryHandler(IFileDownloadService fileDownloadService,FileDbContext context)
//        {
//            _fileDownloadService = fileDownloadService;
//            _fileDownloadService = fileDownloadService ?? throw new ArgumentNullException(nameof(fileDownloadService));
//        }
//        using FileStorage.Application.Contracts.DTOs.File.Result;
//using FileStorage.Application.Contracts.Interfaces.Services;
//using FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File;
//using FileStorage.Infrastructure.Persistence;
//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Threading;
//using System.Threading.Tasks;

//namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Handler.File
//    {
//        public class GetFileStreamQueryHandler : IRequestHandler<GetFileStreamQuery, RequestResponse<FileStreamResponse?>>
//        {
//            private readonly IFileDownloadService _fileDownloadService;
//            private readonly FileDbContext _context;
//            private readonly ILogger<GetFileStreamQueryHandler> _logger;

//            public GetFileStreamQueryHandler(
//                IFileDownloadService fileDownloadService,
//                FileDbContext context,
//                ILogger<GetFileStreamQueryHandler> logger)
//            {
//                _fileDownloadService = fileDownloadService ?? throw new ArgumentNullException(nameof(fileDownloadService));
//                _context = context ?? throw new ArgumentNullException(nameof(context));
//                _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//            }

//            public async Task<RequestResponse<FileStreamResponse?>> Handle(
//                GetFileStreamQuery request,
//                CancellationToken cancellationToken)
//            {
//                try
//                {
//                    // 1. التحقق من صحة المدخلات
//                    if (string.IsNullOrWhiteSpace(request.FileId))
//                    {
//                        _logger.LogWarning("Empty file ID provided");
//                        return RequestResponse<FileStreamResponse?>.BadRequest("File ID is required");
//                    }

//                    // 2. البحث عن الملف في قاعدة البيانات
//                    var fileExists = await _context.Files
//                        .AsNoTracking()
//                        .FirstOrDefaultAsync(f => f.FileId == request.FileId, cancellationToken);

//                    if (fileExists == null)
//                    {
//                        _logger.LogWarning("File not found in database: {FileId}", request.FileId);
//                        return RequestResponse<FileStreamResponse?>.NotFound("File not found");
//                    }

//                    // 3. الحصول على تدفق الملف
//                    var result = await _fileDownloadService.GetFileStreamAsync(
//                        fileExists.FilePath,
//                        request.RangeHeader,
//                        cancellationToken);

//                    if (result == null)
//                    {
//                        _logger.LogError("Failed to get file stream for file: {FilePath}", fileExists.FilePath);
//                        return RequestResponse<FileStreamResponse?>.Fail("Failed to get file stream");
//                    }

//                    // 4. إضافة المعلومات الإضافية للاستجابة
//                    result = result with
//                    {
//                        FileName = fileExists.FileName,
//                        ContentType = fileExists.ContentType,
//                        FileSize = fileExists.Size,
//                        LastModified = fileExists.LastModified,
//                        ETag = fileExists.ETag
//                    };

//                    return RequestResponse<FileStreamResponse?>.Success(result);
//                }
//                catch (OperationCanceledException)
//                {
//                    _logger.LogWarning("Operation was canceled for file ID: {FileId}", request.FileId);
//                    throw;
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "Error occurred while processing file stream request for file ID: {FileId}", request.FileId);
//                    return RequestResponse<FileStreamResponse?>.InternalServerError("An error occurred while processing your request");
//                }
//            }
//        }
//    }

//    //public async Task<RequestResponse<FileStreamResponse?>> Handle(GetFileStreamQuery request, CancellationToken cancellationToken)
//    //{
//    //    var fileExists = await _context.Files.FirstOrDefaultAsync(f => f.FileId == request.FileId, cancellationToken);
//    //    if (fileExists == null)
//    //    {
//    //        return RequestResponse<FileStreamResponse>.Fail("File not found.");
//    //    }
//    //    var resalt = await _fileDownloadService.GetFileStreamAsync(fileExists.FilePath,request.RangeHeader, cancellationToken);
//    //    if(resalt == null)
//    //    {
//    //        return RequestResponse<FileStreamResponse>.Fail("Fail to get File Stream");
//    //    }
//    //    }

//    //    return RequestResponse<FileStreamResponse?>.Success(fileStreamResult);
//    //}
//}

//}
using FileStorage.Application.Contracts.DTOs.File.Result;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File;
using FileStorage.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Handler.File
{
    public class GetFileStreamQueryHandler : IRequestHandler<GetFileStreamQuery, RequestResponse<FileStreamResponse?>>
    {
        private readonly IFileDownloadService _fileDownloadService;
        private readonly FileDbContext _context;
        private readonly ILogger<GetFileStreamQueryHandler> _logger;

        public GetFileStreamQueryHandler(
            IFileDownloadService fileDownloadService,
            FileDbContext context,
            ILogger<GetFileStreamQueryHandler> logger)
        {
            _fileDownloadService = fileDownloadService ?? throw new ArgumentNullException(nameof(fileDownloadService));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<RequestResponse<FileStreamResponse?>> Handle(
            GetFileStreamQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                // 1. التحقق من صحة المدخلات
                if(request.FileId==Guid.Empty)
                {
                    _logger.LogWarning("Empty file ID provided");
                    return RequestResponse<FileStreamResponse?>.BadRequest("File ID is required");
                }

                // 2. البحث عن الملف في قاعدة البيانات
                //var fileExists = await _context.Files
                //    .AsNoTracking()
                //    .FirstOrDefaultAsync(f => f.FileId == request.FileId, cancellationToken);

                //if (fileExists == null)
                //{
                //    _logger.LogWarning("File not found in database: {FileId}", request.FileId);
                //    return RequestResponse<FileStreamResponse?>.NotFound("File not found");
                //}

                // 3. الحصول على تدفق الملف
                var result = await _fileDownloadService.GetFileStreamAsync(
                   request.FileId,
                    request.RangeHeader,
                    cancellationToken);

                if (result == null)
                {
                    _logger.LogError("Failed to get file stream ");
                    return RequestResponse<FileStreamResponse?>.Fail("Failed to get file stream");
                }

                // 4. إضافة المعلومات الإضافية للاستجابة
              
                return RequestResponse<FileStreamResponse?>.Success(result);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Operation was canceled for file ID: {FileId}", request.FileId);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing file stream request for file ID: {FileId}", request.FileId);
                return RequestResponse<FileStreamResponse?>.InternalServerError("An error occurred while processing your request");
            }
        }
    }
}