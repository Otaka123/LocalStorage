using FileStorage.Infrastructure.Settings.Storage;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Settings.SettingsValidation
{
    public class FileValidationSettingsValidation : IValidateOptions<FileValidationSettings>
    {
        public ValidateOptionsResult Validate(string name, FileValidationSettings options)
        {
            var errors = new List<string>();

            if (!options.MaxFileSizes.Any())
                errors.Add("At least one file size limit must be configured");

            if (options.ScanTimeoutInSeconds <= 0)
                errors.Add("Scan timeout must be greater than 0");

            return errors.Any()
                ? ValidateOptionsResult.Fail(errors)
                : ValidateOptionsResult.Success;
        }
    }
}
