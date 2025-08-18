//using AutoMapper;
//using FileStorage.Application.Contracts.DTOs.Chunk;
//using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using static System.Runtime.InteropServices.JavaScript.JSType;

//namespace FileStorage.Application.Contracts.MappingProfiles
//{
//    public class FileUploadProfile : Profile
//    {
//        public FileUploadProfile()
//        {
//            CreateMap<StartChunkedUploadRequest, CreateChunkedUploadSessionCommand>()
//                .ForCtorParam("OriginalFileName", opt => opt.MapFrom(src => src.FileName))
//                .ForCtorParam("ContentType", opt => opt.MapFrom(src => src.ContentType))
//                .ForCtorParam("TotalFileSize", opt => opt.MapFrom(src => src.TotalFileSize))
//                .ForCtorParam("TotalChunks", opt => opt.MapFrom(src => src.totalChunks))
//                .ForCtorParam("Category", opt => opt.MapFrom(src => src.Category))
//                .ForCtorParam("Metadata", opt => opt.MapFrom(src => src.GetMetadataWithExpiration()));

//        }
//    }
//}
