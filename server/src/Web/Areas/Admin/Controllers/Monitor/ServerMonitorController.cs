using Contracts.Modules.Monitor;
using Core.Constants;
using Domain.Dtos.Monitor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Filters;

namespace Web.Areas.Admin.Controllers.Monitor
{
    /// <summary>
    /// 服务器监控控制器：当前进程/容器视角的 CPU / 内存 / 磁盘 / 节点信息
    /// </summary>
    [Area("Admin")]
    [ApiController]
    [Route("api/admin/monitor/server")]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize]
    public class ServerMonitorController(IServerMonitorService serverMonitorService) : ControllerBase
    {
        private readonly IServerMonitorService _serverMonitorService = serverMonitorService;

        /// <summary>
        /// 服务器监控全量数据（概览 + CPU + 内存 + 磁盘 + 节点）
        /// </summary>
        /// <returns>服务器监控聚合数据</returns>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.Monitor.View)]
        public async Task<ActionResult<ServerMonitorDto>> GetServerMonitor()
            => Ok(await _serverMonitorService.GetServerMonitorAsync());
    }
}