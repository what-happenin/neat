using Core.Constants;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Domain.Dtos.OpenApi;
using Contracts;
using Contracts.Modules.Auth;

namespace Web.Areas.OpenApi.Controllers.V1
{
    /// <summary>
    /// 开放平台认证
    /// </summary>
    [Area("OpenApi")]
    [Route($"api/openapi/{ApiRouteVersions.V1}/auth")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "openapi")]
    public class OpenApiAuthController(ITokenService tokenService) : ControllerBase
    {
        private readonly ITokenService _tokenService = tokenService;

        /// <summary>
        /// 获取访问令牌（Client Credentials）
        /// </summary>
        [HttpPost("token")]
        [AllowAnonymous]
        [EnableRateLimiting("StrictPolicy")]
        public async Task<IActionResult> Token([FromBody] TokenRequestDto req)
        {
            var resp = await _tokenService.CreateClientTokenAsync(req.ClientId, req.ClientSecret);
            if (resp == null)
            {
                return Unauthorized(new { error = "invalid_client" });
            }

            return Ok(resp);
        }
    }
}
