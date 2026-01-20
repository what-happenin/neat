using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Domain.Dtos.OpenApi;
using Contracts;

namespace Web.Controllers.OpenApi
{
    /// <summary>
    /// 开放平台认证
    /// </summary>
    [Route("openapi/auth")]
    [Route("api/openapi/token")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "openapi")]
    public class OpenApiAuthController(ITokenService tokenService) : ControllerBase
    {
        private readonly ITokenService _tokenService = tokenService;

        /// <summary>
        /// 获取访问令牌（Client Credentials）
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Token([FromBody] TokenRequestDto req)
        {
            var resp = await _tokenService.CreateClientTokenAsync(req.ClientId, req.ClientSecret, Core.Enums.WriteRoRead.Read);
            if (resp == null)
            {
                return Unauthorized(new { error = "invalid_client" });
            }

            return Ok(resp);
        }
    }
}
