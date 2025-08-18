using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Validator.File
{
    public class GetUploadStatusQueryValidator : AbstractValidator<GetFileByIdQuery>
    {
        public GetUploadStatusQueryValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.FileId)
                .NotEmpty().WithMessage(localizer["FileIdRequired"]);
        }
    }
}
