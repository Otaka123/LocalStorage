using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Command;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Validator
{

    public class CreateVideoThumbnailCommandValidator : AbstractValidator<CreateVideoThumbnailCommand>
    {
        public CreateVideoThumbnailCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.VideoFileId)
                .NotEmpty()
                .WithMessage(localizer["thumbnail.videoFileId.required"]);

            RuleFor(x => x.ThumbnailPath)
                .NotEmpty()
                .WithMessage(localizer["thumbnail.path.required"]);

            RuleFor(x => x.Width)
                .GreaterThan(0)
                .WithMessage(localizer["thumbnail.width.invalid"]);

            RuleFor(x => x.Height)
                .GreaterThan(0)
                .WithMessage(localizer["thumbnail.height.invalid"]);

            RuleFor(x => x.CaptureTime)
                .GreaterThanOrEqualTo(TimeSpan.Zero)
                .WithMessage(localizer["thumbnail.captureTime.invalid"]);
        }
    }
}
