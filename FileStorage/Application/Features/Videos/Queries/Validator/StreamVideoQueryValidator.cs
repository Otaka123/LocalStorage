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
    public class StreamVideoQueryValidator : AbstractValidator<StreamVideoQuery>
    {
        public StreamVideoQueryValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.FileId)
                .NotEmpty()
                .WithMessage(localizer["FileIdRequired"]);

            RuleFor(x => x.Quality)
                .Must(quality => quality == null || ValidQualities.Contains(quality))
                .WithMessage(localizer["InvalidVideoQuality"]);
        }

        private static readonly HashSet<string> ValidQualities = new()
        {
            "144p", "240p", "360p", "480p", "720p", "1080p", "4k"
        };
    }
}
