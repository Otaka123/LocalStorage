//using Common.Application.Common;
//using Common.Application.Contracts.interfaces;
//using FileStorage.Application.Contracts.DTOs;
//using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
//using FileStorage.Application.Domain.FileStorage.Application.Domain;
//using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
//using MediatR;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace _3lamnyApi.Controllers.FileManagement
//{
//    [ApiController]
//    [Route("api/v{version:apiVersion}/[controller]")]
//    [ApiVersion("1.0")]
//    public class ChunkedUploadController : ControllerBase
//    {
//        private readonly IMediator _mediator;
//        private readonly IAppLogger<ChunkedUploadController> _logger;

//        public ChunkedUploadController(IMediator mediator,
//             IAppLogger<ChunkedUploadController> logger)
//        {
//            _mediator = mediator;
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
//        ///// <summary>
//        ///// إنشاء جلسة رفع مجزأ جديدة
//        ///// </summary>
//        //[HttpPost("create-session")]
//        //public async Task<ActionResult<RequestResponse<ChunkedUploadSession>>> CreateSession(
//        //    [FromBody] CreateChunkedUploadSessionCommand command)
//        //{
//        //    var result = await _mediator.Send(command);
//        //    return Ok(result);
//        //}
//        /// <summary>
//        /// Creates a new chunked upload session
//        /// </summary>
//        //[HttpPost("create-session")]
//        //[ProducesResponseType(typeof(RequestResponse<ChunkedUploadSession>), StatusCodes.Status201Created)]
//        //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        //public async Task<ActionResult<RequestResponse<ChunkedUploadSession>>> CreateSession([FromBody] CreateChunkedUploadSessionCommand command)
//        //{
//        //    var result = await _mediator.Send(command);
//        //    //return result.IsSuccess
//        //        //? CreatedAtAction(nameof(CreateSession), new { sessionId = result.Data?.SessionId ,FileId= result.Data.FileId}, result)
//        //    return  HandleResult(result);
//        //}
//        ///// <summary>
//        ///// رفع جزء واحد من الملف
//        ///// </summary>
//        //[HttpPost("{sessionId}/upload-chunk")]
//        //public async Task<ActionResult<RequestResponse<ChunkUploadResult>>> UploadChunk(
//        //    Guid sessionId,
//        //    [FromForm] int chunkIndex,
//        //    [FromForm] IFormFile chunk,
//        //    [FromForm] string chunkHash,
//        //    [FromForm] bool isCompressed = false)
//        //{
//        //    var command = new UploadChunkCommand(sessionId, chunkIndex, chunk, chunkHash, isCompressed);
//        //    var result = await _mediator.Send(command);
//        //    return Ok(result);
//        //}
//        /// <summary>
//        /// Uploads a single chunk
//        /// </summary>
//        [HttpPost("upload-chunk")]
//        [Consumes("multipart/form-data")]
//        [ProducesResponseType(typeof(RequestResponse<ChunkUploadResult>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        [RequestSizeLimit(50_000_000)] // 50MB max per chunk
//        public async Task<ActionResult<RequestResponse<ChunkUploadResult>>> UploadChunk([FromForm] UploadChunkCommand command)
//        {
//            var result = await _mediator.Send(command);
//            return HandleResult(result);
//        }
//        ///// <summary>
//        ///// إكمال عملية الرفع بعد رفع كل الأجزاء
//        ///// </summary>
//        //[HttpPost("complete-upload")]
//        //public async Task<ActionResult<RequestResponse<FileUploadResult>>> CompleteUpload(
//        //    [FromBody] CompleteChunkedUploadCommand command)
//        //{
//        //    var result = await _mediator.Send(command);
//        //    return Ok(result);
//        //}

//        /// <summary>
//        /// Completes the chunked upload and assembles the file
//        /// </summary>
//        [HttpPost("complete")]
//        [ProducesResponseType(typeof(RequestResponse<FileUploadResult>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        public async Task<ActionResult<RequestResponse<FileUploadResult>>> CompleteUpload([FromBody] CompleteChunkedUploadCommand command)
//        {
//            var result = await _mediator.Send(command);
//            return HandleResult(result);
//        }
//        ///// <summary>
//        ///// إلغاء جلسة رفع
//        ///// </summary>
//        //[HttpDelete("{sessionId}/cancel")]
//        //public async Task<ActionResult<RequestResponse<bool>>> CancelUpload(Guid sessionId)
//        //{
//        //    var result = await _mediator.Send(new CancelUploadCommand { SessionId = sessionId });
//        //    return Ok(result);
//        //}

//        /// <summary>
//        /// Cancels the chunked upload session
//        /// </summary>
//        [HttpDelete("cancel/{sessionId:guid}")]
//        [ProducesResponseType(typeof(RequestResponse<bool>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        public async Task<ActionResult<RequestResponse<bool>>> CancelUpload(Guid sessionId)
//        {
//            var result = await _mediator.Send(new CancelUploadCommand { SessionId = sessionId });
//            return HandleResult(result);
//        }
//        ///// <summary>
//        ///// تمديد صلاحية جلسة الرفع
//        ///// </summary>
//        //[HttpPatch("{sessionId}/extend")]
//        //public async Task<ActionResult<RequestResponse<bool>>> ExtendSession(
//        //    Guid sessionId,
//        //    [FromQuery] int additionalMinutes)
//        //{
//        //    var command = new ExtendChunkedUploadSessionCommand(sessionId, TimeSpan.FromMinutes(additionalMinutes));
//        //    var result = await _mediator.Send(command);
//        //    return Ok(result);
//        //}

//        /// <summary>
//        /// Extends the expiration time of an upload session
//        /// </summary>
//        [HttpPatch("extend")]
//        [ProducesResponseType(typeof(RequestResponse<bool>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        public async Task<ActionResult<RequestResponse<bool>>> ExtendSession([FromBody] ExtendChunkedUploadSessionCommand command)
//        {
//            var result = await _mediator.Send(command);
//            return HandleResult(result);
//        }
//        ///// <summary>
//        ///// الحصول على حالة جلسة الرفع
//        ///// </summary>
//        //[HttpGet("{sessionId}/status")]
//        //public async Task<ActionResult<ChunkedUploadStatus>> GetStatus(Guid sessionId)
//        //{
//        //    var result = await _mediator.Send(new GetUploadStatusCommand { SessionId = sessionId });
//        //    return Ok(result);
//        //}
//        /// <summary>
//        /// Gets the current upload status
//        /// </summary>
//        [HttpGet("status/{sessionId:guid}")]
//        [ProducesResponseType(typeof(ChunkedUploadStatus), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<ActionResult<ChunkedUploadStatus>> GetUploadStatus(Guid sessionId)
//        {
//            var result = await _mediator.Send(new GetUploadStatusCommand { SessionId = sessionId });
//            return Ok(result);
//        }

//        ///// <summary>
//        ///// استئناف جلسة رفع موقوفة
//        ///// </summary>
//        //[HttpPost("{sessionId}/resume")]
//        //public async Task<ActionResult<ChunkedUploadSession>> ResumeSession(
//        //    Guid sessionId,
//        //    [FromBody] int[] missingChunks)
//        //{
//        //    var command = new ResumeChunkedUploadSessionCommand
//        //    {
//        //        SessionId = sessionId,
//        //        MissingChunks = missingChunks
//        //    };

//        //    var result = await _mediator.Send(command);
//        //    return Ok(result);
//        //}
//        /// <summary>
//        /// Resumes an existing session and specifies missing chunks
//        /// </summary>
//        [HttpPost("resume")]
//        [ProducesResponseType(typeof(ChunkedUploadSession), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        public async Task<ActionResult<ChunkedUploadSession>> ResumeSession([FromBody] ResumeChunkedUploadSessionCommand command)
//        {
//            var result = await _mediator.Send(command);
//            return Ok(result);
//        }
//    }
//}
