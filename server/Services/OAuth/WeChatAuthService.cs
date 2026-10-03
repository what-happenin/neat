using Core.Helpers;
using Core.Exceptions;
using Contracts;
using Domain.OAuth.WeChat;
using Domain.Enums.System;
using Microsoft.AspNetCore.Http;
using Core.Infrastructure.Http;

namespace Services.OAuth
{
    /// <summary>
    /// 微信授权接口实现
    /// </summary>
    public class WeChatAuthService : IWeChatAuthService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IOAuthProviderService _oAuthService;
        private readonly IOAuthLoginRecordService _oAuthLoginService;
        private readonly IOAuthAccountProvisioner? _accountProvisioner;
        private readonly HttpClientWrapper _http;

        public WeChatAuthService(IHttpContextAccessor httpContextAccessor, IOAuthProviderService oAuthService,
            IOAuthLoginRecordService oAuthLoginService, IEnumerable<IOAuthAccountProvisioner> accountProvisioners, HttpClientWrapper httpClient)
        {
            _httpContextAccessor = httpContextAccessor;
            _oAuthService = oAuthService;
            _oAuthLoginService = oAuthLoginService;
            _accountProvisioner = accountProvisioners.FirstOrDefault();
            _http = httpClient;
        }

        /// <summary>
        /// OAuth2生成授权跳转链接
        /// </summary>
        public async Task<string> OAuth2UrlAsync(string? type, string? redirectUri)
        {
            //取得开放平台信息
            var model = await _oAuthService.QueryAsync<OAuthProviders>(x => x.Provider == WeChatConfig.Provider && x.Type == type && x.Status == EnableStatus.Enabled);
            if (model == null)
            {
                throw new ResponseException("授权平台设置有误，请联系客服");
            }
            //state 仅作为回跳校验占位，不再携带站点信息
            var state = Guid.NewGuid().ToString("N");
            //检查是公众号还是PC
            if (type == "h5")
            {
                return $"{WeChatConfig.OAuthH5Endpoint}?appid={model.ClientId}&redirect_uri={redirectUri}&response_type=code&scope=snsapi_userinfo&state={state}#wechat_redirect";
            }
            return $"{WeChatConfig.OAuthEndpoint}?appid={model.ClientId}&redirect_uri={redirectUri}&response_type=code&scope=snsapi_login&state={state}#wechat_redirect";

        }

        /// <summary>
        /// OAuth2授权账户
        /// </summary>
        public async Task<int> OAuth2SignInAsync(string? type, string? code)
        {
            //取得开放平台信息
            var model = await _oAuthService.QueryAsync<OAuthProviders>(x => x.Provider == WeChatConfig.Provider && x.Type == type && x.Status == EnableStatus.Enabled);
            if (model == null)
            {
                throw new ResponseException("授权平台设置有误，请联系客服");
            }
            //第一步：通过Authorization Code获取Access Token
            var tokenUrl = $"{WeChatConfig.TokenEndpoint}?appid={model.ClientId}&secret={model.ClientSecret}&code={code}&grant_type=authorization_code";
            var tokenResp = await _http.SendAsync(new Core.Infrastructure.Http.HttpRequest { Url = tokenUrl });
            var tokenDto = JsonHelper.ToJson<TokenResultDto>(tokenResp.Content);
            if (tokenDto?.AccessToken == null)
            {
                var dic = JsonHelper.ToJson<Dictionary<string, string>>(tokenResp.Content);
                throw new ResponseException($"获取AccessToken失败，错误码：{dic?["errcode"]}，请联系客服");
            }
            //如果用户已授权，则直接返回
            var loginModel = await _oAuthLoginService.QueryAsync<OAuthLoginRecords>(x => x.Provider == WeChatConfig.Provider && x.OpenId == tokenDto.OpenId);
            if (loginModel != null)
            {
                return loginModel.UserId ?? 0;
            }
            //第二步：获取用户信息
            var userUrl = $"{WeChatConfig.UserInfoEndpoint}?access_token={tokenDto.AccessToken}&openid={tokenDto.OpenId}&lang=zh_CN";
            var userResp = await _http.SendAsync(new Core.Infrastructure.Http.HttpRequest { Url = userUrl });
            var userDto = JsonHelper.ToJson<UserInfoResultDto>(userResp.Content);
            if (userDto?.OpenId == null)
            {
                var dic = JsonHelper.ToJson<Dictionary<string, string>>(userResp.Content);
                throw new ResponseException($"获取用户信息失败，错误码：{dic?["errcode"]}，错误消息：{dic?["errmsg"]}，请联系客服");
            }
            //第三步：交由业务侧开户（会员体系通过 IOAuthAccountProvisioner 接入）
            var userId = await OAuthAccountProvision.ProvisionAsync(
                _accountProvisioner, model.Provider, userDto.OpenId, userDto.NickName, userDto.HeadImgUrl)
                ?? throw new ResponseException("开通账户失败，请联系客服");
            //第四步：关联用户授权
            await _oAuthLoginService.AddAsync(new OAuthLoginRecords
            {
                OAuthId = model.Id,
                Provider = model.Provider,
                UserId = userId,
                OpenId = userDto.OpenId
            });
            return userId;
        }
    }
}
