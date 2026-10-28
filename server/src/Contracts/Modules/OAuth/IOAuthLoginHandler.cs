using Domain.Entities.OAuth;

namespace Contracts.Modules.OAuth
{
    /// <summary>
    /// 第三方账号身份（绑定场景使用）
    /// </summary>
    /// <param name="OpenId">平台唯一标识</param>
    /// <param name="NickName">昵称</param>
    /// <param name="Avatar">头像</param>
    /// <param name="Email">邮箱（可空）</param>
    /// <param name="EmailVerified">邮箱是否已验证</param>
    public sealed record OAuthIdentity(string OpenId, string? NickName, string? Avatar, string? Email, bool EmailVerified);

    /// <summary>
    /// 第三方登录处理器 - 把"平台差异"收敛到实现类，控制器只按 provider 分发
    /// </summary>
    public interface IOAuthLoginHandler
    {
        /// <summary>
        /// 平台标识（qq|wechat|github|google）
        /// </summary>
        string Provider { get; }

        /// <summary>
        /// 是否支持 PKCE（Google 支持，GitHub 不支持）
        /// </summary>
        bool SupportsPkce { get; }

        /// <summary>
        /// 生成授权跳转地址
        /// </summary>
        /// <param name="entity">当前启用的平台配置（ClientId/ClientSecret 已解密）</param>
        /// <param name="redirectUri">回调地址（必须与平台登记逐字节一致）</param>
        /// <param name="state">防 CSRF 的一次性 state</param>
        /// <param name="codeChallenge">PKCE challenge（不支持时忽略）</param>
        Task<string> BuildAuthorizeUrlAsync(OAuthProviders entity, string redirectUri, string state, string? codeChallenge = null);

        /// <summary>
        /// 用授权 code 完成"换 token → 取用户 → 绑定/开户 → 登记"，返回本系统用户 Id
        /// </summary>
        /// <param name="entity">当前启用的平台配置（ClientId/ClientSecret 已解密）</param>
        /// <param name="code">平台回调的授权码</param>
        /// <param name="redirectUri">与授权请求一致的 redirect_uri</param>
        /// <param name="codeVerifier">PKCE verifier（不支持时忽略）</param>
        Task<int> LoginAsync(OAuthProviders entity, string code, string redirectUri, string? codeVerifier = null);

        /// <summary>
        /// 仅换取第三方身份（不登录、不开户）——用于"已登录用户绑定第三方账号"场景
        /// </summary>
        /// <param name="entity">当前启用的平台配置（ClientId/ClientSecret 已解密）</param>
        /// <param name="code">平台回调的授权码</param>
        /// <param name="redirectUri">与授权请求一致的 redirect_uri</param>
        /// <param name="codeVerifier">PKCE verifier（不支持时忽略）</param>
        Task<OAuthIdentity> FetchIdentityAsync(OAuthProviders entity, string code, string redirectUri, string? codeVerifier = null);
    }
}
