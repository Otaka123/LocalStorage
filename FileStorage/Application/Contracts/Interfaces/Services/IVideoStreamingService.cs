using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.File.Result;
using FileStorage.Application.Domain;
using Microsoft.Net.Http.Headers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{
    public interface IVideoStreamingService
    {

        //Task<FileStreamResponse> StreamVideoAsync(
        //       string fileId,
        //       string? quality = null,
        //       RangeItemHeaderValue? range = null,
        //       CancellationToken cancellationToken = default);
        Task<FileStreamResponse> StreamVideoAsync(
            Guid fileId,
            string? quality = null,
            RangeItemHeaderValue? range = null,
            CancellationToken cancellationToken = default);
        Task<VideoInfoDto> GetVideoInfoAsync(Guid fileId, CancellationToken cancellationToken = default);
        //Task<RequestResponse<VideoStreamingResult>> StreamVideoAsync(
        //string fileId,
        //string? quality = null,
        //CancellationToken cancellationToken = default);

        //Task<RequestResponse<VideoInfoDto>> GetVideoInfoAsync(string fileId);
        ////Task<string> ResolveVideoQualityPath(StoredFile fileEntity, string? quality);
    }
}
