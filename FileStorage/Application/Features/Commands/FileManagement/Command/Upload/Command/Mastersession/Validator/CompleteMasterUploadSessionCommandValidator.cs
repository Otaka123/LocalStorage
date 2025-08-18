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
    public class CompleteMasterUploadSessionCommandValidator : AbstractValidator<CompleteMasterUploadSessionCommand>
    {
        public CompleteMasterUploadSessionCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.MasterSessionId)
                .NotEmpty().WithMessage(localizer["MasterSessionId.Required"]);
        }
    }

}
