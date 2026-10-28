using Contracts.Modules.OAuth;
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
    }
}
