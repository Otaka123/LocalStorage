//using Common.Application.Contracts.interfaces;
//using FileStorage.Application.Features.Commands.FileManagement.Command.Update.File.Command;
//using FluentValidation;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace FileStorage.Application.Features.Commands.FileManagement.Command.Update.File.Validator
//{
//    public class UpdateFileMetadataCommandValidator : AbstractValidator<UpdateFileMetadataCommand>
//    {
//        public UpdateFileMetadataCommandValidator(ISharedMessageLocalizer localizer)
//        {
//            RuleFor(x => x.FileId)
//                .NotEmpty().WithMessage(localizer["FileIdRequired"])
//                .MaximumLength(100).WithMessage(localizer["FileIdMaxLength"]);

//            RuleFor(x => x.Metadata)
//                .NotEmpty().WithMessage(localizer["MetadataRequired"])
//                .Must(metadata => metadata.Count <= 20)
//                .WithMessage(localizer["MetadataUpdateLimitExceeded"]);
//        }
//    }
//}
