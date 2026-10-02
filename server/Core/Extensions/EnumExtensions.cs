using System.Collections.Concurrent;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Core.Extensions
{
    /// <summary>
    /// 枚举扩展类
    /// </summary>
    public static class EnumExtensions
    {
        // 缓存枚举显示名称，避免重复反射
        private static readonly ConcurrentDictionary<Enum, string> _displayNameCache = new();

        /// <summary>
        /// 获取枚举的显示名称（优先 Description，其次 Display，最后 ToString）
        /// </summary>
        public static string DisplayName(this Enum value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            return _displayNameCache.GetOrAdd(value, static e =>
            {
                var type = e.GetType();
                var name = e.ToString();
                var field = type.GetField(name);

                if (field == null)
                {
                    return name;
                }

                // 1. Check [Description] (System.ComponentModel)
                var descAttr = field.GetCustomAttribute<DescriptionAttribute>();
                if (descAttr != null && !string.IsNullOrEmpty(descAttr.Description))
                {
                    return descAttr.Description;
                }

                // 2. Check [Display(Name="...")] (System.ComponentModel.DataAnnotations)
                var displayAttr = field.GetCustomAttribute<DisplayAttribute>();
                if (displayAttr != null && !string.IsNullOrEmpty(displayAttr.Name))
                {
                    return displayAttr.Name;
                }

                return name;
            });
        }
    }
}
