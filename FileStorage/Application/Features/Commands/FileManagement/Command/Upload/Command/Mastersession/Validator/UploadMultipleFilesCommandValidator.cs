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

    public class UploadMultipleFilesCommandValidator : AbstractValidator<UploadMultipleFilesCommand>
    {
        public UploadMultipleFilesCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.Files)
                .NotNull().WithMessage(localizer["FilesRequired"])
                .Must(files => files.Count > 0).WithMessage(localizer["FilesEmpty"]);

            RuleForEach(x => x.Files)
                .Must(file => file != null && file.Length > 0)
                .WithMessage(localizer["FileEmpty"]);

         

            //RuleFor(x => x.Metadata)
            //    .Must(m => m == null || m.Count <= 10)
            //    .WithMessage(localizer["MetadataTooManyItems"]);
        }

    }
}