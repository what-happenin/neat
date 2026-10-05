using Core.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.Client.Controllers
{
    /// <summary>
    /// 客户端演示接口 - 用于验证 client 分组与 C 端公共入口联通性
    /// </summary>
    [Area("Client")]
    [Route($"api/client/{ApiRouteVersions.V1}/demo")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "client")]
    public class DemoController : ControllerBase
    {
        /// <summary>
        /// 客户端存活探测 - 返回当前服务时间，验证 client 分组可访问
        /// </summary>
        [AllowAnonymous]
        [HttpGet("ping")]
        public IActionResult Ping()
            => Ok(new { message = "pong", time = DateTime.Now });
    }
}