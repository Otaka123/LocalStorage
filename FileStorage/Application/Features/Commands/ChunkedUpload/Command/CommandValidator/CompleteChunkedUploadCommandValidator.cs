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
    public class CompleteChunkedUploadCommandValidator : AbstractValidator<CompleteChunkedUploadCommand>
    {
        public CompleteChunkedUploadCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.SessionId)
                .NotEmpty().WithMessage(localizer["SessionIdRequired"]);

            RuleFor(x => x.FileId)
                .NotEmpty().WithMessage(localizer["FileIdRequired"]);

            RuleFor(x => x.FileHash)
                .NotEmpty().WithMessage(localizer["FileHashRequired"]);
        }
    }
}
