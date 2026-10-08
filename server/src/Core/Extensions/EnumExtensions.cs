using System.Collections.Concurrent;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Core.Attributes;

namespace Core.Extensions
{
    /// <summary>
    /// 枚举扩展类（并入原 EnumHelper 的 ToList，作为枚举能力的唯一入口；已删除的 Helpers/EnumHelper 曾与之并存重复）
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

        /// <summary>
        /// 获取枚举列表（用于API输出，按运行时 Enum 类型）。由原 EnumHelper.ToList 并入，成为枚举能力唯一入口。
        /// </summary>
        /// <param name="type">枚举类型</param>
        public static List<object> ToList(Type type)
        {
            if (!type.IsEnum)
            {
                throw new ArgumentException($"{type.Name} 不是枚举类型", nameof(type));
            }

            var result = new List<object>();
            foreach (object e in Enum.GetValues(type))
            {
                var field = type.GetField(e.ToString());
                var metaAttr = field?.GetCustomAttribute<EnumMetaAttribute>();

                result.Add(new
                {
                    value = Convert.ToInt32(e),
                    label = ((Enum)e).DisplayName(),
                    name = e.ToString(),
                    tag = metaAttr?.TagType, // 兼容前端常用 tag 属性
                    tagType = metaAttr?.TagType,
                    icon = metaAttr?.Icon
                });
            }
            return result;
        }
    }
}
