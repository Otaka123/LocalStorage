using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
using FileStorage.Application.Features.SharedValidator;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.CommandValidator
{
    public class ParallelUploadCommandValidator : AbstractValidator<ParallelUploadCommand>
    {
        public ParallelUploadCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.Files)
                .NotNull().WithMessage(localizer["FilesRequired"])
                .NotEmpty().WithMessage(localizer["FilesRequired"]);

            RuleForEach(x => x.Files)
                .SetValidator(new FileUploadRequestValidator(localizer));

            RuleFor(x => x.Category)
                .IsInEnum().WithMessage(localizer["InvalidFileCategory"]);

            RuleFor(x => x.FolderId)
                .NotEmpty().WithMessage(localizer["FolderIdRequired"]);

            RuleFor(x => x.MaxParallelism)
                .GreaterThan(0).WithMessage(localizer["MaxParallelismGreaterThanZero"])
                .LessThanOrEqualTo(20).WithMessage(localizer["MaxParallelismTooHigh"]);
        }
    }
}
