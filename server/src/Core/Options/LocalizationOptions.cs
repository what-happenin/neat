namespace Core.Options
{
    /// <summary>
    /// 多语言开关选项（全局唯一开关，控制全站是否启用多语言）
    /// </summary>
    /// <remarks>
    /// - <c>Enabled = true</c>（默认）：前端可切换语言，后端按 Accept-Language 返回对应语言资源。
    /// - <c>Enabled = false</c>：锁定默认语言（<see cref="DefaultLanguage"/>），前端隐藏语言切换、后端忽略 Accept-Language。
    ///   关闭态下系统等价于"单语中文"，业务代码可直接写中文，无需强制 i18n。
    /// </remarks>
    public class LocalizationOptions
    {
        public const string SectionName = "Localization";

        /// <summary>
        /// 是否启用多语言（关闭时锁定默认语言并忽略客户端语言偏好）
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// 默认语言（关闭多语言或未指定偏好时使用）
        /// </summary>
        public string DefaultLanguage { get; set; } = "zh-CN";
    }
}
