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
    public class SearchFilesQueryValidator : AbstractValidator<SearchFilesQuery>
    {
        public SearchFilesQueryValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.MinSize)
                .GreaterThanOrEqualTo(0).When(x => x.MinSize.HasValue).WithMessage(localizer["MinSizeMustBePositive"]);

            RuleFor(x => x.MaxSize)
                .GreaterThanOrEqualTo(0).When(x => x.MaxSize.HasValue).WithMessage(localizer["MaxSizeMustBePositive"]);

            RuleFor(x => x)
                .Must(x => x.MinSize == null || x.MaxSize == null || x.MinSize <= x.MaxSize)
                .WithMessage(localizer["MinSizeLessThanMax"]);

            RuleFor(x => x.UploadedAfter)
                .LessThanOrEqualTo(x => x.UploadedBefore.Value).When(x => x.UploadedBefore.HasValue && x.UploadedAfter.HasValue)
                .WithMessage(localizer["UploadedAfterBefore"]);
        }
    }
}
