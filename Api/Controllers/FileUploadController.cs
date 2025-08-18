using Common.Application.Common;
using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Application.Domain.FileStorage.Application.Domain;
using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
using FileStorage.Application.Features.Commands.ChunkedUpload.Queries.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class FileUploadController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IAppLogger<FileUploadController> _logger;

        public FileUploadController(IMediator mediator, IAppLogger<FileUploadController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        protected ActionResult<RequestResponse<T>> HandleResult<T>(RequestResponse<T> response)
        {
            if (response.IsSuccess)
            {
                return Ok(response);
            }

            return response.ErrorR switch
            {
                ResponseError error => error.StatusCode switch
                {
                    400 => BadRequest(response),
                    401 => Unauthorized(response),
                    403 => Forbid(),
                    404 => NotFound(response),
                    409 => Conflict(response),
                    422 => UnprocessableEntity(response),
                    _ => StatusCode(error.StatusCode, response)
                },
                _ => StatusCode(StatusCodes.Status500InternalServerError, response)
            };
        }

        // إنشاء جلسة رفع مجزأة
        [HttpPost("create-session")]
        [ProducesResponseType(typeof(RequestResponse<ChunkedUploadSession>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RequestResponse<ChunkedUploadSession>>> CreateSession(
            [FromBody] CreateChunkedUploadSessionCommand command)
        {
            var result = await _mediator.Send(command);
            if (result.IsSuccess)
            {
                return CreatedAtAction(
                    nameof(GetSession),
                    new { sessionId = result.Data?.SessionId },
                    result
                );
            }
            return HandleResult(result);
        }

        // دمج الأجزاء بعد الرفع
        [HttpPost("merge")]
        [ProducesResponseType(typeof(RequestResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RequestResponse<bool>>> MergeChunks([FromBody] MergeChunksCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        // رفع متوازي لعدة ملفات
        [HttpPost("parallel-upload")]
        [ProducesResponseType(typeof(RequestResponse<ParallelUploadResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RequestResponse<ParallelUploadResult>>> ParallelUpload(
            [FromBody] ParallelUploadCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        // تحديث جلسة الرفع
        [HttpPatch("update-session")]
        [ProducesResponseType(typeof(RequestResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RequestResponse<bool>>> UpdateSession(
            [FromBody] UpdateChunkedUploadSessionCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        // التحقق من سلامة الأجزاء
        [HttpPost("verify-integrity")]
        [ProducesResponseType(typeof(RequestResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RequestResponse<bool>>> VerifyChunksIntegrity(
            [FromBody] VerifyChunksIntegrityCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        // الحصول على جميع الجلسات النشطة
        [HttpGet("active-sessions")]
        [ProducesResponseType(typeof(List<UploadSessionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UploadSessionDto>>> GetAllActiveSessions()
        {
            var result = await _mediator.Send(new GetAllActiveUploadSessionsQuery());
            return Ok(result);
        }

        // الحصول على جلسة محددة
        [HttpGet("session/{sessionId:guid}")]
        [ProducesResponseType(typeof(ChunkedUploadSession), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ChunkedUploadSession>> GetSession(Guid sessionId)
        {
            var query = new GetChunkedUploadSessionQuery { SessionId = sessionId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // الحصول على حالة التقدم للرفع
        [HttpGet("progress/{sessionId:guid}")]
        [ProducesResponseType(typeof(UploadProgressDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UploadProgressDto>> GetUploadProgress(Guid sessionId)
        {
            var query = new GetUploadstatusQuery { SessionId = sessionId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
