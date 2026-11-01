using Core.Infrastructure.Serialization;
using Core.Exceptions;
using Contracts;
using Core.Infrastructure.Externals.QQ;
using Domain.Enums.System;
using Core.Infrastructure.Http;

namespace Services.Modules.OAuth
{
    /// <summary>
    /// QQ 互联授权服务
    /// </summary>
    public class QQAuthService(IOAuthProviderService oAuthService,
        IOAuthLoginRecordService oAuthLoginService, IEnumerable<IOAuthAccountProvisioner> accountProvisioners,
        HttpClientWrapper httpClient, ITextProvider textProvider) : IQQAuthService
    {
        private readonly IOAuthProviderService _oAuthService = oAuthService;
        private readonly IOAuthLoginRecordService _oAuthLoginService = oAuthLoginService;
        private readonly IOAuthAccountProvisioner? _accountProvisioner = accountProvisioners.FirstOrDefault();
        private readonly HttpClientWrapper _http = httpClient;
        private readonly ITextProvider _textProvider = textProvider;

        /// <inheritdoc />
        public async Task<string> OAuth2UrlAsync(string? type, string? redirectUri)
        {
            var provider = await RequireProviderAsync(type);
            // state 仅作为回跳校验占位，不再携带站点信息
            var state = Guid.NewGuid().ToString("N");
            return $"{QQConfig.OAuthEndpoint}?response_type=code&client_id={provider.ClientId}&redirect_uri={redirectUri}&state={state}";
        }

        /// <inheritdoc />
        public async Task<int> OAuth2SignInAsync(string? type, string? code, string? redirectUri)
        {
            var provider = await RequireProviderAsync(type);
            var accessToken = await ExchangeTokenAsync(provider, code, redirectUri);
            var openId = await ResolveOpenIdAsync(accessToken);

            // 已授权过的账号直接复用，避免重复开户
            var record = await _oAuthLoginService.GetByOpenIdAsync(QQConfig.Provider, openId);
            if (record != null)
            {
                return record.UserId ?? 0;
            }

            return await ProvisionAndBindAsync(provider, openId, accessToken);
        }

        /// <summary>
        /// 取当前启用的 QQ 开放平台配置
        /// </summary>
        private async Task<OAuthProviders> RequireProviderAsync(string? type)
            => await _oAuthService.GetEnabledAsync(QQConfig.Provider, type)
               ?? throw new ResponseException(_textProvider.Get("OAuth.Provider.ConfigError"));

        /// <summary>
        /// 第一步：用授权 code 换取 AccessToken
        /// </summary>
        private async Task<string> ExchangeTokenAsync(OAuthProviders provider, string? code, string? redirectUri)
        {
            var url = $"{QQConfig.TokenEndpoint}?grant_type=authorization_code&client_id={provider.ClientId}&client_secret={provider.ClientSecret}&code={code}&redirect_uri={redirectUri}&fmt=json";
            var (token, body) = await GetJsonAsync<TokenResultDto>(url);
            if (token?.AccessToken == null)
            {
                throw RemoteFailure("获取AccessToken失败", ReadErrorCode(body));
            }
            return token.AccessToken;
        }

        /// <summary>
        /// 第二步：用 AccessToken 换取用户 OpenId
        /// </summary>
        private async Task<string> ResolveOpenIdAsync(string accessToken)
        {
            var url = $"{QQConfig.UserIdentityEndpoint}?access_token={accessToken}&fmt=json";
            var (identity, body) = await GetJsonAsync<OpenIdResultDto>(url);
            if (identity?.OpenId == null)
            {
                throw RemoteFailure("获取用户OpenId失败", ReadErrorCode(body));
            }
            return identity.OpenId;
        }

        /// <summary>
        /// 第三步：拉取用户资料、交由业务侧开户并登记授权关系
        /// </summary>
        private async Task<int> ProvisionAndBindAsync(OAuthProviders provider, string openId, string accessToken)
        {
            var url = $"{QQConfig.UserInfoEndpoint}?access_token={accessToken}&oauth_consumer_key={provider.ClientId}&openid={openId}";
            var (profile, _) = await GetJsonAsync<UserInfoResultDto>(url);
            if (profile == null || profile.Ret != "0")
            {
                throw new ResponseException(_textProvider.Get("OAuth.Provider.UserInfoFailed", profile?.Ret, profile?.Msg));
            }

            var userId = await OAuthAccountProvision.ProvisionAsync(
                _accountProvisioner, provider.Provider, openId, profile.NickName, profile.FigureUrl2, _textProvider)
                ?? throw new ResponseException(_textProvider.Get("OAuth.Provision.ProvisionFailed"));

            await _oAuthLoginService.AddAsync(new OAuthLoginRecords
            {
                OAuthId = provider.Id,
                Provider = provider.Provider,
                UserId = userId,
                OpenId = openId
            });
            return userId;
        }

        /// <summary>
        /// 发起 GET 请求并反序列化响应体（同时回传原文用于提取错误码）
        /// </summary>
        private async Task<(T? Data, string? Body)> GetJsonAsync<T>(string url)
        {
            var response = await _http.SendAsync(new HttpRequest { Url = url });
            return (response.Content.DeserializeJson<T>(), response.Content);
        }

        private static string? ReadErrorCode(string? body)
            => body.DeserializeJson<Dictionary<string, string>>()?["error"];

        private static ResponseException RemoteFailure(string stage, string? code)
            => new($"{stage}，错误码：{code}，请联系客服");
    }
}
