namespace Core.Constants
{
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
