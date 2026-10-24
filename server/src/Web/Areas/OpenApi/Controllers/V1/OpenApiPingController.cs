using Core.Constants;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Web.Hosting.OpenApi;

namespace Web.Areas.OpenApi.Controllers.V1
{
    /// <summary>
    /// 开放平台基础接口（V3 请求签名鉴权）
    /// </summary>
    [Area("OpenApi")]
    [Route($"api/openapi/{ApiRouteVersions.V1}/ping")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "openapi")]
    [Authorize(AuthenticationSchemes = OpenApiSignatureDefaults.AuthenticationScheme)]
    [EnableRateLimiting("OpenApiPerClient")]
    public class OpenApiPingController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "pong", time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
        }
    }
}
