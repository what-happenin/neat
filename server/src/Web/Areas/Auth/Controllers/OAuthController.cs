using Core.Constants;
using Core.Exceptions;
using Core.Extensions;
using Contracts;
using Contracts.Modules.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Core.Infrastructure.Localization.Abstractions;
using System.Net;

namespace Web.Areas.Auth.Controllers
{
    /// <summary>
    /// 第三方授权接口（前后台共用） - 负责跳转链接生成与授权回调换令牌
    /// </summary>
    [Area("Auth")]
    [Route($"api/auth/{ApiRouteVersions.V1}/oauth")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "auth")]
    public class OAuthController(IAuthService authService, IQQAuthService qqAuthExecute, IWeChatAuthService wechatAuthExecute, ITextProvider textProvider) : ControllerBase
    {
        private readonly IAuthService _authService = authService;
        private readonly IQQAuthService _qqAuthExecute = qqAuthExecute;
        private readonly IWeChatAuthService _wechatAuthExecute = wechatAuthExecute;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 生成第三方授权跳转链接
        /// 示例：/oauth/redirect?provider=qq&amp;type=web&amp;redirectUri=https://example.com/cb
        /// </summary>
        [HttpGet("redirect")]
        [AllowAnonymous]
        public async Task<IActionResult> Redirect([FromQuery] string provider, [FromQuery] string? type, [FromQuery] string redirectUri)
        {
            var endpoint = RequireEndpoint(provider);
            var encodedUri = WebUtility.UrlEncode(redirectUri);
            // 未指定前端类型时按 PC 网站处理
            var clientType = type.IsNotNullOrEmpty() ? type : "web";
            return Ok(await endpoint.BuildUrlAsync(clientType, encodedUri));
        }

        /// <summary>
        /// 第三方授权登录（用回调 code 换取本系统令牌）
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> SignIn([FromBody] LoginOAuthDto loginDto)
        {
            var endpoint = RequireEndpoint(loginDto.Provider);
            // 仅 web / h5 两种前端类型支持回调换令牌，其余类型不换取用户身份
            var userId = loginDto.Type is "web" or "h5"
                ? await endpoint.SignInAsync(loginDto.Type, loginDto.Code, loginDto.RedirectUri)
                : 0;
            return Ok(await _authService.OAuthAsync(userId));
        }

        /// <summary>
        /// 开放平台端点描述符 - 把"平台标识 → 生成链接 / 授权登录"的差异收敛到一处
        /// </summary>
        private sealed record ProviderEndpoint(
            string Provider,
            Func<string, string, Task<string>> BuildUrlAsync,
            Func<string, string?, string?, Task<int>> SignInAsync);

        /// <summary>
        /// 已接入的开放平台清单；新增平台只需在此登记一行
        /// </summary>
        private IEnumerable<ProviderEndpoint> SupportedEndpoints()
        {
            yield return new ProviderEndpoint(
                Core.Infrastructure.Externals.QQ.QQConfig.Provider,
                (clientType, encodedUri) => _qqAuthExecute.OAuth2UrlAsync(clientType, encodedUri),
                (clientType, code, redirectUri) => _qqAuthExecute.OAuth2SignInAsync(clientType, code, redirectUri));

            yield return new ProviderEndpoint(
                Core.Infrastructure.Externals.WeChat.WeChatConfig.Provider,
                (clientType, encodedUri) => _wechatAuthExecute.OAuth2UrlAsync(clientType, encodedUri),
                (clientType, code, _) => _wechatAuthExecute.OAuth2SignInAsync(clientType, code));
        }

        private ProviderEndpoint RequireEndpoint(string? provider)
            => SupportedEndpoints().FirstOrDefault(e => e.Provider == provider)
               ?? throw new ResponseException(_textProvider.Get("OAuth.Provider.Unsupported"));
    }
}
