using Core.Constants;
using Contracts;
using Contracts.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.Client.Controllers.Auth
{
    /// <summary>
    /// 登录与令牌接口 - 只做请求转发，认证逻辑集中在 ITokenService
    /// </summary>
    [Area("Client")]
    [Route($"api/client/{ApiRouteVersions.V1}/auth")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "client")]
    public class AuthorizeController(IAuthenticationManager authenticationManager, ITokenService tokenService, SignInManager<ApplicationUser> signInManager) : ControllerBase
    {
        private readonly IAuthenticationManager _authenticationManager = authenticationManager;
        private readonly ITokenService _tokenService = tokenService;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;

        /// <summary>
        /// 用 RefreshToken 换取新的访问令牌
        /// </summary>
        [AllowAnonymous]
        [HttpPost("retoken")]
        public async Task<IActionResult> RefreshToken([FromBody] Tokens token)
            => Ok(await _tokenService.GetRefreshTokenAsync(token.RefreshToken));

        /// <summary>
        /// 用户名 / 邮箱 / 手机号 + 密码登录
        /// </summary>
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
            => Ok(await _authenticationManager.LoginAsync(loginDto));

        /// <summary>
        /// 短信验证码直接登录
        /// </summary>
        [AllowAnonymous]
        [HttpPost("login/phone")]
        public async Task<IActionResult> LoginPhone([FromBody] LoginPhoneDto loginDto)
            => Ok(await _authenticationManager.PhoneAsync(loginDto));

        /// <summary>
        /// 通过手机或邮箱验证码重设登录密码
        /// </summary>
        [AllowAnonymous]
        [HttpPost("reset")]
        public async Task<IActionResult> ResetPassword([FromBody] PasswordResetDto modelDto)
        {
            await _authenticationManager.ResetAsync(modelDto);
            return NoContent();
        }

        /// <summary>
        /// 注销登录：吊销服务端刷新令牌并清理登录态
        /// </summary>
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await RevokeCurrentTokenAsync();
            await _signInManager.SignOutAsync();
            return NoContent();
        }

        /// <summary>吊销当前登录用户的刷新令牌；未登录或标识非法时静默跳过</summary>
        private async Task RevokeCurrentTokenAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(claim, out var userId))
            {
                await _tokenService.RevokeRefreshTokenAsync(userId);
            }
        }
    }
}
