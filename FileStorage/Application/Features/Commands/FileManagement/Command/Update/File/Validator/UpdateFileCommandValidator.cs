using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Commands.FileManagement.Command.Update.File.Command;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Update.File.Validator
{
    public class UpdateFileCommandValidator : AbstractValidator<UpdateFileCommand>
    {
        public UpdateFileCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.FileId)
                .NotEmpty().WithMessage(localizer["FileIdRequired"]);
                //.MaximumLength(100).WithMessage(localizer["FileIdMaxLength"]);

            RuleFor(x => x.ModificationReason)
                .NotEmpty().WithMessage(localizer["ModificationReasonRequired"])
                .MaximumLength(500).WithMessage(localizer["ModificationReasonMaxLength"]);

            When(x => x.NewFileStream != null, () =>
            {
                RuleFor(x => x.NewFileName)
                    .NotEmpty().WithMessage(localizer["NewFileNameRequired"])
                    .MaximumLength(255).WithMessage(localizer["NewFileNameMaxLength"]);
            });

            //RuleFor(x => x.MetadataUpdates)
            //    .Must(metadata => metadata == null || metadata.Count <= 20)
            //    .WithMessage(localizer["MetadataUpdateLimitExceeded"]);
        }
    }
}
