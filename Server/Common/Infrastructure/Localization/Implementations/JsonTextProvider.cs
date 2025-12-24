using Newtonsoft.Json;
using System.Collections.Concurrent;
using Server.Common.Infrastructure.Localization.Abstractions;
using System.IO;
using System.Collections.Generic;
using System;

namespace Server.Common.Infrastructure.Localization.Implementations
{
    public class JsonTextProvider : ITextProvider
    {
        private readonly ILanguageContext _languageContext;
        private readonly string _resourcePath;
        // 缓存: Language -> (Key -> Value)
        private static readonly ConcurrentDictionary<string, Dictionary<string, string>> _cache = new();

        public JsonTextProvider(ILanguageContext languageContext, string rootPath)
        {
            _languageContext = languageContext;
            _resourcePath = Path.Combine(rootPath, "Common", "Infrastructure", "Localization", "Resources");
        }

        public string Get(string key)
        {
            var lang = _languageContext.CurrentLanguage;
            var dict = GetLanguageDictionary(lang);
            
            if (dict != null && dict.TryGetValue(key, out var value))
            {
                return value;
            }
            
            // 如果找不到，尝试 fallback 到 zh-CN
            if (lang != "zh-CN")
            {
                var fallbackDict = GetLanguageDictionary("zh-CN");
                if (fallbackDict != null && fallbackDict.TryGetValue(key, out var fallbackValue))
                {
                    return fallbackValue;
                }
            }

            return key; // 找不到返回 key 本身
        }

        public string Get(string key, params object[] args)
        {
            var format = Get(key);
            try
            {
                return string.Format(format, args);
            }
            catch
            {
                return format;
            }
        }

        private Dictionary<string, string> GetLanguageDictionary(string lang)
        {
            return _cache.GetOrAdd(lang, l =>
            {
                var combinedDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                var langDir = Path.Combine(_resourcePath, l);
                
                if (Directory.Exists(langDir))
                {
                    var files = Directory.GetFiles(langDir, "*.json", SearchOption.TopDirectoryOnly);
                    foreach (var file in files)
                    {
                        try 
                        {
                            var json = File.ReadAllText(file);
                            var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
                            if (dict != null)
                            {
                                foreach (var kvp in dict)
                                {
                                    // 后面加载的覆盖前面的（如果文件名排序有先后，这里会按文件系统顺序）
                                    // 建议不同模块 key 不要重复，或者 explicit override
                                    combinedDict[kvp.Key] = kvp.Value;
                                }
                            }
                        }
                        catch 
                        { 
                            // 忽略格式错误的文件
                        }
                    }
                }
                return combinedDict;
            });
        }
    }
}
