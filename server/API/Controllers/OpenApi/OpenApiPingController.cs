using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace API.Controllers.OpenApi
{
    /// <summary>
    /// 开放平台基础接口
    /// </summary>
    [Route("api/openapi/v1/ping")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "openapi")]
    [Authorize]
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
