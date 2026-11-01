using Contracts.Modules.OAuth;
using Core.Exceptions;
using Core.Infrastructure.Externals.QQ;
using Domain.Entities.OAuth;

namespace Services.Modules.OAuth.Handlers
{
    /// <summary>
    /// QQ 登录处理器（薄适配层：复用既有 <see cref="IQQAuthService"/>，对外行为不变）
    /// </summary>
    public class QQAuthHandler(IQQAuthService qqAuthService) : IOAuthLoginHandler
    {
        private readonly IQQAuthService _qqAuthService = qqAuthService;

        /// <inheritdoc />
        public string Provider => QQConfig.Provider;

        /// <inheritdoc />
        public bool SupportsPkce => false;

        /// <inheritdoc />
        public Task<string> BuildAuthorizeUrlAsync(OAuthProviders entity, string redirectUri, string state, string? codeChallenge = null)
        {
            var url = $"{QQConfig.OAuthEndpoint}?response_type=code" +
                      $"&client_id={entity.ClientId}" +
                      $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                      $"&state={state}";
            return Task.FromResult(url);
        }

        /// <inheritdoc />
        public Task<int> LoginAsync(OAuthProviders entity, string code, string redirectUri, string? codeVerifier = null)
            => _qqAuthService.OAuth2SignInAsync(entity.Type, code, redirectUri);

        /// <inheritdoc />
        /// <remarks>QQ 现有服务将“换 token / 取身份 / 开户”耦合在同一次调用中，暂不支持单独的账号绑定</remarks>
        public Task<OAuthIdentity> FetchIdentityAsync(OAuthProviders entity, string code, string redirectUri, string? codeVerifier = null)
            => throw new ResponseException("QQ 登录暂不支持账号绑定");
    }
}
