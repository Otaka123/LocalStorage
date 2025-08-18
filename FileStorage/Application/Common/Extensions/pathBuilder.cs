using FileStorage.Application.Common.Class;
using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Common.Extensions
{
    public class pathBuilder
    {
        public string Root { get; set; } 
        public Guid FolderId { get; set; }
        public FileCategory Category { get; set; }
        public string FileId { get; set; }
        public string SafeFileName { get; set; }
        //public pathBuilder(string root,Guid folderId, FileCategory category,Guid fileId,string origanlFileName)
        //{
        //    Root = root;
        //    FolderId = folderId;
        //    Category = category;
        //    FileId = fileId.ToString();
        //    SafeFileName = GenerateSafeFileName(origanlFileName);

        //}
        public pathBuilder()
        {
            
        }
        //public string BuildFinalPath()
        //{
        //    return BuildFinalPath(Root, CourseId, Category, FileId, SafeFileName);
        //}
        public static string BuildFinalPath(string root, Guid courseId, FileCategory category, string fileId, string safeFileName)
        {
            var courseHash = ComputeSha256Hash(courseId.ToString()).Substring(0, 8);
            var fileHash = ComputeSha256Hash(fileId).Substring(0, 8);

            return Path.Combine(root, courseHash, category.ToString().ToLowerInvariant(), fileHash, safeFileName);
        }
        private static string ComputeSha256Hash(string rawData)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        }
        public static string GenerateSafeFileName(string originalFileName)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            var nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            var extension = Path.GetExtension(originalFileName);
            var safeName = string.Concat(nameWithoutExt.Where(c => !invalidChars.Contains(c)));
            return $"{safeName}{extension}";
        }
    }
}
