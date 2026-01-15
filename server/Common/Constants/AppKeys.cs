using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Constants
{
    public class AppKeys
    {
        //系统版本===================================================
        /// <summary>
        /// 产品名称
        /// </summary>
        public const string ASSEMBLY_NAME = "Neat";
        /// <summary>
        /// 版本号全称
        /// </summary>
        public const string ASSEMBLY_VERSION = "0.0.1";
        /// <summary>
        /// 版本年号
        /// </summary>
        public const string ASSEMBLY_YEAR = "2025";

        //Directory==================================================
        /// <summary>
        /// 静态文件目录名
        /// </summary>
        public const string DIRECTORY_WEB_PATH = "wwwroot";
    }

    /// <summary>
    /// 身份认证配置键常量
    /// </summary>
    public static class AuthKeys
    {
        public const string AuthenticationIssuerKey = "IdentitySettings:Jwt:Issuer";
        public const string AuthenticationAudienceKey = "IdentitySettings:Jwt:Audience";
        public const string AuthenticationSecretKey = "IdentitySettings:Jwt:SecretKey";
        public const string AuthenticationExpiredKey = "IdentitySettings:Jwt:AccessTokenExpiresMinutes";
        public const string RefreshTokenExpiredKey = "IdentitySettings:Jwt:RefreshTokenExpiresDays";
    }
}
