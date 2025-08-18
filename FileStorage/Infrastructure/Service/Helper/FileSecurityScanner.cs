using FileStorage.Application.Contracts.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Service.Helper
{
    public class FileSecurityScanner : IFileSecurityScanner
    {
        private readonly string[] _dangerousExtensions = new[]
        {
            ".exe", ".dll", ".bat", ".cmd", ".js", ".vbs", ".ps1", ".sh"
        };

        public async Task ScanAsync(Stream fileStream)
        {
            if (fileStream == null)
                throw new ArgumentNullException(nameof(fileStream));

            // Check for dangerous file signatures
            await CheckForMaliciousContent(fileStream);

            // Reset position after scanning
            fileStream.Position = 0;
        }

        private async Task CheckForMaliciousContent(Stream fileStream)
        {
            // Read first 1MB for scanning (or entire file if smaller)
            var bufferSize = (int)Math.Min(fileStream.Length, 1024 * 1024);
            var buffer = new byte[bufferSize];

            await fileStream.ReadAsync(buffer, 0, bufferSize);

            // Check for executable signatures
            if (IsExecutableFile(buffer))
            {
                throw new SecurityException("Executable files are not allowed.");
            }

            // Check for script signatures
            if (IsScriptFile(buffer))
            {
                throw new SecurityException("Script files are not allowed.");
            }

            // Here you would typically integrate with a virus scanning API
            // For example: await _virusScannerApi.ScanAsync(buffer);
        }

        private bool IsExecutableFile(byte[] buffer)
        {
            // Check for MZ header (Windows executables)
            if (buffer.Length > 1 && buffer[0] == 0x4D && buffer[1] == 0x5A)
            {
                return true;
            }

            // Add more checks for other executable formats as needed
            return false;
        }

        private bool IsScriptFile(byte[] buffer)
        {
            // Check for script signatures
            var start = Encoding.UTF8.GetString(buffer, 0, Math.Min(buffer.Length, 100));

            return start.Contains("<script>") ||
                   start.StartsWith("#!") || // Shell scripts
                   start.StartsWith("<?php") ||
                   start.StartsWith("@echo");
        }
    }
}
