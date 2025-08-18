//using FileStorage.Application.Features.Commands.ChunkedUpload.Queries.Queries;
//using FluentValidation;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace FileStorage.Application.Features.Commands.ChunkedUpload.Queries.QueriesValidator
//{
//    public class GetUploadProgressQueryValidator : AbstractValidator<GetUploadProgressQuery>
//    {
//        public GetUploadProgressQueryValidator()
//        {
//            RuleFor(x => x.SessionId)
//                .NotEmpty().WithMessage("Session ID is required")
//                .Length(32).WithMessage("Session ID must be 32 characters");
//        }
//    }
//}
