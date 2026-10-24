namespace Web.Hosting.OpenApi
{
    /// <summary>
    /// 开放平台 V3 签名认证常量
    /// </summary>
    public static class OpenApiSignatureDefaults
    {
        /// <summary>
        /// AuthenticationScheme 名称（开放域接口通过 [Authorize(AuthenticationSchemes = ...)] 显式启用）
        /// </summary>
        public const string AuthenticationScheme = "OpenApiSignature";

        /// <summary>
        /// 签名算法标识（阿里云 ACS3-HMAC-SHA256）
        /// </summary>
        public const string Algorithm = "ACS3-HMAC-SHA256";
    }
}