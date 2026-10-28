using Newtonsoft.Json;
using System.Collections.Concurrent;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Server.Core.Infrastructure.Localization.Implementations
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
            _resourcePath = ResolveResourcePath(rootPath);
        }

        /// <summary>
        /// 定位语言资源目录。
        /// <para>
        /// 历史实现写死 <c>Common/Infrastructure/Localization/Resources</c>，但项目目录已重命名为 <c>Core</c>，
        /// 导致目录不存在 —— 所有 key 都回退为 key 本身（前端会直接显示 OAuth.State.Invalid 这类文案）。
        /// 这里按候选目录探测，兼容新旧结构。
        /// </para>
        /// </summary>
        private static string ResolveResourcePath(string rootPath)
        {
            var candidates = new[] { "Common", "Core" };
            foreach (var dir in candidates)
            {
                var path = Path.Combine(rootPath, dir, "Infrastructure", "Localization", "Resources");
                if (Directory.Exists(path))
                {
                    return path;
                }
            }

            // 都没找到时保留旧路径，便于日志/排查时看出期望位置
            return Path.Combine(rootPath, "Core", "Infrastructure", "Localization", "Resources");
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
