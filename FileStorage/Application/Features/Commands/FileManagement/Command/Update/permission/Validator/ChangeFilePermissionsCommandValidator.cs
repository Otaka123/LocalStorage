using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Commands.FileManagement.Command.Update.permission.Command;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Update.permission.Validator
{

    public class ChangeFilePermissionsCommandValidator : AbstractValidator<ChangeFilePermissionsCommand>
    {
        public ChangeFilePermissionsCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.FileId)
                .NotEmpty().WithMessage(localizer["FileIdRequired"]);

            RuleFor(x => x.PermissionsRequest)
                .NotNull().WithMessage(localizer["PermissionsRequired"]);

            RuleFor(x => x.ModuifiBy)
                .NotEmpty().WithMessage(localizer["PermissionsChangeReasonRequired"])
                .MaximumLength(500).WithMessage(localizer["PermissionsChangeReasonMaxLength"]);
        }
    }
}
