using Contracts;
using Domain.Entities;
using Domain.Dtos;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    /// <summary>
    /// 用户登录与令牌相关接口（仅负责请求转发，业务在ITokenService中实现）
    /// </summary>
    [Route("auth")]
    [Route("api/system/auth")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "system")]
    public class AuthorizeController(
        ITokenService tokenService,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        SignInManager<ApplicationUser> signInManager) : ControllerBase
    {
        private readonly ITokenService _tokenService = tokenService;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;

        /// <summary>
        /// 使用RefreshToken刷新访问令牌
        /// </summary>
        [AllowAnonymous]
        [HttpPost("retoken")]
        public async Task<IActionResult> RefreshToken([FromBody] Tokens token)
        {
            var resultDto = await _tokenService.GetRefreshTokenAsync(token.RefreshToken);
            return Ok(resultDto);
        }

        /// <summary>
        /// 用户名密码登录（支持用户名/邮箱/手机号 + 密码）
        /// </summary>
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var resultDto = await _tokenService.LoginAsync(loginDto);
            return Ok(resultDto);
        }

        /// <summary>
        /// 手机验证码登录（使用短信验证码直接获取访问令牌）
        /// </summary>
        [AllowAnonymous]
        [HttpPost("login/phone")]
        public async Task<IActionResult> LoginPhone([FromBody] LoginPhoneDto loginDto)
        {
            var resultDto = await _tokenService.PhoneAsync(loginDto);
            return Ok(resultDto);
        }

        /// <summary>
        /// 重设登录密码（通过手机或邮箱验证码）
        /// </summary>
        [AllowAnonymous]
        [HttpPost("reset")]
        public async Task<IActionResult> ResetPassword([FromBody] PasswordResetDto modelDto)
        {
            await _tokenService.ResetAsync(modelDto);
            return NoContent();
        }

        /// <summary>
        /// 注销登录（清除服务器端登录状态）
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out int userId))
            {
                await _tokenService.RevokeRefreshTokenAsync(userId);
            }
            await _signInManager.SignOutAsync();
            return NoContent();
        }
    }
}
