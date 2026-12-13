using Contracts;
using Contracts.Modules.Monitor;
using Contracts.Modules.System;
using Core.Constants;
using Core.Exceptions;
using Domain.Dtos.Monitor;
using Domain.Dtos.System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Core.Infrastructure.Localization.Abstractions;
using Web.Filters;
using Web.Hosting.Controllers;

namespace Web.Areas.Admin.Controllers.Monitor
{
    /// <summary>
    /// 在线用户监控控制器：管理员视角的在线会话统计 / 列表 / 强退 / 最近登录
    /// </summary>
    /// <remarks>
    /// 与服务器监控同属「监控管理」菜单组；查看用 Monitor.View，强退用 Monitor.OnlineKick（危险操作细分）。
    /// </remarks>
    [Area("Admin")]
    [ApiController]
    [Route("api/admin/monitor/online")]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize]
    public class OnlineUserMonitorController(
        IOnlineUserMonitorService onlineUserMonitorService,
        ILoginLogService loginLogService,
        ITextProvider textProvider) : AdminControllerBase(textProvider)
    {
        private readonly IOnlineUserMonitorService _onlineUserMonitorService = onlineUserMonitorService;
        private readonly ILoginLogService _loginLogService = loginLogService;

        /// <summary>
        /// 统计卡（当前在线会话 / 在线用户 / 今日登录 / 今日独立用户 / 今日失败登录）
        /// 示例：GET /api/admin/monitor/online/stats
        /// </summary>
        [HttpGet("stats")]
        [PermissionAuthorize(Permissions.System.Monitor.View)]
        public async Task<ActionResult<OnlineMonitorStatsDto>> GetStats()
            => Ok(await _onlineUserMonitorService.GetStatsAsync());

        /// <summary>
        /// IP 分布地图数据（中国省份/全球国家聚合，基于在线会话实时解析）
        /// 示例：GET /api/admin/monitor/online/map-data
        /// </summary>
        [HttpGet("map-data")]
        [PermissionAuthorize(Permissions.System.Monitor.View)]
        public async Task<ActionResult<OnlineMonitorMapDto>> GetMapData()
            => Ok(await _onlineUserMonitorService.GetMapDataAsync());

        /// <summary>
        /// 在线会话列表（跨用户聚合，支持 IP / 位置筛选 + 分页）
        /// 示例：GET /api/admin/monitor/online/sessions?pageIndex=1&amp;pageSize=10&amp;ip=192.168
        /// </summary>
        [HttpGet("sessions")]
        [PermissionAuthorize(Permissions.System.Monitor.View)]
        public async Task<IActionResult> GetSessions([FromQuery] OnlineSessionParameter param)
        {
            var page = await _onlineUserMonitorService.GetOnlineSessionsAsync(param);
            AttachPaginationHeader(page.TotalCount, page.PageSize, page.PageIndex, page.TotalPages);
            return Ok(page.Items);
        }

        /// <summary>
        /// 强退指定会话（危险操作，需 kick 权限；服务端按 sessionId 反查所属用户）
        /// 示例：DELETE /api/admin/monitor/online/sessions/{sessionId}
        /// </summary>
        [HttpDelete("sessions/{sessionId}")]
        [PermissionAuthorize(Permissions.System.Monitor.OnlineKick)]
        public async Task<IActionResult> KickSession([FromRoute] string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            }

            var removed = await _onlineUserMonitorService.KickSessionAsync(sessionId);
            if (!removed)
            {
                // 会话已离线（未命中）不算错误：幂等成功，便于前端重复操作不报错
                return NoContent();
            }

            return NoContent();
        }

        /// <summary>
        /// 最近登录列表（成功 + 失败，按用户名筛选，分页；含 IP 归属位置）
        /// 示例：GET /api/admin/monitor/online/login-logs?pageIndex=1&amp;pageSize=10&amp;userName=admin
        /// </summary>
        [HttpGet("login-logs")]
        [PermissionAuthorize(Permissions.System.Monitor.View)]
        public async Task<IActionResult> GetLoginLogs([FromQuery] RecentLoginParameter param)
        {
            var page = await _loginLogService.GetPageAsync(new LoginLogParameter
            {
                PageIndex = param.PageIndex,
                PageSize = param.PageSize,
                UserName = param.UserName,
            });

            // 登录日志表未落位置字段，展示层按 IP 实时解析归属（与在线会话列同一解析器，前端显 --）
            var items = page.Items.Select(x => new
            {
                x.Id,
                x.UserId,
                x.UserName,
                x.LoginType,
                x.IsSuccess,
                x.FailReason,
                x.Ip,
                Location = _onlineUserMonitorService.ResolveLocation(x.Ip),
                x.OperatingSystem,
                x.Browser,
                x.LoginTime,
            }).ToList();

            AttachPaginationHeader(page.TotalCount, page.PageSize, page.PageIndex, page.TotalPages);
            return Ok(items);
        }
    }
}