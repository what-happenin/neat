using System;

namespace Common.Attributes
{
    /// <summary>
    /// 枚举元数据特性，用于扩展枚举信息（如颜色、标签等）
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class EnumMetaAttribute : Attribute
    {
        /// <summary>
        /// 标签类型 (对应前端组件的 type 属性，如 success, warning, danger, info, “”) 前端版本没有 primary 注意
        /// </summary>
        public string? TagType { get; set; }

        /// <summary>
        /// 图标 (可选，对应前端图标名称)
        /// </summary>
        public string? Icon { get; set; }

        /// <summary>
        /// 排序权重 (可选)
        /// </summary>
        public int Order { get; set; }

        public EnumMetaAttribute() { }
    }
}
