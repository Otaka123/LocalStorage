using Common.Application.Contracts.interfaces;
using FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Command;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Upload.Command.Videos.Validator
{
    public class DeleteVideoThumbnailCommandValidator : AbstractValidator<DeleteVideoThumbnailCommand>
    {
        public DeleteVideoThumbnailCommandValidator(ISharedMessageLocalizer localizer)
        {
            RuleFor(x => x.ThumbnailId)
                .NotEmpty()
                .WithMessage(localizer["thumbnail.id.required"]);
        }
    }
}
