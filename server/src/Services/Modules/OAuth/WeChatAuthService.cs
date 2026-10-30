using Core.Infrastructure.Serialization;
using Core.Exceptions;
using Contracts;
using Core.Infrastructure.Externals.WeChat;
using Domain.Enums.System;
using Core.Infrastructure.Http;

namespace Services.Modules.OAuth
{
    /// <summary>
    /// 微信开放平台 / 公众号授权服务
    /// </summary>
    public class WeChatAuthService(IOAuthProviderService oAuthService,
        IOAuthLoginRecordService oAuthLoginService, IEnumerable<IOAuthAccountProvisioner> accountProvisioners,
        HttpClientWrapper httpClient, ITextProvider textProvider) : IWeChatAuthService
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
            // 公众号走 snsapi_userinfo 授权，PC 扫码走 snsapi_login
            return type == "h5"
                ? $"{WeChatConfig.OAuthH5Endpoint}?appid={provider.ClientId}&redirect_uri={redirectUri}&response_type=code&scope=snsapi_userinfo&state={state}#wechat_redirect"
                : $"{WeChatConfig.OAuthEndpoint}?appid={provider.ClientId}&redirect_uri={redirectUri}&response_type=code&scope=snsapi_login&state={state}#wechat_redirect";
        }

        /// <inheritdoc />
        public async Task<int> OAuth2SignInAsync(string? type, string? code)
        {
            var provider = await RequireProviderAsync(type);
            var token = await ExchangeTokenAsync(provider, code);

            // 已授权过的账号直接复用，避免重复开户
            var record = await _oAuthLoginService.GetByOpenIdAsync(WeChatConfig.Provider, token.OpenId);
            if (record != null)
            {
                return record.UserId ?? 0;
            }

            return await ProvisionAndBindAsync(provider, token);
        }

        /// <summary>
        /// 取当前启用的微信开放平台配置
        /// </summary>
        private async Task<OAuthProviders> RequireProviderAsync(string? type)
            => await _oAuthService.GetEnabledAsync(WeChatConfig.Provider, type)
               ?? throw new ResponseException(_textProvider.Get("OAuth.Provider.ConfigError"));

        /// <summary>
        /// 第一步：用授权 code 换取 AccessToken（微信在令牌响应里一并返回 OpenId）
        /// </summary>
        private async Task<TokenResultDto> ExchangeTokenAsync(OAuthProviders provider, string? code)
        {
            var url = $"{WeChatConfig.TokenEndpoint}?appid={provider.ClientId}&secret={provider.ClientSecret}&code={code}&grant_type=authorization_code";
            var (token, body) = await GetJsonAsync<TokenResultDto>(url);
            if (token?.AccessToken == null)
            {
                throw RemoteFailure("获取AccessToken失败", ReadErrorCode(body));
            }
            return token;
        }

        /// <summary>
        /// 第二步：拉取用户资料、交由业务侧开户并登记授权关系
        /// </summary>
        private async Task<int> ProvisionAndBindAsync(OAuthProviders provider, TokenResultDto token)
        {
            var url = $"{WeChatConfig.UserInfoEndpoint}?access_token={token.AccessToken}&openid={token.OpenId}&lang=zh_CN";
            var (profile, body) = await GetJsonAsync<UserInfoResultDto>(url);
            if (profile?.OpenId == null)
            {
                var error = body.DeserializeJson<Dictionary<string, string>>();
                throw new ResponseException(_textProvider.Get("OAuth.Provider.UserInfoFailed", error?["errcode"], error?["errmsg"]));
            }

            var userId = await OAuthAccountProvision.ProvisionAsync(
                _accountProvisioner, provider.Provider, profile.OpenId, profile.NickName, profile.HeadImgUrl, _textProvider)
                ?? throw new ResponseException(_textProvider.Get("OAuth.Provision.ProvisionFailed"));

            await _oAuthLoginService.AddAsync(new OAuthLoginRecords
            {
                OAuthId = provider.Id,
                Provider = provider.Provider,
                UserId = userId,
                OpenId = profile.OpenId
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
            => body.DeserializeJson<Dictionary<string, string>>()?["errcode"];

        private static ResponseException RemoteFailure(string stage, string? code)
            => new($"{stage}，错误码：{code}，请联系客服");
    }
}
