using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Features.Commands.FileManagement.Command.Update.File.Command;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Update.File.Handler
{
    public class UpdateFileCommandHandler : IRequestHandler<UpdateFileCommand, RequestResponse<FileUpdateResult>>
    {
        private readonly IFileStorageService _storageService;
        private readonly IValidator<UpdateFileCommand> _validator;

        public UpdateFileCommandHandler(
            IFileStorageService storageService,
            IValidator<UpdateFileCommand> validator)
        {
            _storageService = storageService;
            _validator = validator;
        }

        public async Task<RequestResponse<FileUpdateResult>> Handle(
            UpdateFileCommand request,
            CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                return RequestResponse<FileUpdateResult>.Unprocessable(
                    string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            try
            {
                var result = await _storageService.UpdateFileAsync(
                    request.FileId,
                    request.NewFileStream,
                    request.NewFileName
                    );

                return result;
            }
            catch (FileNotFoundException ex)
            {
                return RequestResponse<FileUpdateResult>.NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return RequestResponse<FileUpdateResult>.InternalServerError(
                    $"Failed to update file: {ex.Message}");
            }
        }
    }
}
