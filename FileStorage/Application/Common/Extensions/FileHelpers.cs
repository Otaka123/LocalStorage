using FileStorage.Application.Contracts.Enum;
using Polly.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Common.Class
{
    public static class FileHelpers
    {
        public static bool TryDelete(string filePath, int maxRetries = 3, int delayMs = 100)
        {
            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                        return true;
                    }
                    return false;
                }
                catch (IOException) when (i < maxRetries - 1)
                {
                    Thread.Sleep(delayMs);
                }
                catch (UnauthorizedAccessException) when (i < maxRetries - 1)
                {
                    Thread.Sleep(delayMs);
                }
            }
            return false;
        }

        public static async Task<bool> TryDeleteAsync(string filePath, int maxRetries = 3, int delayMs = 100)
        {
            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    if (File.Exists(filePath))
                    {
                        await Task.Run(() => File.Delete(filePath));
                        return true;
                    }
                    return false;
                }
                catch (IOException) when (i < maxRetries - 1)
                {
                    await Task.Delay(delayMs);
                }
                catch (UnauthorizedAccessException) when (i < maxRetries - 1)
                {
                    await Task.Delay(delayMs);
                }
            }
            return false;
        }
        public static async Task<string> ComputeFileHashAsync(string filePath)
        {
            const int bufferSize = 81920; // 80KB buffer for optimal performance

            await using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize,
                FileOptions.SequentialScan | FileOptions.Asynchronous);

            using var sha256 = SHA256.Create();

            var hashBytes = await sha256.ComputeHashAsync(stream);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
        }
        public static string GenerateSafeFileName(string originalFileName)
        {
            var extension = Path.GetExtension(originalFileName);
            return $"{Guid.NewGuid()}{extension}";
        }

        public static string ComputeSha256Hash(Stream stream)
        {
            using (var sha256 = SHA256.Create())
            {
                stream.Position = 0;
                var hashBytes = sha256.ComputeHash(stream);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
        public static string GenerateSessionSafeFileName(string originalFileName)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            var nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            var extension = Path.GetExtension(originalFileName);
            var safeName = string.Concat(nameWithoutExt.Where(c => !invalidChars.Contains(c)));
            return $"{safeName}{extension}";
        }
        //public static string GenerateSessionSafeFileName(string originalFileName,Guid SessionId)
        //{
        //    var invalidChars = Path.GetInvalidFileNameChars();
        //    var nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
        //    var extension = Path.GetExtension(originalFileName);

        //    var safeName = string.Concat(nameWithoutExt.Where(c => !invalidChars.Contains(c)));

        //    return $"{safeName}{extension}";
        //}
        public static string GenerateSafeFileName(string originalFileName, string fileId)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            var nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            var extension = Path.GetExtension(originalFileName);

            var safeName = string.Concat(nameWithoutExt.Where(c => !invalidChars.Contains(c)));
            var hash = ComputeSha256Hash(fileId).Substring(0, 8);

            return $"{safeName}_{hash}{extension}";
        }
        public static string GetTempFolderPath(Guid courseId, FileCategory category, Guid Sessionid)
        {
            var hashedCourse = ComputeSha256Hash(courseId.ToString()).Substring(0, 8);
            var hashedFile = ComputeSha256Hash(Sessionid.ToString()).Substring(0, 8);

            return Path.Combine("Temp", hashedCourse, category.ToString(), hashedFile);
        }
      

        //public static string BuildTempPath(string root, Guid courseId, string fileId, string safeFileName)
        //{
        //    var courseHash = ComputeSha256Hash(courseId.ToString()).Substring(0, 8);
        //    var fileHash = ComputeSha256Hash(fileId).Substring(0, 8);

        //    return Path.Combine(root, "temp", courseHash, fileHash, safeFileName);
        //}

        public static string BuildFinalPath(string root, Guid courseId, FileCategory category, string fileId, string safeFileName)
        {
            var courseHash = ComputeSha256Hash(courseId.ToString()).Substring(0, 8);
            var fileHash = ComputeSha256Hash(fileId).Substring(0, 8);

            return Path.Combine(root, courseHash, category.ToString().ToLowerInvariant(), fileHash, safeFileName);
        }
        public static string BuildRelativePath( Guid courseId, FileCategory category, string fileId, string safeFileName)
        {
            var courseHash = ComputeSha256Hash(courseId.ToString()).Substring(0, 8);
            var fileHash = ComputeSha256Hash(fileId).Substring(0, 8);

            return Path.Combine(courseHash, category.ToString().ToLowerInvariant(), fileHash, safeFileName);
        }
        //public static string BuildFinalPath(string root, string fileId, string safeFileName)
        //{
        //    var fileHash = ComputeSha256Hash(fileId).Substring(0, 8);

        //    return Path.Combine(root, fileHash, safeFileName);
        //}

        private static string ComputeSha256Hash(string rawData)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        }
    }
}
