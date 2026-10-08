using Core.Extensions;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;
using Core.Attributes;

namespace Core.Helpers
{
    public static class EnumHelper
    {
        private static readonly ConcurrentDictionary<(Type, string), object?> _enumCache = new();

        /// <summary>
        /// 根据描述或名称获取枚举值（模糊匹配，支持 "单选" 匹配 "单选题"）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="descriptionOrName"></param>
        /// <returns></returns>
        public static T? ParseEnum<T>(string? descriptionOrName) where T : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(descriptionOrName))
            {
                return null;
            }

            var key = (typeof(T), descriptionOrName.Trim());

            var result = _enumCache.GetOrAdd(key, static k =>
            {
                var type = k.Item1;
                var text = k.Item2;

                foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
                {
                    // 1. 匹配 Name
                    if (field.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
                    {
                        return Enum.Parse(type, field.Name);
                    }

                    // 2. 匹配 Description
                    var descAttr = field.GetCustomAttribute<DescriptionAttribute>();
                    if (descAttr != null && descAttr.Description == text)
                    {
                        return Enum.Parse(type, field.Name);
                    }

                    // 3. 模糊匹配 (StartsWith) - 解决 "单选" vs "单选题"
                    if (descAttr != null && descAttr.Description.StartsWith(text))
                    {
                        return Enum.Parse(type, field.Name);
                    }
                }

                return null;
            });

            return result as T?;
        }

        /// <summary>
        /// 获取枚举列表（用于API输出，按运行时 Enum 类型）。非泛型，避免 CommonController 用反射调用泛型方法。
        /// </summary>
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
