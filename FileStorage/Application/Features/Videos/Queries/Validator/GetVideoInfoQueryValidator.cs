using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Videos.Queries.VideoQueries;
using FluentValidation;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Videos.Queries.Validator
{
    public class GetVideoInfoQueryValidator : AbstractValidator<GetVideoInfoQuery>
    {
        public GetVideoInfoQueryValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.FileId)
                .NotEmpty()
                .WithMessage(localizer["FileIdRequired"]);
        }
    }
}
