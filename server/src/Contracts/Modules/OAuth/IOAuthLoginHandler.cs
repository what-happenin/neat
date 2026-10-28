using Domain.Entities.OAuth;

namespace Contracts.Modules.OAuth
{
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
    }
}
