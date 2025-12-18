using System.ComponentModel;

namespace Model.Models.System.Enums
{
    /// <summary>
    /// Cookie Token传值方式枚举
    /// </summary>
    public enum CookieTokenEnums
    {
        /// <summary>
        /// 使用旧版Cookie
        /// </summary>
        [Description("使用旧版Cookie")]
        LegacyCookie = 0,

        /// <summary>
        /// 使用旧版Url Token
        /// </summary>
        [Description("使用旧版Url Token")]
        LegacyUrlToken = 1,

        /// <summary>
        /// 使用新版Url Token
        /// </summary>
        [Description("使用新版Url Token")]
        NewUrlToken = 2
    }
}
