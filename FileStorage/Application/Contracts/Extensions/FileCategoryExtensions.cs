// FileCategoryExtensions.cs
using FileStorage.Application.Contracts.Enum;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace FileStorage.Application.Contracts.Extensions
{
    public static class FileCategoryExtensions
    {
        //public static string GetStorageFolder(this FileCategory category)
        //{
        //    return category switch
        //    {
        //        FileCategory.Attachment => "lectures",
        //        FileCategory.Image => "profiles",
        //        FileCategory.Material => "courses",
        //        FileCategory.Video => "videos",
        //        FileCategory.SystemDocument => "system",
        //        _ => "others"
        //    };
        //}

        public static string GetDescription(this FileCategory category)
        {
            var field = category.GetType().GetField(category.ToString());
            return field?.GetCustomAttribute<DescriptionAttribute>()?.Description ?? category.ToString();
        }

        public static bool IsPreviewable(this FileCategory category)
        {
            return category switch
            {
                FileCategory.Image => true,
                FileCategory.Video => true,
                FileCategory.Audio => true, // مثل ملفات MP3 أو WAV يمكن تشغيلها
                FileCategory.Material => true, // Word / PDF / Excel
                FileCategory.Text => true, // ملفات TXT و JSON إلخ
                FileCategory.Attachment => true,
                FileCategory.Thumbnail => true, // عرض صورة مصغرة
                _ => false
            };
        }

        //public static bool IsPreviewable(this FileCategory category)
        //{
        //    return category switch
        //    {
        //        FileCategory.Image => true,
        //        FileCategory.Video => true,
        //        _ => false
        //    };
        //}

        //public static long GetMaxFileSize(this FileCategory category)
        //{
        //    return category switch
        //    {
        //        FileCategory.Image => 5 * 1024 * 1024, // 5MB
        //        FileCategory.Video => 500 * 1024 * 1024, // 500MB
        //        FileCategory.Material => 100 * 1024 * 1024, // 100MB
        //        FileCategory.SystemDocument => 10 * 1024 * 1024,      // 10MB
        //        FileCategory.Attachment => 20 * 1024 * 1024,  // 20MB
        //        _ => 20 * 1024 * 1024 // 20MB default
        //    };
        //}
        public static long GetMaxFileSize(this FileCategory category)
        {
            return category switch
            {
                FileCategory.Image => 5 * 1024 * 1024,            // 5MB
                FileCategory.Video => 500 * 1024 * 1024,          // 500MB
                FileCategory.Audio => 100 * 1024 * 1024,          // 100MB
                FileCategory.Material => 100 * 1024 * 1024,       // 100MB
                FileCategory.Text => 10 * 1024 * 1024,            // 10MB
                FileCategory.Archive => 200 * 1024 * 1024,        // 200MB
                FileCategory.Thumbnail => 2 * 1024 * 1024,        // 2MB
                FileCategory.Attachment => 20 * 1024 * 1024,      // 20MB
                FileCategory.Data => 50 * 1024 * 1024,            // 50MB
                _ => 20 * 1024 * 1024                              // Default: 20MB
            };
        }

    }
}