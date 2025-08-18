using Common.Application.Contracts.interfaces;
using Common.Infrastructure.options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Common.infrastructure.Services.Translation
{
    public class JsonTranslationService : ISharedMessageLocalizer
    {
        private static readonly ConcurrentDictionary<string, Dictionary<string, string>> _translationsCache = new();
        private readonly string _resourcesPath;
        private readonly string _baseName;
        private readonly ILogger<JsonTranslationService> _logger;
        private readonly string _defaultCulture = "en-US";

        public JsonTranslationService(
            IHostEnvironment env,
            IOptions<CustomLocalizationOptions> options,
            ILogger<JsonTranslationService> logger)
        {
            // استخدم المسار المطلق مع تعديل ليتوافق مع هيكل مشروعك
            _resourcesPath = Path.GetFullPath(Path.Combine(
                env.ContentRootPath,
                "..", // للخروج من مجلد Identit APi
                "Common",
                "Application",
                "Resources"
            ));

            _baseName = options.Value.ResourcesBaseName ?? "messages";
            _logger = logger;

            // تسجيل المسار لأغراض التصحيح
            _logger.LogInformation($"Final resources path: {_resourcesPath}");
            _logger.LogInformation($"Directory exists: {Directory.Exists(_resourcesPath)}");

            if (!Directory.Exists(_resourcesPath))
            {
                throw new DirectoryNotFoundException($"Resources directory not found at: {_resourcesPath}");
            }
        }

        // تنفيذ واجهة ISharedMessageLocalizer
        public void ReloadTranslations()
        {
            _translationsCache.Clear();
            _logger.LogInformation("Translations cache has been cleared");
        }

        public bool CultureExists(string cultureCode)
        {
            var filePath = Path.Combine(_resourcesPath, $"{_baseName}.{cultureCode}.json");
            return File.Exists(filePath);
        }

        public IEnumerable<string> GetAvailableCultures()
        {
            var files = Directory.GetFiles(_resourcesPath, $"{_baseName}.*.json");
            foreach (var file in files)
            {
                yield return Path.GetFileNameWithoutExtension(file).Split('.').Last();
            }
        }

        public string GetTranslation(string key, string? defaultValue = null)
        {
            var value = GetString(key);
            return value ?? defaultValue ?? key;
        }

        public string GetTranslation(string key, string defaultValue, params object[] args)
        {
            var format = GetString(key);
            return string.Format(format ?? defaultValue ?? key, args);
        }

        // تنفيذ واجهة IStringLocalizer
        public LocalizedString this[string name] => GetLocalizedString(name);

        public LocalizedString this[string name, params object[] arguments] => GetLocalizedString(name, arguments);

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
        {
            var culture = CultureInfo.CurrentUICulture.Name;
            var translations = LoadTranslations(culture);

            return translations.Select(t => new LocalizedString(t.Key, t.Value, false));
        }

        private LocalizedString GetLocalizedString(string name, params object[] arguments)
        {
            var value = GetString(name);
            var formattedValue = arguments.Length > 0 ?
                string.Format(value ?? name, arguments) :
                value ?? name;

            return new LocalizedString(name, formattedValue, resourceNotFound: value == null);
        }

        private string GetString(string key)
        {
            var culture = CultureInfo.CurrentUICulture.Name;
            var translations = LoadTranslations(culture);

            if (!translations.TryGetValue(key, out var value) && culture != _defaultCulture)
            {
                translations = LoadTranslations(_defaultCulture);
                translations.TryGetValue(key, out value);
            }

            return value;
        }

        private Dictionary<string, string> LoadTranslations(string culture)
        {
            return _translationsCache.GetOrAdd(culture, c =>
            {
                var filePath = Path.Combine(_resourcesPath, $"{_baseName}.{c}.json");

                try
                {
                    _logger.LogInformation($"Trying to load translations from: {filePath}");

                    if (!File.Exists(filePath))
                    {
                        _logger.LogWarning($"Translation file not found: {filePath}");
                        return new Dictionary<string, string>();
                    }

                    // قراءة الملف بطريقة أكثر أماناً
                    using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    using var reader = new StreamReader(stream);
                    var json = reader.ReadToEnd();

                    // تحقق من أن JSON غير فارغ
                    if (string.IsNullOrWhiteSpace(json))
                    {
                        _logger.LogError($"Empty translation file: {filePath}");
                        return new Dictionary<string, string>();
                    }

                    var resources = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                    return FlattenDictionary(resources);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Critical error loading translations for culture {c}");
                    return new Dictionary<string, string>();
                }
            });
        }

        private Dictionary<string, string> FlattenDictionary(Dictionary<string, object> dictionary, string prefix = "")
        {
            var result = new Dictionary<string, string>();

            if (dictionary == null)
            {
                _logger.LogWarning("Attempted to flatten a null dictionary");
                return result;
            }

            foreach (var item in dictionary)
            {
                var fullKey = string.IsNullOrEmpty(prefix) ? item.Key : $"{prefix}.{item.Key}";

                try
                {
                    switch (item.Value)
                    {
                        case JsonElement element when element.ValueKind == JsonValueKind.Object:
                            var nested = JsonSerializer.Deserialize<Dictionary<string, object>>(element.GetRawText());
                            var nestedFlattened = FlattenDictionary(nested, fullKey);
                            foreach (var nestedItem in nestedFlattened)
                            {
                                result[nestedItem.Key] = nestedItem.Value;
                            }
                            break;

                        case JsonElement element:
                            result[fullKey] = element.ToString();
                            break;

                        case Dictionary<string, object> nestedDict:
                            var dictFlattened = FlattenDictionary(nestedDict, fullKey);
                            foreach (var dictItem in dictFlattened)
                            {
                                result[dictItem.Key] = dictItem.Value;
                            }
                            break;

                        case null:
                            result[fullKey] = string.Empty;
                            break;

                        default:
                            result[fullKey] = item.Value.ToString();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error flattening dictionary item with key '{Key}'", fullKey);
                    result[fullKey] = string.Empty;
                }
            }

            return result;
        }
    }
}
