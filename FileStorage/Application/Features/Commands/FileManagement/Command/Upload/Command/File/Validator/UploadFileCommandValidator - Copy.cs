using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.File.Command;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.File.Validator
{
    public class UploadFileCommandValidator : AbstractValidator<UploadFileCommand>
    {
        public UploadFileCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.File)
                .NotNull().WithMessage(localizer["FileRequired"])
                .Must(file => file.Length > 0).WithMessage(localizer["FileEmpty"]);

            

      
        }
    }
}
