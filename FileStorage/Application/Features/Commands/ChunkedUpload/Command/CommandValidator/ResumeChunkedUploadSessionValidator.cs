using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.CommandValidator
{
    public class ResumeChunkedUploadSessionCommandValidator : AbstractValidator<ResumeChunkedUploadSessionCommand>
    {
        public ResumeChunkedUploadSessionCommandValidator()
        {
            RuleFor(x => x.SessionId)
                .NotEmpty().WithMessage("Session ID is required");

            RuleFor(x => x.MissingChunks)
                .NotEmpty().WithMessage("Missing chunks array cannot be empty")
                .Must(chunks => chunks.All(c => c >= 0))
                .WithMessage("All chunk indexes must be positive numbers");
        }
    }
}
