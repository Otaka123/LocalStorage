using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;

namespace FileStorage.Application.Common
{
    public static class MetadataExtensions
    {
        public static string GetString(this IReadOnlyDictionary<string, object> metadata, string key, string defaultValue = "")
        {
            if (metadata == null || !metadata.TryGetValue(key, out var value))
                return defaultValue;

            return value switch
            {
                null => defaultValue,
                string str => str,
                _ => value.ToString() ?? defaultValue
            };
        }
        ///// <summary>
        ///// يتحقق مما إذا كان نوع الملف قابلاً للمعاينة المباشرة
        ///// </summary>
        //public static bool IsPreviewable(this FileCategory category)
        //{
        //    return category switch
        //    {
        //        FileCategory.Image => true,
        //        FileCategory.Video => true,
        //        FileCategory.Material => true,
        //        FileCategory.Attachment => true,
        //        FileCategory.SystemDocument => true,
        //                 _ => false
        //    };
        //}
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

        public static TimeSpan GetTimeSpan(this IReadOnlyDictionary<string, object> metadata, string key, TimeSpan? defaultValue = null)
        {
            var defaultVal = defaultValue ?? TimeSpan.Zero;
            if (metadata == null || !metadata.TryGetValue(key, out var value))
                return defaultVal;

            return value switch
            {
                TimeSpan ts => ts,
                string str when TimeSpan.TryParse(str, out var ts) => ts,
                _ => defaultVal
            };
        }

        public static T GetValue<T>(this IReadOnlyDictionary<string, object> metadata, string key, T defaultValue = default)
        {
            try
            {
                if (metadata == null || !metadata.TryGetValue(key, out var value))
                    return defaultValue;

                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch
            {
                return defaultValue;
            }
        }
    }
}