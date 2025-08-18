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
//    public class GetFileVersionHistoryQueryHandler : IRequestHandler<GetFileVersionHistoryQuery, RequestResponse<FileVersionHistoryResult>>
//    {
//        private readonly IFileDownloadService _fileDownloadService;

//        public GetFileVersionHistoryQueryHandler(IFileDownloadService fileDownloadService)
//        {
//            _fileDownloadService = fileDownloadService ?? throw new ArgumentNullException(nameof(fileDownloadService));
//        }

//        public async Task<RequestResponse<FileVersionHistoryResult>> Handle(GetFileVersionHistoryQuery request, CancellationToken cancellationToken)
//        {
//            return await _fileDownloadService.GetFileVersionHistoryAsync(request.FileId, request.Limit);
//        }
//    }

//}
