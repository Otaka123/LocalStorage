using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.CommandValidator
{
    public class UploadChunkCommandValidator : AbstractValidator<UploadChunkCommand>
    {
        public UploadChunkCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.SessionId)
                .NotEmpty().WithMessage(localizer["SessionIdRequired"]);

            RuleFor(x => x.ChunkIndex)
                .GreaterThanOrEqualTo(0).WithMessage(localizer["ChunkIndexInvalid"]);

            RuleFor(x => x.Chunk)
                .NotNull().WithMessage(localizer["ChunkFileRequired"])
                .Must(file => file.Length > 0).WithMessage(localizer["ChunkFileEmpty"]);

            RuleFor(x => x.ChunkHash)
                .NotEmpty().WithMessage(localizer["ChunkHashRequired"]);
        }
    }
}
