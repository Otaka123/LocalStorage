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
    public class CreateTranscodingJobCommandValidator : AbstractValidator<CreateTranscodingJobCommand>
    {
        public CreateTranscodingJobCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.SourceFileId)
                .NotEmpty()
                .WithMessage(localizer["transcoding.sourceFileId.required"]);
        }
    }
}
