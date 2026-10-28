using Contracts;
using Contracts.Foundation.Config;
using Contracts.Modules.Auth;
using Contracts.Modules.OAuth;
using Core.Constants;
using Core.Exceptions;
using Core.Extensions;
using Core.Infrastructure.Security.Crypto;
using Core.Infrastructure.Serialization;
using Domain.Dtos.Login;
using Domain.Entities.OAuth;
using Domain.Enums.System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Web.Areas.Auth.Controllers
{
    /// <summary>
    /// 第三方授权接口（前后台共用） - 负责跳转链接生成与授权回调换令牌
    /// <para>
    /// 平台差异由 <see cref="IOAuthLoginHandler"/> 实现类承载，本控制器只做：
    /// 取配置（启用 + 已配置校验、secret 解密）→ 生成/校验 state → 分发到 handler。
    /// </para>
    /// </summary>
    [Area("Auth")]
    [Route($"api/auth/{ApiRouteVersions.V1}/oauth")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "auth")]
    public class OAuthController(
        IAuthService authService,
        IOAuthProviderService providerService,
        IOAuthStateService stateService,
        IEnumerable<IOAuthLoginHandler> handlers,
        IConfigService configService,
        OpenApiSecretProtector secretProtector,
        ITextProvider textProvider) : ControllerBase
    {
        private readonly IAuthService _authService = authService;
        private readonly IOAuthProviderService _providerService = providerService;
        private readonly IOAuthStateService _stateService = stateService;
        private readonly IEnumerable<IOAuthLoginHandler> _handlers = handlers;
        private readonly IConfigService _configService = configService;
        private readonly OpenApiSecretProtector _secretProtector = secretProtector;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 生成第三方授权跳转链接
        /// 示例：/oauth/redirect?provider=github&amp;type=web&amp;redirectUri=https://example.com/cb
        /// </summary>
        [HttpGet("redirect")]
        [AllowAnonymous]
        public async Task<IActionResult> Redirect([FromQuery] string provider, [FromQuery] string? type, [FromQuery] string redirectUri)
        {
            var handler = RequireHandler(provider);
            // 未指定前端类型时按 PC 网站处理
            var clientType = type.IsNotNullOrEmpty() ? type! : "web";
            var entity = await RequireProviderAsync(provider, clientType);

            string? codeVerifier = null;
            string? codeChallenge = null;
            if (handler.SupportsPkce)
            {
                (codeVerifier, codeChallenge) = PkceHelper.CreatePair();
            }

            var state = await _stateService.CreateAsync(handler.Provider, redirectUri, codeVerifier);
            return Ok(await handler.BuildAuthorizeUrlAsync(entity, redirectUri, state, codeChallenge));
        }

        /// <summary>
        /// 第三方授权登录（用回调 code 换取本系统令牌）
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> SignIn([FromBody] LoginOAuthDto loginDto)
        {
            // state 一次性消费：伪造/过期/重放一律拒绝
            var session = await _stateService.ConsumeAsync(loginDto.State)
                          ?? throw new ResponseException(_textProvider.Get("OAuth.State.Invalid"));

            if (!string.Equals(session.Provider, loginDto.Provider, StringComparison.OrdinalIgnoreCase))
            {
                throw new ResponseException(_textProvider.Get("OAuth.State.Invalid"));
            }

            var redirectUri = loginDto.RedirectUri.IsNotNullOrEmpty() ? loginDto.RedirectUri! : session.RedirectUri;
            if (!string.Equals(redirectUri, session.RedirectUri, StringComparison.Ordinal))
            {
                throw new ResponseException(_textProvider.Get("OAuth.State.Invalid"));
            }

            var handler = RequireHandler(loginDto.Provider);
            var entity = await RequireProviderAsync(handler.Provider, loginDto.Type);

            // 仅 web / h5 两种前端类型支持回调换令牌，其余类型不换取用户身份
            var userId = loginDto.Type is "web" or "h5"
                ? await handler.LoginAsync(entity, loginDto.Code ?? string.Empty, redirectUri, session.CodeVerifier)
                : 0;
            return Ok(await _authService.OAuthAsync(userId));
        }

        /// <summary>
        /// 登录页可用的第三方平台清单（匿名）
        /// <para>
        /// 受"登录页第三方登录总开关"控制：关闭时返回空数组；
        /// 开启时只返回"启用 + web + 已配置凭据"的项，不含 secret。
        /// </para>
        /// </summary>
        [HttpGet("providers")]
        [AllowAnonymous]
        public async Task<IActionResult> Providers()
        {
            if (!await IsLoginPageEnabledAsync())
            {
                return Ok(Array.Empty<object>());
            }

            var list = await _providerService.GetClientListAsync("OAuth:LoginProviders", 50, new[] { "web" }, null, "SortOrder");
            var result = list
                .Where(x => !string.IsNullOrWhiteSpace(x.ClientId) && !string.IsNullOrWhiteSpace(x.ClientSecret))
                .Select(x => new
                {
                    provider = x.Provider,
                    title = x.Title,
                    imgUrl = x.ImgUrl
                })
                .ToList();
            return Ok(result);
        }

        /// <summary>登录页第三方登录总开关（系统设置，默认关闭）</summary>
        private async Task<bool> IsLoginPageEnabledAsync()
        {
            var config = await _configService.QueryByTypeAsync(ConfigType.OAuthLogin);
            if (string.IsNullOrWhiteSpace(config?.JsonData))
            {
                return false;
            }

            var data = config!.JsonData!.DeserializeJson<OAuthLoginPageConfig>();
            return data?.LoginPageEnabled ?? false;
        }

        /// <summary>按 provider 取启用且已配置凭据的平台配置，并把 secret 解密为明文</summary>
        private async Task<OAuthProviders> RequireProviderAsync(string provider, string? type)
        {
            var entity = await _providerService.GetEnabledAsync(provider, type)
                         ?? throw new ResponseException(_textProvider.Get("OAuth.Provider.ConfigError"));

            if (string.IsNullOrWhiteSpace(entity.ClientId) || string.IsNullOrWhiteSpace(entity.ClientSecret))
            {
                throw new ResponseException(_textProvider.Get("OAuth.Provider.NotConfigured"));
            }

            // 历史明文（无 encv1 前缀）解密返回 null，按原值使用
            entity.ClientSecret = _secretProtector.Decrypt(entity.ClientSecret) ?? entity.ClientSecret;
            return entity;
        }

        private IOAuthLoginHandler RequireHandler(string? provider)
            => _handlers.FirstOrDefault(h => string.Equals(h.Provider, provider, StringComparison.OrdinalIgnoreCase))
               ?? throw new ResponseException(_textProvider.Get("OAuth.Provider.Unsupported"));

        /// <summary>系统设置 OAuthLogin 的 JSON 结构</summary>
        private sealed class OAuthLoginPageConfig
        {
            public bool LoginPageEnabled { get; set; }
        }
    }
}
