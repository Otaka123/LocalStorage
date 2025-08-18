//using Common.Application.Common;
//using FileStorage.Application.Contracts.DTOs;
//using FileStorage.Application.Contracts.Interfaces.Services;
//using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
//using MediatR;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace _3lamnyApi.Controllers.CourseManagement
//{
//    [ApiController]
//    [Route("api/upload")]
//    public class UploadController : ControllerBase
//    {
//        private readonly IMediator _mediator;

//        public UploadController(IMediator mediator)
//        {
//            _mediator = mediator;
//        }
//        [HttpPost("session")]
//        [Consumes("multipart/form-data")]
//        [RequestSizeLimit(1_073_741_824)] // 1GB

//        public async Task<IActionResult> CreateSession(
//               [FromForm] CreateChunkedUploadSessionCommand command,
//               CancellationToken cancellationToken)
//        {
//            if (command.File == null || command.File.Length == 0)
//            {
//                return BadRequest("File must be provided and non-empty.");
//            }

//            var result = await _mediator.Send(command, cancellationToken);

//            if (!result.IsSuccess)
//                return BadRequest(result); // يحتوي على الرسالة

//            return Ok(result);
//        }

//        [HttpGet("status")]
//        public async Task<IActionResult> GetStatus([FromQuery] Guid sessionId)
//        {
//            var result = await _mediator.Send(new GetUploadStatusCommand { SessionId = sessionId });
//            return Ok(result);
//        }

//        [HttpPost("chunk")]
//        public async Task<IActionResult> UploadChunk([FromForm] UploadChunkCommand command)
//        {
//            var result = await _mediator.Send(command);
//            return Ok(result);
//        }

//        [HttpPost("verify")]
//        public async Task<IActionResult> VerifyChunks([FromBody] VerifyChunksIntegrityCommand command)
//        {
//            var result = await _mediator.Send(command);
//            return Ok(result);
//        }

//        [HttpPost("merge")]
//        public async Task<IActionResult> MergeChunks([FromBody] MergeChunksCommand command)
//        {
//            var result = await _mediator.Send(command);
//            return Ok(result);
//        }

//        [HttpPost("cancel")]
//        public async Task<IActionResult> CancelUpload([FromBody] CancelUploadCommand command)
//        {
//            var result = await _mediator.Send(command);
//            return Ok(result);
//        }
//    }
//}
////    [Route("api/[controller]")]
////    [ApiController]
////    public class VideoController : ControllerBase
////    {
////        private readonly IFileService _fileService;
////        private readonly ILogger<VideoController> _logger;
////        private readonly IMediator _mediator;

////        public VideoController(IFileService fileService, ILogger<VideoController> logger, IMediator mediator)
////        {
////            _fileService = fileService;
////            _logger = logger;
////            _mediator = mediator;
////        }

////        [HttpGet("stream/{fileId}")]
////        [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
////        [ProducesResponseType(typeof(RequestResponse<string>), StatusCodes.Status404NotFound)]
////        [ProducesResponseType(typeof(RequestResponse<string>),StatusCodes.Status400BadRequest)]
////        public async Task<IActionResult> StreamVideo(
////            [FromRoute] string fileId,
////            [FromQuery] string? quality = null,
////            CancellationToken cancellationToken = default)
////        {
////            try
////            {
////                var result = await _fileService.StreamVideoAsync(fileId, quality, cancellationToken);

////                if (!result.IsSuccess)
////                    return HandleError(result);

////                var videoResult = result.Data;

////                // إرجاع الفيديو كـ stream مع دعم Range Processing
////                return new FileStreamResult(result.Data!.File, result.Data.ContentType)
////                {
////                    EnableRangeProcessing = true
////                };
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Error streaming video {FileId}", fileId);
////                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
////                {
////                    Title = "Error streaming video",
////                    Detail = ex.Message
////                });
////            }
////        }

////        [HttpGet("{fileId}")]
////        [ProducesResponseType(typeof(RequestResponse<VideoInfoDto>), StatusCodes.Status200OK)]
////        [ProducesResponseType(typeof(RequestResponse<string>), StatusCodes.Status404NotFound)]
////        public async Task<IActionResult> GetVideoInfo(string fileId)
////        {
////            var result = await _fileService.GetVideoInfoAsync(fileId);
////            return result.IsSuccess ? Ok(result) : NotFound(result);
////        }

////        private IActionResult HandleError<T>(RequestResponse<T> response)
////        {
////            return response.ErrorR switch

////            {

////                ResponseError error => error.StatusCode switch
////                {
////                    400 => BadRequest(response),
////                    401 => Unauthorized(response),
////                    403 => Forbid(), // أو StatusCode(403, response)
////                    404 => NotFound(response),
////                    409 => Conflict(response),
////                    422 => UnprocessableEntity(response),
////                    _ => StatusCode(error.StatusCode, response)
////                },
////                _ => StatusCode(StatusCodes.Status500InternalServerError, response)
////            };
////        }
////        //// POST api/videos/upload
////        //[HttpPost("upload")]
////        //[Consumes("multipart/form-data")]
////        //[ProducesResponseType(typeof(RequestResponse<FileUploadResult>), StatusCodes.Status201Created)]
////        //[ProducesResponseType(typeof(RequestResponse<string>), StatusCodes.Status400BadRequest)]
////        //public async Task<IActionResult> UploadVideo([FromForm] UploadVideoRequest request)
////        //{
////        //    var command = new UploadVideoCommand
////        //    {
////        //        File = request.File,
////        //        Title = request.Title,
////        //        Description = request.Description,
////        //        Metadata = request.Metadata
////        //    };

////        //    var result = await _mediator.Send(command);

////        //    return result.IsSuccess
////        //        ? CreatedAtAction(nameof(GetVideoInfo), new { fileId = result.Data!.FileId }, result)
////        //        : BadRequest(result);
////        //}
////        [HttpDelete("{fileId}")]
////        [ProducesResponseType(typeof(RequestResponse<bool>), StatusCodes.Status200OK)]
////        [ProducesResponseType(typeof(RequestResponse<string>), StatusCodes.Status404NotFound)]
////        public async Task<IActionResult> DeleteVideo(string fileId)
////        {
////            var result = await _fileService.DeleteFileAsync(fileId);
////            return result.IsSuccess ? Ok(result) : NotFound(result);
////        }
////        [HttpGet("{fileId}/presigned-url")]
////        [ProducesResponseType(typeof(RequestResponse<string>), StatusCodes.Status200OK)]
////        [ProducesResponseType(typeof(RequestResponse<string>), StatusCodes.Status404NotFound)]
////        public async Task<IActionResult> GeneratePreSignedUrl(
////       string fileId,
////       [FromQuery] int expiryMinutes = 60,
////       [FromQuery] string? contentType = null)
////        {
////            var expiryTime = DateTime.UtcNow.AddMinutes(expiryMinutes);
////            var result = await _fileService.GeneratePreSignedUrlAsync(fileId, expiryTime, contentType);

////            return result.IsSuccess ? Ok(result) : NotFound(result);
////        }
////        protected ActionResult<RequestResponse<T>> HandleResult<T>(RequestResponse<T> response)
////        {
////            if (response.IsSuccess)
////            {
////                return Ok(response); // إرجاع النتيجة مغلفة في RequestResponse
////            }

////            return response.ErrorR switch
////            {
////                ResponseError error => error.StatusCode switch
////                {
////                    400 => BadRequest(response),
////                    401 => Unauthorized(response),
////                    403 => Forbid(), // أو StatusCode(403, response)
////                    404 => NotFound(response),
////                    409 => Conflict(response),
////                    422 => UnprocessableEntity(response),
////                    _ => StatusCode(error.StatusCode, response)
////                },
////                _ => StatusCode(StatusCodes.Status500InternalServerError, response)
////            };
////        }
////    }

////}
