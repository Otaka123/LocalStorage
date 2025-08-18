//using Common.Application.Common;
//using Common.Application.Contracts.interfaces;
//using FileStorage.Application.Common.Extensions;
//using FileStorage.Application.Contracts.DTOs;
//using FileStorage.Application.Contracts.DTOs.Chunk;
//using FileStorage.Application.Contracts.DTOs.File.FileStorage.Application.Contracts.DTOs.File.Result;
//using FileStorage.Application.Contracts.DTOs.File.Resalt;
//using FileStorage.Application.Contracts.DTOs.Request;
//using FileStorage.Application.Contracts.Enum;
//using FileStorage.Application.Features;
//using FileStorage.Application.Features.Commands;
//using FileStorage.Application.Features.Commands.ChunkedUpload;
//using FileStorage.Application.Features.Commands.FileManagement.Command.Delete.Command;
//using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.File.Command;
//using FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File;
//using FileStorage.Application.Features.Videos.Queries.VideoQueries;
//using MediatR;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Net.Http.Headers;
//using RestSharp;
//using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

//namespace _3lamnyApi.Controllers.FileManagement
//{
//    [ApiController]
//    [Route("api/v{version:apiVersion}/files")]
//    [ApiVersion("1.0")]
//    public class FileController : ControllerBase
//    {
//        private readonly IMediator _mediator;
//        private readonly ISharedMessageLocalizer _localizer;
//        private readonly IAppLogger<FileController> _logger;

//        public FileController(IMediator mediator, ISharedMessageLocalizer localizer, IAppLogger<FileController> logger)
//        {
//            _mediator = mediator;
//            _localizer = localizer;
//            _logger = logger;
//        }
//        protected ActionResult<RequestResponse<T>> HandleResult<T>(RequestResponse<T> response)
//        {
//            if (response.IsSuccess)
//            {
//                return Ok(response); // إرجاع النتيجة مغلفة في RequestResponse
//            }

//            return response.ErrorR switch
//            {
//                ResponseError error => error.StatusCode switch
//                {
//                    400 => BadRequest(response),
//                    401 => Unauthorized(response),
//                    403 => Forbid(), // أو StatusCode(403, response)
//                    404 => NotFound(response),
//                    409 => Conflict(response),
//                    422 => UnprocessableEntity(response),
//                    _ => StatusCode(error.StatusCode, response)
//                },
//                _ => StatusCode(StatusCodes.Status500InternalServerError, response)
//            };
//        }
//        /// <summary>
//        /// Downloads a file by ID
//        /// </summary>
//        /// <param name="fileId">File identifier</param>
//        [HttpGet("{fileId}/DownloadUrl")]
//        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
//        public async Task<ActionResult<RequestResponse<FileDownloadUrlResult>>> DownloadFileUrl([FromRoute] Guid fileId)
//        {
//            try
//            {
//                var query = new GetFileDownloadUrlQuery
//                {
//                    FileId = fileId
//                };
//                var result = await _mediator.Send(query);

//                if (!result.IsSuccess)
//                {
//                    return HandleResult(result);
//                }

//                return File(result.Data.DownloadUrl, result.Message);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error downloading file: {FileId}", fileId);
//                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
//                {
//                    Title = "File download failed",
//                    Detail = ex.Message,
//                    Status = StatusCodes.Status500InternalServerError
//                });
//            }
//        }
//        /// <summary>
//        /// Uploads a single file
//        /// </summary>
//        /// <param name="request">File upload request with file and metadata</param>
//        /// <returns>Upload result with file details</returns>
//        [HttpPost("uploadSmOrAttachment")]
//        [Consumes("multipart/form-data")]
//        [ProducesResponseType(typeof(RequestResponse<FileUploadResult>), StatusCodes.Status201Created)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(typeof(RequestResponse<FileUploadResult>), StatusCodes.Status404NotFound)]
//        [ProducesResponseType(typeof(RequestResponse<FileUploadResult>), StatusCodes.Status409Conflict)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
//        [RequestSizeLimit(1_073_741_824)] // 1GB

//        public async Task<ActionResult<RequestResponse<FileUploadResult>>> UploadFile([FromForm] UploadFileFormRequest request)
//        {
//            if (request.File == null || request.File.Length == 0)
//            {
//                _logger.LogWarning("Attempt to upload empty file");
//                return BadRequest("File is empty");
//            }

//            try
//            {
//                var command = new UploadFileCommand
//                {
//                    File = request.File
//                };

//                var result = await _mediator.Send(command);

//                return result.IsSuccess switch
//                {
//                    true => CreatedAtAction(nameof(UploadFile),
//                            new { fileId = result.Data!.FileId },
//                            result),
//                    false when result.ErrorR == ResponseError.NotFound => NotFound(result),
//                    _ => HandleResult(result)
//                };
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error uploading file: {FileName}", request.File.FileName);
//                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
//                {
//                    Title = "File upload failed",
//                    Detail = ex.Message,
//                    Status = StatusCodes.Status500InternalServerError
//                });
//            }
//        }





//        #region File Operations

//        /// <summary>
//        /// Gets file information by ID
//        /// </summary>
//        /// <param name="fileId">File identifier</param>
//        /// <param name="includeMetadata">Whether to include metadata</param>
//        /// <param name="includeAccessInfo">Whether to include access information</param>
//        [HttpGet("{fileId}")]
//        [ProducesResponseType(typeof(RequestResponse<FileInfoDto>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
//        public async Task<ActionResult<RequestResponse<FileInfoDto>>> GetFileById(
//            [FromRoute] Guid fileId,
//            [FromQuery] bool includeAccessInfo = false)
//        {
//            try
//            {
//                var query = new GetFileByIdQuery
//                {
//                    FileId = fileId,
//                    IncludeAccessInfo = includeAccessInfo
//                };

//                var result = await _mediator.Send(query);
//                return HandleResult(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting file by ID: {FileId}", fileId);
//                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
//                {
//                    Title = "Failed to get file",
//                    Detail = ex.Message,
//                    Status = StatusCodes.Status500InternalServerError
//                });
//            }
//        }
      
//        /// <summary>
//        /// Downloads a file by ID
//        /// </summary>
//        /// <param name="fileId">File identifier</param>
//        [HttpGet("{fileId}/download")]
//        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
//        public async Task<ActionResult<RequestResponse<DownloadResult>>> DownloadFile([FromRoute] Guid fileId)
//        {
//            try
//            {
//                var query = new DownloadFileQuery(fileId);
           
//                var result = await _mediator.Send(query);

//                if (!result.IsSuccess)
//                {
//                    return HandleResult(result);
//                }

//                return File(result.Data!.File, result.Data.ContentType, result.Data.OriginalFileName);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error downloading file: {FileId}", fileId);
//                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
//                {
//                    Title = "File download failed",
//                    Detail = ex.Message,
//                    Status = StatusCodes.Status500InternalServerError
//                });
//            }
//        }
//        /// <summary>
//        /// Streams a video file by ID with support for partial content and quality selection
//        /// </summary>
//        /// <param name="fileId">The unique identifier of the video file</param>
//        /// <param name="rangeHeader">Range header for partial content requests</param>
//        /// <param name="quality">Requested video quality (e.g., 'hd', 'sd')</param>
//        /// <param name="cancellationToken">Cancellation token</param>
//        [HttpGet("{fileId}/stream")]
//        [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status206PartialContent)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status416RequestedRangeNotSatisfiable)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
//        public async Task<IActionResult> StreamVideo(
//            [FromRoute] Guid fileId,
//            [FromHeader(Name = "Range")] string? rangeHeader = null,
//            [FromQuery] string? quality = null,
//            CancellationToken cancellationToken = default)
//        {
//            try
//            {
//                // Parse range header if present
//                Microsoft.Net.Http.Headers.RangeItemHeaderValue? range = null;
//                if (!string.IsNullOrEmpty(rangeHeader))
//                {
//                    var rangeHeaderValue = RangeHeaderValue.Parse(rangeHeader);
//                    if (rangeHeaderValue.Ranges.Count > 0)
//                    {
//                        range = rangeHeaderValue.Ranges.First();
//                    }
//                }

//                var query = new StreamVideoQuery(fileId, quality, range, cancellationToken);
//                var response = await _mediator.Send(query, cancellationToken);

//                // Set common response headers
//                Response.Headers.Add("Content-Disposition",
//                    new ContentDispositionHeaderValue("inline")
//                    {
//                        FileName = response.FileName,
//                        FileNameStar = response.FileName // For UTF-8 filenames
//                    }.ToString());

//                Response.Headers.Add("Accept-Ranges", "bytes");
//                Response.Headers.Add("X-Content-Type-Options", "nosniff");
//                Response.Headers.Add("ETag", response.ETag);
//                Response.Headers.Add("Last-Modified", response.LastModified?.ToString("R"));

//                // Handle partial content
//                //if (response.IsPartial && response.Range != null && response.FileSize.HasValue)
//                //{
//                //    Response.StatusCode = StatusCodes.Status206PartialContent;
//                //    Response.Headers.Add("Content-Range",
//                // response.Range.ToContentRangeHeader(response.FileSize.Value));
//                //    return File(response.Stream, response.ContentType);
//                //}
//                if (response.IsPartial && response.Range != null && response.FileSize.HasValue)
//                {
//                    Response.StatusCode = StatusCodes.Status206PartialContent;
//                    Response.Headers.Add("Content-Range",
//                        response.Range.ToContentRangeHeader(response.FileSize.Value));

//                    return File(response.Stream, response.ContentType, enableRangeProcessing: true);
//                }

//                // Full content response
//                return File(response.Stream, response.ContentType);
//            }
//            catch (FileNotFoundException ex)
//            {
//                _logger.LogWarning(ex, "Video file not found: {FileId}", fileId);
//                return NotFound(new ProblemDetails
//                {
//                    Title = "Video not found",
//                    Detail = ex.Message,
//                    Status = StatusCodes.Status404NotFound
//                });
//            }
//            catch (ArgumentOutOfRangeException ex) when (ex.Message.Contains("range"))
//            {
//                _logger.LogWarning(ex, "Invalid range request for file: {FileId}", fileId);
//                return StatusCode(StatusCodes.Status416RequestedRangeNotSatisfiable, new ProblemDetails
//                {
//                    Title = "Invalid range request",
//                    Detail = ex.Message,
//                    Status = StatusCodes.Status416RequestedRangeNotSatisfiable
//                });
//            }
//            catch (OperationCanceledException)
//            {
//                _logger.LogInformation("Video streaming was canceled for file: {FileId}", fileId);
//                return StatusCode(499); // Client Closed Request
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error streaming video file: {FileId}", fileId);
//                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
//                {
//                    Title = "Video streaming failed",
//                    Detail = "An error occurred while streaming the video",
//                    Status = StatusCodes.Status500InternalServerError
//                });
//            }
//        }

//        #endregion

//        #region File Deletion

//        /// <summary>
//        /// Permanently deletes a file by ID
//        /// </summary>
//        /// <param name="fileId">File identifier</param>
//        /// <param name="request">Deletion request with reason</param>
//        [HttpDelete("{fileId}")]
//        [ProducesResponseType(typeof(RequestResponse<bool>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
//        public async Task<ActionResult<RequestResponse<bool>>> DeleteFile(
//            [FromRoute] Guid fileId,
//            [FromBody] DeleteFileRequest request)
//        {
//            try
//            {
//                var command = new DeleteFileByIdCommand
//                {
//                    FileId = fileId,
//                    DeletedBy = request.DeletedBy,
//                    Reason = request.Reason
//                };

//                var result = await _mediator.Send(command);
//                return HandleResult(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting file: {FileId}", fileId);
//                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
//                {
//                    Title = "File deletion failed",
//                    Detail = ex.Message,
//                    Status = StatusCodes.Status500InternalServerError
//                });
//            }
//        }

//        /// <summary>
//        /// Soft deletes a file by ID
//        /// </summary>
//        /// <param name="fileId">File identifier</param>
//        /// <param name="request">Deletion request with reason</param>
//        [HttpDelete("{fileId}/soft")]
//        [ProducesResponseType(typeof(RequestResponse<bool>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
//        public async Task<ActionResult<RequestResponse<bool>>> SoftDeleteFile(
//            [FromRoute] Guid fileId,
//            [FromBody] DeleteFileRequest request)
//        {
//            try
//            {
//                var command = new SoftDeleteByFileIdCommand
//                {
//                    FileId = fileId,
//                    DeletedBy = request.DeletedBy,
//                    Reason = request.Reason
//                };

//                var result = await _mediator.Send(command);
//                return HandleResult(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error soft deleting file: {FileId}", fileId);
//                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
//                {
//                    Title = "File soft deletion failed",
//                    Detail = ex.Message,
//                    Status = StatusCodes.Status500InternalServerError
//                });
//            }
//        }

//        #endregion




























//        ///// <summary>
//        ///// Gets file information by ID
//        ///// </summary>
//        ///// <param name="fileId">The ID of the file</param>
//        ///// <returns>File information details</returns>
//        //[HttpGet("{fileId}")]
//        //[ProducesResponseType(typeof(RequestResponse<FileInfoDto>), StatusCodes.Status200OK)]
//        //[ProducesResponseType(typeof(RequestResponse<FileInfoDto>), StatusCodes.Status404NotFound)]
//        //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
//        //public async Task<ActionResult<RequestResponse<FileInfoDto>>> GetFileInfo([FromRoute] string fileId)
//        //{
//        //    try
//        //    {
//        //        var query = new GetFileInfoQuery { FileId = fileId };
//        //        var result = await _mediator.Send(query);

//        //        return result.IsSuccess switch
//        //        {
//        //            true => Ok(result),
//        //            false when result.ErrorR == ResponseError.NotFound => NotFound(result),
//        //            _ => HandleResult(result)
//        //        };
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error getting file info for {FileId}", fileId);
//        //        return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
//        //        {
//        //            Title = "Failed to get file info",
//        //            Detail = ex.Message,
//        //            Status = StatusCodes.Status500InternalServerError
//        //        });
//        //    }
//        //}

//        ///// <summary>
//        ///// Starts a new chunked upload session
//        ///// </summary>
//        ///// <param name="request">Chunked upload start request</param>
//        ///// <returns>Upload session details</returns>
//        //[HttpPost("chunked/start")]
//        //[ProducesResponseType(typeof(RequestResponse<ChunkedUploadStartResult>), StatusCodes.Status201Created)]
//        //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
//        //public async Task<ActionResult<RequestResponse<ChunkedUploadStartResult>>> StartChunkedUpload([FromBody] StartChunkedUploadRequest request)
//        //{
//        //    try
//        //    {
//        //        var command = new StartChunkedUploadCommand
//        //        {
//        //            FileName = request.FileName,
//        //            ContentType = request.ContentType,
//        //            TotalFileSize = request.TotalFileSize,
//        //            Category = request.Category,
//        //            Metadata = request.Metadata
//        //        };

//        //        var result = await _mediator.Send(command);

//        //        return result.IsSuccess switch
//        //        {
//        //            true => CreatedAtAction(nameof(StartChunkedUpload),
//        //                    new { sessionId = result.Data!.SessionId },
//        //                    result),
//        //            _ => HandleResult(result)
//        //        };
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error starting chunked upload for {FileName}", request.FileName);
//        //        return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
//        //        {
//        //            Title = "Failed to start chunked upload",
//        //            Detail = ex.Message,
//        //            Status = StatusCodes.Status500InternalServerError
//        //        });
//        //    }
//        //}

//        ///// <summary>
//        ///// Uploads a chunk for an existing upload session
//        ///// </summary>
//        ///// <param name="sessionId">The upload session ID</param>
//        ///// <param name="chunkNumber">The chunk number</param>
//        ///// <param name="chunk">The chunk file data</param>
//        ///// <returns>Upload progress status</returns>
//        //[HttpPost("chunked/{sessionId}/upload/{chunkNumber}")]
//        //[Consumes("multipart/form-data")]
//        //[ProducesResponseType(typeof(RequestResponse<ChunkedUploadProgress>), StatusCodes.Status200OK)]
//        //[ProducesResponseType(typeof(RequestResponse<ChunkedUploadProgress>), StatusCodes.Status400BadRequest)]
//        //[ProducesResponseType(typeof(RequestResponse<ChunkedUploadProgress>), StatusCodes.Status404NotFound)]
//        //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
//        //public async Task<ActionResult<RequestResponse<ChunkedUploadProgress>>> UploadChunk(
//        //    [FromRoute] string sessionId,
//        //    [FromRoute] int chunkNumber,
//        //    [FromForm] IFormFile chunk)
//        //{
//        //    if (chunk == null || chunk.Length == 0)
//        //    {
//        //        return BadRequest("Chunk file is empty");
//        //    }

//        //    try
//        //    {
//        //        var command = new UploadChunkCommand
//        //        {
//        //            SessionId = sessionId,
//        //            ChunkNumber = chunkNumber,
//        //            Chunk = chunk
//        //        };

//        //        var result = await _mediator.Send(command);

//        //        return result.IsSuccess switch
//        //        {
//        //            true => Ok(result),
//        //            false when result.ErrorR == ResponseError.NotFound => NotFound(result),
//        //            _ => HandleResult(result)
//        //        };
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error uploading chunk {ChunkNumber} for session {SessionId}", chunkNumber, sessionId);
//        //        return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
//        //        {
//        //            Title = "Failed to upload chunk",
//        //            Detail = ex.Message,
//        //            Status = StatusCodes.Status500InternalServerError
//        //        });
//        //    }
//        //}

//        ///// <summary>
//        ///// Gets the current status of an upload session
//        ///// </summary>
//        ///// <param name="sessionId">The upload session ID</param>
//        ///// <returns>Current upload status</returns>
//        //[HttpGet("chunked/{sessionId}/status")]
//        //[ProducesResponseType(typeof(RequestResponse<ChunkedUploadStatus>), StatusCodes.Status200OK)]
//        //[ProducesResponseType(typeof(RequestResponse<ChunkedUploadStatus>), StatusCodes.Status404NotFound)]
//        //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
//        //public async Task<ActionResult<RequestResponse<ChunkedUploadStatus>>> GetUploadStatus([FromRoute] string sessionId)
//        //{
//        //    try
//        //    {
//        //        var query = new GetUploadStatusQuery { SessionId = sessionId };
//        //        var result = await _mediator.Send(query);

//        //        return result.IsSuccess switch
//        //        {
//        //            true => Ok(result),
//        //            false when result.ErrorR == ResponseError.NotFound => NotFound(result),
//        //            _ => BadRequest(result)
//        //        };
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error getting upload status for session {SessionId}", sessionId);
//        //        return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
//        //        {
//        //            Title = "Failed to get upload status",
//        //            Detail = ex.Message,
//        //            Status = StatusCodes.Status500InternalServerError
//        //        });
//        //    }
//        //}

//        ///// <summary>
//        ///// Cancels an ongoing upload session
//        ///// </summary>
//        ///// <param name="sessionId">The upload session ID</param>
//        ///// <returns>Operation result</returns>
//        //[HttpDelete("chunked/{sessionId}")]
//        //[ProducesResponseType(typeof(RequestResponse<bool>), StatusCodes.Status200OK)]
//        //[ProducesResponseType(typeof(RequestResponse<bool>), StatusCodes.Status404NotFound)]
//        //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
//        //public async Task<ActionResult<RequestResponse<bool>>> CancelUpload([FromRoute] string sessionId)
//        //{
//        //    try
//        //    {
//        //        var command = new CancelUploadCommand { SessionId = sessionId };
//        //        var result = await _mediator.Send(command);

//        //        return result.IsSuccess switch
//        //        {
//        //            true => Ok(result),
//        //            false when result.ErrorR == ResponseError.NotFound => NotFound(result),
//        //            _ => BadRequest(result)
//        //        };
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error canceling upload session {SessionId}", sessionId);
//        //        return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
//        //        {
//        //            Title = "Failed to cancel upload",
//        //            Detail = ex.Message,
//        //            Status = StatusCodes.Status500InternalServerError
//        //        });
//        //    }
//        //}




























//        //    [HttpPost("upload")]
//        //    [Consumes("multipart/form-data")]
//        //    [ProducesResponseType(typeof(FileUploadResult), StatusCodes.Status201Created)]
//        //    [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        //    [ProducesResponseType(StatusCodes.Status404NotFound)]
//        //    [ProducesResponseType(StatusCodes.Status409Conflict)]
//        //    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        //    public async Task<ActionResult<RequestResponse<FileUploadResult>>> UploadFile([FromForm] UploadFileFormRequest request)
//        //    {
//        //        if (request.File == null || request.File.Length == 0)
//        //        {
//        //            _logger.LogWarning("Attempt to upload empty file");
//        //            return BadRequest("File is empty");
//        //        }

//        //        try
//        //        {
//        //            var command = new UploadFileCommand
//        //            {
//        //                File = request.File,
//        //                Category = request.Category,
//        //                Metadata = request.Metadata?.ToDictionary(kvp => kvp.Key, kvp => (object)kvp.Value)
//        //            };

//        //            var result = await _mediator.Send(command);

//        //            return result.IsSuccess switch
//        //            {
//        //                true => CreatedAtAction(nameof(UploadFile),
//        //                        new { fileId = result.Data!.FileId },
//        //                        result),
//        //                false when result.ErrorR == ResponseError.NotFound => NotFound(result),
//        //                _ => HandleResult(result)
//        //            };
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            _logger.LogError(ex, "Error uploading file: {FileName}", request.File.FileName);
//        //            return StatusCode(StatusCodes.Status500InternalServerError, new
//        //            {
//        //                Message = "An error occurred while uploading the file",
//        //                Details = ex.Message
//        //            });
//        //        }
//        //    }
//        //    [HttpGet("download/{fileId}")]
//        //    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
//        //    [ProducesResponseType(StatusCodes.Status404NotFound)]
//        //    [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        //    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        //    public async Task<ActionResult<RequestResponse<DownloadResult>>> DownloadFile(
//        //[FromRoute] string fileId,
//        //CancellationToken cancellationToken = default)
//        //    {
//        //        if (string.IsNullOrWhiteSpace(fileId))
//        //        {
//        //            _logger.LogWarning("Attempt to download file with empty fileId");
//        //            return BadRequest("FileId is required");
//        //        }

//        //        try
//        //        {
//        //            var command = new GetFileCommand(fileId);
//        //            var result = await _mediator.Send(command);

//        //            return result.IsSuccess switch
//        //            {
//        //                true => Ok(result),
//        //                false when result.ErrorR == ResponseError.NotFound => NotFound(result),
//        //                _ => BadRequest(result)
//        //            };
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            _logger.LogError(ex, "Error downloading file with ID: {FileId}", fileId);
//        //            return StatusCode(StatusCodes.Status500InternalServerError, new
//        //            {
//        //                Message = "An error occurred while downloading the file",
//        //                Details = ex.Message
//        //            });
//        //        }
//        //    }
//        //    //[HttpGet("{fileId}")]
//        //    //[ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
//        //    //[ProducesResponseType(StatusCodes.Status400BadRequest)]
//        //    //[ProducesResponseType(StatusCodes.Status404NotFound)]
//        //    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        //    //public async Task<ActionResult<RequestResponse<FileStreamResponse>>> DownloadFile(string fileId)
//        //    //{
//        //    //    if (string.IsNullOrWhiteSpace(fileId))
//        //    //    {
//        //    //        _logger.LogWarning("Attempt to download file with empty ID");
//        //    //        return BadRequest("File ID is required");
//        //    //    }

//        //    //    try
//        //    //    {
//        //    //        var command = new GetFileCommand(fileId, "application/octet-stream");


//        //    //        var result = await _mediator.Send(command);

//        //    //        return result.IsSuccess switch
//        //    //        {
//        //    //            true => File(
//        //    //                result.Data.Stream,
//        //    //                result.Data.ContentType,
//        //    //                result.Data.FileName,
//        //    //                enableRangeProcessing: true),
//        //    //            false when result.ErrorR == ResponseError.NotFound => NotFound(result),
//        //    //            _ => HandleResult(result)
//        //    //        };
//        //    //    }
//        //    //    catch (Exception ex)
//        //    //    {
//        //    //        _logger.LogError(ex, "Error downloading file: {FileId}", fileId);
//        //    //        return StatusCode(StatusCodes.Status500InternalServerError, new
//        //    //        {
//        //    //            Message = "An error occurred while downloading the file",
//        //    //            Details = ex.Message
//        //    //        });
//        //    //    }
//        //    //}
//        //    [HttpDelete("{fileId}")]
//        //    [ProducesResponseType(StatusCodes.Status204NoContent)]
//        //    [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        //    [ProducesResponseType(StatusCodes.Status404NotFound)]
//        //    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        //    public async Task<ActionResult<RequestResponse<bool>>> DeleteFile(string fileId)
//        //    {
//        //        if (string.IsNullOrWhiteSpace(fileId))
//        //        {
//        //            _logger.LogWarning("Attempt to delete file with empty ID");
//        //            return BadRequest("File ID is required");
//        //        }

//        //        try
//        //        {
//        //            var command = new DeleteFileCommand(fileId);


//        //            var result = await _mediator.Send(command);

//        //            return result.IsSuccess switch
//        //            {
//        //                true => NoContent(),
//        //                false when result.ErrorR == ResponseError.NotFound => NotFound(result),
//        //                _ => HandleResult(result)
//        //            };
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            _logger.LogError(ex, "Error deleting file: {FileId}", fileId);
//        //            return StatusCode(StatusCodes.Status500InternalServerError, new
//        //            {
//        //                Message = "An error occurred while deleting the file",
//        //                Details = ex.Message
//        //            });
//        //        }
//        //    }
//        //    //// تحميل ملف
//        //    //[HttpGet("{fileId}")]
//        //    //[ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
//        //    //[ProducesResponseType(StatusCodes.Status404NotFound)]
//        //    //[ProducesResponseType(StatusCodes.Status400BadRequest)]
//        //    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        //    //public async Task<IActionResult> DownloadFile(string fileId)
//        //    //{
//        //    //    try
//        //    //    {
//        //    //        var command = new DownloadFileCommand { FileId = fileId };
//        //    //        var result = await _mediator.Send(command);

//        //    //        if (!result.IsSuccess)
//        //    //        {
//        //    //            return result.ErrorR switch
//        //    //            {
//        //    //                ResponseError.NotFound => NotFound(result.ErrorMessage),
//        //    //                ResponseError.Unauthorized => Unauthorized(result.ErrorMessage),
//        //    //                _ => BadRequest(result.ErrorMessage)
//        //    //            };
//        //    //        }

//        //    //        var fileResult = result.Data;
//        //    //        return File(
//        //    //            fileResult.ContentStream,
//        //    //            fileResult.ContentType,
//        //    //            fileResult.FileName,
//        //    //            enableRangeProcessing: true);
//        //    //    }
//        //    //    catch (Exception ex)
//        //    //    {
//        //    //        _logger.LogError(ex, "Error downloading file: {FileId}", fileId);
//        //    //        return StatusCode(StatusCodes.Status500InternalServerError, new
//        //    //        {
//        //    //            Message = "An error occurred while downloading the file",
//        //    //            Details = ex.Message
//        //    //        });
//        //    //    }
//        //    //}

//        //    //// حذف ملف
//        //    //[HttpDelete("{fileId}")]
//        //    //[ProducesResponseType(StatusCodes.Status204NoContent)]
//        //    //[ProducesResponseType(StatusCodes.Status404NotFound)]
//        //    //[ProducesResponseType(StatusCodes.Status400BadRequest)]
//        //    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        //    //public async Task<IActionResult> DeleteFile(string fileId)
//        //    //{
//        //    //    try
//        //    //    {
//        //    //        var command = new DeleteFileCommand { FileId = fileId };
//        //    //        var result = await _mediator.Send(command);

//        //    //        if (!result.IsSuccess)
//        //    //        {
//        //    //            return result.ErrorR switch
//        //    //            {
//        //    //                ResponseError.NotFound => NotFound(result.ErrorMessage),
//        //    //                ResponseError.Unauthorized => Unauthorized(result.ErrorMessage),
//        //    //                _ => BadRequest(result.ErrorMessage)
//        //    //            };
//        //    //        }

//        //    //        return NoContent();
//        //    //    }
//        //    //    catch (Exception ex)
//        //    //    {
//        //    //        _logger.LogError(ex, "Error deleting file: {FileId}", fileId);
//        //    //        return StatusCode(StatusCodes.Status500InternalServerError, new
//        //    //        {
//        //    //            Message = "An error occurred while deleting the file",
//        //    //            Details = ex.Message
//        //    //        });
//        //    //    }
//        //    //}
//        //    //       [HttpPost("upload")]
//        //    //       [Consumes("multipart/form-data")] // مهم لSwagger
//        //    //       public async Task<ActionResult<RequestResponse<FileUploadResult>>> UploadFile([FromForm] UploadFileFormRequest request)
//        //    //       {
//        //    //           if (request.File == null || request.File.Length == 0)
//        //    //               return BadRequest("File is empty");

//        //    //           var command = new UploadFileCommand
//        //    //           {
//        //    //               File = request.File,
//        //    //               Category = request.Category,
//        //    //               Metadata = request.Metadata?.ToDictionary(kvp => kvp.Key, kvp => (object)kvp.Value)
//        //    //           };

//        //    //           var result = await _mediator.Send(command);

//        //    //           try
//        //    //           {
//        //    //               return result.IsSuccess switch
//        //    //               {
//        //    //                   true => CreatedAtAction(nameof(UploadFile), new { id = result.Data!.FileId }, result),


//        //    //_ => HandleResult(result)
//        //    //               };
//        //    //           }
//        //    //           catch (Exception ex)
//        //    //           {
//        //    //               _logger.LogError(ex, "Error Upload File: {FileName}", request.File?.FileName ?? "");
//        //    //               return StatusCode(StatusCodes.Status500InternalServerError);
//        //    //           }
//        //    //       }

//        //[HttpPost("upload")]
//        //public async Task<ActionResult<RequestResponse<FileUploadResult>>> UploadFile([FromForm] IFormFile file, [FromForm] FileCategory category)
//        //{
//        //    if (file == null || file.Length == 0)
//        //        return BadRequest("File is empty");

//        //    var command = new UploadFileCommand
//        //    {
//        //        File = file,
//        //        Category = category,
//        //        Metadata = null // إذا أردت يمكنك دعم الميتاداتا من Body أو Query
//        //    };

//        //    var result = await _mediator.Send(command);

//        //    try
//        //    {
//        //        return result.IsSuccess switch
//        //        {
//        //            true => CreatedAtAction(nameof(UploadFile), new { id = result.Data!.FileId }, result),
//        //            false when result.ErrorR == ResponseError.NotFound => NotFound(result),
//        //            false when result.ErrorR == ResponseError.Conflict => Conflict(result),
//        //            _ => BadRequest(result)
//        //        };
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error Upload File: {CourseTitle}", file?.FileName ?? "");
//        //        return StatusCode(StatusCodes.Status500InternalServerError);
//        //    }
//        //}


//        //[HttpGet("{fileId}")]
//        //public async Task<IActionResult> GetFileInfo(string fileId)
//        //{
//        //    try
//        //    {
//        //        var query = new GetFileInfoQuery { FileId = fileId };
//        //        var result = await _mediator.Send(query);

//        //        return result.IsSuccess
//        //            ? Ok(result.Data)
//        //            : StatusCode((int)result.StatusCode, result.ErrorMessage);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error getting file info for {FileId}", fileId);
//        //        return StatusCode(500, "An error occurred while getting file info");
//        //    }
//        //}

//        //[HttpPost("chunked/start")]
//        //public async Task<IActionResult> StartChunkedUpload(
//        //    [FromBody] StartChunkedUploadCommand command)
//        //{
//        //    try
//        //    {
//        //        var result = await _mediator.Send(command);
//        //        return result.IsSuccess
//        //            ? Ok(result.Data)
//        //            : StatusCode((int)result.StatusCode, result.ErrorMessage);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error starting chunked upload");
//        //        return StatusCode(500, "An error occurred while starting chunked upload");
//        //    }
//        //}

//        //[HttpPost("chunked/{sessionId}/upload/{chunkNumber}")]
//        //public async Task<IActionResult> UploadChunk(
//        //    string sessionId,
//        //    int chunkNumber,
//        //    [FromForm] UploadChunkRequest request)
//        //{
//        //    try
//        //    {
//        //        var command = new UploadChunkCommand
//        //        {
//        //            SessionId = sessionId,
//        //            ChunkNumber = chunkNumber,
//        //            Chunk = request.Chunk
//        //        };

//        //        var result = await _mediator.Send(command);
//        //        return result.IsSuccess
//        //            ? Ok(result.Data)
//        //            : StatusCode((int)result.StatusCode, result.ErrorMessage);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error uploading chunk {ChunkNumber} for session {SessionId}",
//        //            chunkNumber, sessionId);
//        //        return StatusCode(500, "An error occurred while uploading chunk");
//        //    }
//        //}

//        //[HttpGet("chunked/{sessionId}/status")]
//        //public async Task<IActionResult> GetUploadStatus(string sessionId)
//        //{
//        //    try
//        //    {
//        //        var query = new GetUploadStatusQuery { SessionId = sessionId };
//        //        var result = await _mediator.Send(query);
//        //        return result.IsSuccess
//        //            ? Ok(result.Data)
//        //            : StatusCode((int)result.StatusCode, result.ErrorMessage);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error getting upload status for session {SessionId}", sessionId);
//        //        return StatusCode(500, "An error occurred while getting upload status");
//        //    }
//        //}

//        //[HttpDelete("chunked/{sessionId}")]
//        //public async Task<IActionResult> CancelUpload(string sessionId)
//        //{
//        //    try
//        //    {
//        //        var command = new CancelUploadCommand { SessionId = sessionId };
//        //        var result = await _mediator.Send(command);
//        //        return result.IsSuccess
//        //            ? Ok(result.Data)
//        //            : StatusCode((int)result.StatusCode, result.ErrorMessage);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error canceling upload session {SessionId}", sessionId);
//        //        return StatusCode(500, "An error occurred while canceling upload");
//        //    }
//        //}



       
//    }
//}
