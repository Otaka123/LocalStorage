//using FileStorage.Application.Contracts.DTOs.File.Resalt;
//using FileStorage.Application.Contracts.Interfaces.Services;
//using FileStorage.Application.Features.Queries.FileQueries;
//using MediatR;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace FileStorage.Application.Features.Queries.Handler
//{
//    public class GetFileStorageUsageQueryHandler : IRequestHandler<GetFileStorageUsageQuery, RequestResponse<StorageUsageInfo>>
//    {
//        private readonly IFileDownloadService _fileDownloadService;

//        public GetFileStorageUsageQueryHandler(IFileDownloadService fileDownloadService)
//        {
//            _fileDownloadService = fileDownloadService ?? throw new ArgumentNullException(nameof(fileDownloadService));
//        }

//        public async Task<RequestResponse<StorageUsageInfo>> Handle(GetFileStorageUsageQuery request, CancellationToken cancellationToken)
//        {
//             await _fileDownloadService.GetStorageUsageAsync(request.UserId, request.Category, request.IncludeBreakdown);
//            return; RequestResponse<StorageUsageInfo>.Success(new StorageUsageInfo
//            {
//                UserId = request.UserId,
//                Category = request.Category,
//                IncludeBreakdown = request.IncludeBreakdown
//            });
//        }
//    }

//}
