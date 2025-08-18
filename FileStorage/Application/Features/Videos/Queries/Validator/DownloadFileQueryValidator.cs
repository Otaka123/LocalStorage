using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File;
using FluentValidation;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Videos.Queries.Validator
{
    public class DownloadFileQueryValidator : AbstractValidator<DownloadFileQuery>
    {
        public DownloadFileQueryValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.FileId)
                .NotEmpty()
                .WithMessage(localizer["FileIdRequired"]);
        }
    }
}
