using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Commands.FileManagement.Queries.Queries.File.NewFeatures;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Queries.Validator.File.NewFeatures
{

    public class GetFileVersionHistoryQueryValidator : AbstractValidator<GetFileVersionHistoryQuery>
    {
        public GetFileVersionHistoryQueryValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.FileId)
                .NotEmpty().WithMessage(localizer["FileIdRequired"]);

            RuleFor(x => x.Limit)
                .GreaterThan(0).WithMessage(localizer["LimitMustBePositive"]);
        }
    }
}
