namespace Contracts.Modules.OAuth
{
    /// <summary>
    /// 授权 state 会话（发起时写入、回调时一次性消费）
    /// </summary>
    /// <param name="Provider">平台标识</param>
    /// <param name="RedirectUri">发起时的回调地址，回调时必须一致</param>
    /// <param name="CodeVerifier">PKCE verifier（不支持 PKCE 的平台为 null）</param>
    public sealed record OAuthStateSession(string Provider, string RedirectUri, string? CodeVerifier);

    /// <summary>
    /// 授权 state 存取 - 防 CSRF 与授权码重放
    /// </summary>
    public interface IOAuthStateService
    {
        /// <summary>
        /// 创建 state 并缓存会话（默认 10 分钟有效）
        /// </summary>
        Task<string> CreateAsync(string provider, string redirectUri, string? codeVerifier = null);

        /// <summary>
        /// 一次性消费 state：命中即删除，重复使用/过期返回 null
        /// </summary>
        Task<OAuthStateSession?> ConsumeAsync(string? state);
    }
}
