using Contracts.Modules.OAuth;
using Core.Exceptions;
using Core.Infrastructure.Externals.WeChat;
using Domain.Entities.OAuth;

namespace Services.Modules.OAuth.Handlers
{
    /// <summary>
    /// 微信登录处理器（薄适配层：复用既有 <see cref="IWeChatAuthService"/>，对外行为不变）
    /// </summary>
    public class WeChatAuthHandler(IWeChatAuthService weChatAuthService) : IOAuthLoginHandler
    {
        private readonly IWeChatAuthService _weChatAuthService = weChatAuthService;

        /// <inheritdoc />
        public string Provider => WeChatConfig.Provider;

        /// <inheritdoc />
        public bool SupportsPkce => false;

        /// <inheritdoc />
        public Task<string> BuildAuthorizeUrlAsync(OAuthProviders entity, string redirectUri, string state, string? codeChallenge = null)
        {
            var encodedUri = Uri.EscapeDataString(redirectUri);
            var url = entity.Type == "h5"
                ? $"{WeChatConfig.OAuthH5Endpoint}?appid={entity.ClientId}&redirect_uri={encodedUri}&response_type=code&scope=snsapi_userinfo&state={state}#wechat_redirect"
                : $"{WeChatConfig.OAuthEndpoint}?appid={entity.ClientId}&redirect_uri={encodedUri}&response_type=code&scope=snsapi_login&state={state}#wechat_redirect";
            return Task.FromResult(url);
        }

        /// <inheritdoc />
        public Task<int> LoginAsync(OAuthProviders entity, string code, string redirectUri, string? codeVerifier = null)
            => _weChatAuthService.OAuth2SignInAsync(entity.Type, code);

        /// <inheritdoc />
        /// <remarks>微信现有服务将“换 token / 取身份 / 开户”耦合在同一次调用中，暂不支持单独的账号绑定</remarks>
        public Task<OAuthIdentity> FetchIdentityAsync(OAuthProviders entity, string code, string redirectUri, string? codeVerifier = null)
            => throw new ResponseException("微信登录暂不支持账号绑定");
    }
}
