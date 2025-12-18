using System.ComponentModel;

namespace Model.Models.System.Enums
{
    /// <summary>
    /// 实训跳转地址类型枚举
    /// </summary>
    public enum UrlEnums
    {
        /// <summary>
        /// 完全自定义
        /// </summary>
        [Description("完全自定义")]
        Custom = 0,

        /// <summary>
        /// 预置的Address表中的根域名地址
        /// </summary>
        [Description("预置根域名地址")]
        PresetRootDomain = 1
    }
}
