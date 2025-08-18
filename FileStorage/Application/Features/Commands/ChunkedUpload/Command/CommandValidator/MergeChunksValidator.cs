using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.CommandValidator
{
    
    public class MergeChunksValidator : AbstractValidator<MergeChunksCommand>
    {
        public MergeChunksValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.SessionId)
                .NotEmpty().WithMessage(localizer["SessionIdRequired"]);


        }
    }
}
