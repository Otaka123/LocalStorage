using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Command;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Validator
{
    public class UpdateTranscodingJobStatusCommandValidator : AbstractValidator<UpdateTranscodingJobStatusCommand>
    {
        public UpdateTranscodingJobStatusCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.JobId)
                .NotEmpty()
                .WithMessage(localizer["transcoding.jobId.required"]);

            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage(localizer["transcoding.status.invalid"]);

            When(x => x.Status == TranscodingStatus.Failed, () =>
            {
                RuleFor(x => x.ErrorMessage)
                    .NotEmpty()
                    .WithMessage(localizer["transcoding.errorMessage.required"]);
            });
        }
    }
}
