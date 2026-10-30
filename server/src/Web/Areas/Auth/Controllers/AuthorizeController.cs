using Core.Constants;
using Contracts;
using Contracts.Modules.Auth;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Web.Areas.Auth.Controllers
{
    /// <summary>
    /// 登录与令牌接口（前后台共用） - 只做请求转发，认证逻辑集中在 IAuthService / ITokenService
    /// </summary>
    [Area("Auth")]
    [Route($"api/auth/{ApiRouteVersions.V1}/auth")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "auth")]
    public class AuthorizeController(IAuthService authService, ITokenService tokenService, SignInManager<ApplicationUser> signInManager
        , IAuthSessionService authSessionService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;
        private readonly ITokenService _tokenService = tokenService;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
        private readonly IAuthSessionService _authSessionService = authSessionService;

        /// <summary>
        /// 用 RefreshToken 换取新的访问令牌
        /// </summary>
        [AllowAnonymous]
        [HttpPost("retoken")]
        [EnableRateLimiting("GeneralPolicy")]
        public async Task<IActionResult> RefreshToken([FromBody] Tokens token)
            => Ok(await _tokenService.GetRefreshTokenAsync(token.RefreshToken));

        /// <summary>
        /// 公开注册：按"账户注册设置"校验注册开关、保留关键字、审核与 IP 间隔后创建普通用户账号
        /// 示例：POST /api/auth/v1/auth/register
        /// Body: { "userName":"user01", "password":"P@ssw0rd!" }
        /// </summary>
        [AllowAnonymous]
        [HttpPost("register")]
        [EnableRateLimiting("StrictPolicy")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
            => Ok(await _authService.RegisterAsync(dto));

        /// <summary>
        /// 用户名 / 邮箱 / 手机号 + 密码登录
        /// </summary>
        [AllowAnonymous]
        [HttpPost("login")]
        [EnableRateLimiting("StrictPolicy")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
            => Ok(await _authService.LoginAsync(loginDto));

        /// <summary>
        /// 短信验证码直接登录
        /// </summary>
        [AllowAnonymous]
        [HttpPost("login/phone")]
        [EnableRateLimiting("SmsPolicy")]
        public async Task<IActionResult> LoginPhone([FromBody] LoginPhoneDto loginDto)
            => Ok(await _authService.PhoneAsync(loginDto));

        /// <summary>
        /// 通过手机或邮箱验证码重设登录密码
        /// </summary>
        [AllowAnonymous]
        [HttpPost("reset")]
        [EnableRateLimiting("StrictPolicy")]
        public async Task<IActionResult> ResetPassword([FromBody] PasswordResetDto modelDto)
        {
            await _authService.ResetAsync(modelDto);
            return NoContent();
        }

        /// <summary>
        /// 注销登录：吊销服务端刷新令牌、写踢出时间戳（让 access token 立即失效）并清理登录态
        /// </summary>
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var userId = await RevokeCurrentTokenAsync();

            // 仅吊销 refresh token 不足以保证安全：JWT 无状态，已签发的 access token 在剩余有效期内仍可调用接口，
            // 因此需要写"全局踢出时间戳"，由鉴权链路比对 iat 判其失效。
            if (userId > 0)
            {
                await _authSessionService.KickoutAsync(userId, "用户主动登出");
            }

            await _signInManager.SignOutAsync();
            return NoContent();
        }

        /// <summary>
        /// 吊销当前登录用户的刷新令牌并返回用户ID；未登录或标识非法时返回 0
        /// </summary>
        private async Task<int> RevokeCurrentTokenAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(claim, out var userId))
            {
                await _tokenService.RevokeRefreshTokenAsync(userId);
                return userId;
            }

            return 0;
        }
    }
}
