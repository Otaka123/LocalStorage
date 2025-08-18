using FileStorage.Infrastructure.Settings.Storage;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Settings.SettingsValidation
{
    public class FileStorageSettingsValidation : IValidateOptions<FileStorageSettings>
    {
        public ValidateOptionsResult Validate(string? name, FileStorageSettings options)
        {
            var errors = new List<string>();

            if (string.IsNullOrEmpty(options.RootPath))
                errors.Add($"{nameof(options.RootPath)} is required");

            if (string.IsNullOrEmpty(options.BaseUrl))
                errors.Add($"{nameof(options.BaseUrl)} is required");

            if (string.IsNullOrEmpty(options.SecretKey) || options.SecretKey.Length < 32)
                errors.Add($"{nameof(options.SecretKey)} must be at least 32 characters");

            return errors.Any()
                ? ValidateOptionsResult.Fail(errors)
                : ValidateOptionsResult.Success;
        }
    }
}
