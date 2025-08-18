using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.DTOs.Files;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.SharedValidator
{
    public class FileUploadRequestValidator : AbstractValidator<FileUploadRequest>
    {
        public FileUploadRequestValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.FileName)
                .NotEmpty().WithMessage(localizer["FileNameRequired"]);

            RuleFor(x => x.ContentType)
                .NotEmpty().WithMessage(localizer["ContentTypeRequired"]);

            RuleFor(x => x.FileStream)
                .NotNull().WithMessage(localizer["FileContentRequired"])
                .Must(bytes => bytes?.Length > 0).WithMessage(localizer["FileContentEmpty"]);
        }
    }
}
