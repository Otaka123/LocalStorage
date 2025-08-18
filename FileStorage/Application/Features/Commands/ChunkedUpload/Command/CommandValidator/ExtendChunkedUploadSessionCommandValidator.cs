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
    public class ExtendChunkedUploadSessionCommandValidator : AbstractValidator<ExtendChunkedUploadSessionCommand>
    {
        public ExtendChunkedUploadSessionCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.SessionId)
                .NotEmpty()
                .WithMessage(localizer["SessionId.Required"]);

            RuleFor(x => x.AdditionalTime)
                .GreaterThan(TimeSpan.Zero)
                .WithMessage(localizer["AdditionalTime.MustBeGreaterThanZero"]);
        }
    }

}
