using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command
{
    public record UploadChunkCommand(
      Guid SessionId,
      int ChunkIndex,
      IFormFile Chunk,
      string ChunkHash,
      bool IsCompressed = false) : IRequest<RequestResponse<ChunkUploadResult>>;
}
