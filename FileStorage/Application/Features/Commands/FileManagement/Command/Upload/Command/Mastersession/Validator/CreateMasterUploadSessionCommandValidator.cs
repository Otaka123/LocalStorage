using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Mastersession.Command;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Mastersession.Validator
{
    public class CreateMasterUploadSessionCommandValidator : AbstractValidator<CreateMasterUploadSessionCommand>
    {
        public CreateMasterUploadSessionCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.CourseId)
                .NotEmpty().WithMessage(localizer["CourseId.Required"]);
        }
    }

}
