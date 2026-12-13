namespace Domain.Enums.System
{
    /// <summary>
    /// 系统配置类型枚举
    /// </summary>
    public enum ConfigType
    {
        /// <summary>
        /// 系统设置
        /// </summary>
        Config,
        /// <summary>
        /// 账户注册设置
        /// </summary>
        AccountRegister,
        /// <summary>
        /// 上传配置
        /// </summary>
        UploadConfig,
        /// <summary>
        /// 第三方登录设置（登录页开关）
        /// </summary>
        OAuthLogin,
        /// <summary>
        /// 登录页配置（背景图 / 标语 / 登录方式开关 / 验证码开关）
        /// </summary>
        LoginPage,
    }
}
