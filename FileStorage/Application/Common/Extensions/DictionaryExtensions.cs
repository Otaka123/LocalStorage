using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Common.Extenions

{
    public static class DictionaryExtensions
    {
        public static bool GetBool(this Dictionary<string, object> dict, string key, bool defaultValue = false)
        {
            if (dict == null || !dict.ContainsKey(key))
                return defaultValue;

            try
            {
                return Convert.ToBoolean(dict[key]);
            }
            catch
            {
                return defaultValue;
            }
        }

        public static string GetString(this Dictionary<string, object> dict, string key, string? defaultValue = null)
        {
            if (dict == null || !dict.ContainsKey(key))
                return defaultValue;

            return dict[key]?.ToString() ?? defaultValue;
        }

        public static TimeSpan GetTimeSpan(this Dictionary<string, object> dict, string key)
        {
            if (dict == null || !dict.ContainsKey(key))
                return TimeSpan.Zero;

            try
            {
                if (dict[key] is TimeSpan timeSpan)
                    return timeSpan;

                if (dict[key] is string str && TimeSpan.TryParse(str, out var parsed))
                    return parsed;

                return TimeSpan.Zero;
            }
            catch
            {
                return TimeSpan.Zero;
            }
        }
    }
}
