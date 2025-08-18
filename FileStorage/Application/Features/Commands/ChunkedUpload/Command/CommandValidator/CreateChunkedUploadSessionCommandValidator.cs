//using Common.Application.Contracts.interfaces;
//using FileStorage.Application.Features.Commands.ChunkedUpload.Command.Command;
//using FluentValidation;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace FileStorage.Application.Features.Commands.ChunkedUpload.Command.CommandValidator
//{
//    public class CreateChunkedUploadSessionCommandValidator : AbstractValidator<CreateChunkedUploadSessionCommand>
//    {
//        public CreateChunkedUploadSessionCommandValidator(ISharedMessageLocalizer localizer)
//        {
//            RuleFor(x => x.OriginalFileName)
//                .NotEmpty().WithMessage(localizer["OriginalFileNameRequired"]);

//            //RuleFor(x => x.ContentType)
//            //    .NotEmpty().WithMessage(localizer["ContentTypeRequired"]);

//            RuleFor(x => x.TotalFileSize)
//                .GreaterThan(0).WithMessage(localizer["TotalFileSizeMustBeGreaterThanZero"]);

//            RuleFor(x => x.TotalChunks)
//                .GreaterThan(0).WithMessage(localizer["TotalChunksMustBeGreaterThanZero"]);

//            //RuleFor(x => x.Category)
//            //    .IsInEnum().WithMessage(localizer["InvalidCategory"]);

//            //RuleFor(x => x.Metadata)
//            //    .Must(m => m == null || m.Count <= 10)
//            //    .WithMessage(localizer["MetadataTooManyItems"]);
//        }
//    }
//}
