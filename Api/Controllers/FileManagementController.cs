using Common.Application.Common;
using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.Chunk.DTOs;
using FileStorage.Application.Contracts.DTOs.File.Resalt;
using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Application.Domain;
using FileStorage.Application.Features.Commands.FileManagement.Command.Delete.Command;
using FileStorage.Application.Features.Commands.FileManagement.Command.Update.File.Command;
using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.File.Command;
using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Mastersession.Command;
using FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File;
using FileStorage.Application.Features.Videos.Queries.VideoQueries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class FileManagementController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IAppLogger<FileManagementController> _logger;

        public FileManagementController(IMediator mediator, IAppLogger<FileManagementController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        protected ActionResult<RequestResponse<T>> HandleResult<T>(RequestResponse<T> response)
        {
            if (response.IsSuccess) return Ok(response);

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

        /// <summary>
        /// رفع ملف واحد (غير مجزأ)
        /// </summary>
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(RequestResponse<FileUploadResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RequestResponse<FileUploadResult>>> UploadFile(
            [FromForm] UploadFileCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        /// <summary>
        /// رفع عدة ملفات في عملية واحدة
        /// </summary>
        [HttpPost("bulk-upload")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(RequestResponse<BulkUploadResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RequestResponse<BulkUploadResult>>> UploadMultipleFiles(
            [FromForm] UploadMultipleFilesCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        /// <summary>
        /// إنشاء جلسة رئيسية لرفع عدة ملفات
        /// </summary>
        [HttpPost("master-session")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Guid>> CreateMasterSession(
            [FromBody] CreateMasterUploadSessionCommand command)
        {
            var sessionId = await _mediator.Send(command);
            return Ok(sessionId);
        }

        /// <summary>
        /// إكمال الجلسة الرئيسية للرفع
        /// </summary>
        [HttpPost("complete-master-session/{masterSessionId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CompleteMasterSession(Guid masterSessionId)
        {
            await _mediator.Send(new CompleteMasterUploadSessionCommand(masterSessionId));
            return NoContent();
        }

        /// <summary>
        /// حذف ملف نهائي
        /// </summary>
        [HttpDelete("hard-delete")]
        [ProducesResponseType(typeof(RequestResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RequestResponse<bool>>> HardDeleteFile(
            [FromBody] DeleteFileByIdCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        /// <summary>
        /// حذف ملف مؤقت (إخفاء)
        /// </summary>
        [HttpDelete("soft-delete")]
        [ProducesResponseType(typeof(RequestResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RequestResponse<bool>>> SoftDeleteFile(
            [FromBody] SoftDeleteByFileIdCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        /// <summary>
        /// تحديث محتوى ملف أو بياناته
        /// </summary>
        [HttpPut("update")]
        [ProducesResponseType(typeof(RequestResponse<FileUpdateResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RequestResponse<FileUpdateResult>>> UpdateFile(
            [FromBody] UpdateFileCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        /// <summary>
        /// تنزيل ملف مباشر
        /// </summary>
        [HttpGet("download/{fileId:guid}")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RequestResponse<DownloadResult>>> DownloadFile(Guid fileId)
        {
            var result = await _mediator.Send(new DownloadFileQuery(fileId));

            if (!result.IsSuccess)
                return HandleResult(result);

            return result.Data != null
                ? File(result.Data.File, result.Data.ContentType, result.Data.OriginalFileName)
                : NotFound(new ProblemDetails { Title = "File not found", Status = StatusCodes.Status404NotFound }

         );
        }

        /// <summary>
        /// الحصول على رابط تنزيل مؤقت
        /// </summary>
        [HttpGet("download-url/{fileId:guid}")]
        [ProducesResponseType(typeof(RequestResponse<FileDownloadUrlResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RequestResponse<FileDownloadUrlResult>>> GetDownloadUrl(Guid fileId)
        {
            var result = await _mediator.Send(new GetFileDownloadUrlQuery { FileId = fileId });
            return HandleResult(result);
        }

        /// <summary>
        /// الحصول على معلومات ملف
        /// </summary>
        [HttpGet("info/{fileId:guid}")]
        [ProducesResponseType(typeof(RequestResponse<FileInfoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RequestResponse<FileInfoDto>>> GetFileInfo(
            Guid fileId,
            [FromQuery] bool includeAccessInfo = false)
        {
            var query = new GetFileByIdQuery
            {
                FileId = fileId,
                IncludeAccessInfo = includeAccessInfo
            };

            var result = await _mediator.Send(query);
            return HandleResult(result);
        }

        /// <summary>
        /// التحقق من وجود ملف
        /// </summary>
        [HttpGet("exists/{fileId:guid}")]
        [ProducesResponseType(typeof(RequestResponse<FileExistenceResult>), StatusCodes.Status200OK)]
        public async Task<ActionResult<RequestResponse<FileExistenceResult>>> VerifyFileExists(Guid fileId)
        {
            var result = await _mediator.Send(new VerifyFileExistsQuery { FileId = fileId });
            return HandleResult(result);
        }

        /// <summary>
        /// بث فيديو (يدعم الاستمرارية)
        /// </summary>
        [HttpGet("stream-video/{fileId:guid}")]
        [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status206PartialContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> StreamVideo(
            Guid fileId,
            [FromQuery] string? quality = null,
            [FromHeader(Name = "Range")] string? rangeHeader = null)
        {
            RangeItemHeaderValue? range = null;
            if (!string.IsNullOrEmpty(rangeHeader))
            {
                RangeHeaderValue.TryParse(rangeHeader, out var rangeVal);
                range = rangeVal?.Ranges.FirstOrDefault();
            }

            var query = new StreamVideoQuery(fileId, quality, range);
            var result = await _mediator.Send(query);

            return File(
                result.Stream,
                result.ContentType,
                enableRangeProcessing: true);
        }

        /// <summary>
        /// الحصول على معلومات الفيديو
        /// </summary>
        [HttpGet("video-info/{fileId:guid}")]
        [ProducesResponseType(typeof(RequestResponse<VideoInfoDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<RequestResponse<VideoInfoDto>>> GetVideoInfo(Guid fileId)
        {
            var result = await _mediator.Send(new GetVideoInfoQuery(fileId));
            return HandleResult(result);
        }

        /// <summary>
        /// الحصول على ثيمبات الفيديو
        /// </summary>
        [HttpGet("video-thumbnails/{videoFileId:guid}")]
        [ProducesResponseType(typeof(RequestResponse<List<Thumbnail>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<RequestResponse<List<Thumbnail>>>> GetVideoThumbnails(Guid videoFileId)
        {
            var result = await _mediator.Send(new GetVideoThumbnailsQuery(videoFileId));
            return HandleResult(result);
        }
    }
}
