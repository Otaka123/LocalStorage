using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Contracts.Interfaces.Services.File;
using FileStorage.Application.Features.Commands.FileManagement.Command.Update.permission.Command;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.FileManagement.Command.Update.permission.Handler
{
    public class ChangeFilePermissionsCommandHandler : IRequestHandler<ChangeFilePermissionsCommand, RequestResponse<bool>>
    {
        private readonly ISecureFileAccessService _storageService;
        private readonly IValidator<ChangeFilePermissionsCommand> _validator;

        public ChangeFilePermissionsCommandHandler(
            ISecureFileAccessService storageService,
            IValidator<ChangeFilePermissionsCommand> validator)
        {
            _storageService = storageService;
            _validator = validator;
        }

        public async Task<RequestResponse<bool>> Handle(
            ChangeFilePermissionsCommand request,
            CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                return RequestResponse<bool>.Unprocessable(
                    string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            try
            {
                await _storageService.ChangeFilePermissionsAsync(
                    request.FileId,
                    request.PermissionsRequest,
                    request.ModuifiBy,
                    cancellationToken);

                return RequestResponse<bool>.Success(true);
            }
            catch (FileNotFoundException ex)
            {
                return RequestResponse<bool>.NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError(
                    $"Failed to change permissions: {ex.Message}");
            }
        }
    }
}
