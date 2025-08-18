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
//    public class GetFileMetadataQueryHandler : IRequestHandler<GetFileMetadataQuery, RequestResponse<FileMetadataDto>>
//    {
//        private readonly IFileMetadataExtractor _fileDownloadService;

//        public GetFileMetadataQueryHandler(IFileMetadataExtractor fileDownloadService)
//        {
//            _fileDownloadService = fileDownloadService ?? throw new ArgumentNullException(nameof(fileDownloadService));
//        }

//        public async Task<RequestResponse<FileMetadataDto>> Handle(GetFileMetadataQuery request, CancellationToken cancellationToken)
//        {
//            return await _fileDownloadService.GetFileMetadataAsync(request.FileId, request.FilterFields);
//        }
//    }
//}
