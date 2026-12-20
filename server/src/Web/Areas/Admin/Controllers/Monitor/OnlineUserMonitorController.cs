using Contracts;
using Contracts.Foundation.Security;
using Contracts.Modules.Monitor;
using Contracts.Modules.System;
using Core.Constants;
using Core.Constants.Security;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Geo;
using Domain.Dtos.Auth;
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
        IAuthSessionService authSessionService,
        ICacheService cacheService,
        ITextProvider textProvider) : AdminControllerBase(textProvider)
    {
        private readonly IOnlineUserMonitorService _onlineUserMonitorService = onlineUserMonitorService;
        private readonly ILoginLogService _loginLogService = loginLogService;
        private readonly IAuthSessionService _authSessionService = authSessionService;
        private readonly ICacheService _cacheService = cacheService;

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

        /// <summary>
        /// 注入测试会话数据（仅开发调试用）：向会话缓存写入一批分布在国内各省/海外的在线会话，
        /// 便于在线用户监控页的中国/全球地图观察分布效果。生产环境请勿调用。
        /// 示例：GET /api/admin/monitor/online/seed-test —— 默认 seed（写 200 条并返回可定位分布）
        ///       GET /api/admin/monitor/online/seed-test?mode=clear —— 清空全部测试会话
        ///       GET /api/admin/monitor/online/seed-test?mode=stats —— 仅统计当前会话数
        /// </summary>
        [HttpGet("seed-test")]
        [PermissionAuthorize(Permissions.System.Monitor.View)]
        public async Task<IActionResult> SeedTestData([FromQuery] string mode = "seed")
        {
            if (mode == "clear")
            {
                await _cacheService.RemovePatternAsync(AuthCacheKeys.SessionsPrefix);
                return Ok(new { mode = "clear", cleared = true });
            }

            if (mode == "stats")
            {
                var sessions = await _authSessionService.GetAllSessionsAsync();
                return Ok(new { mode = "stats", total = sessions.Count });
            }

            var rows = BuildTestSessions(200);
            foreach (var group in rows.GroupBy(x => x.UserId))
            {
                await _cacheService.SetAsync(
                    AuthCacheKeys.Sessions(group.Key),
                    group.ToDictionary(x => x.SessionId, x => x),
                    TimeSpan.FromHours(4));
            }

            var locatedSummary = rows
                .GroupBy(x => IpRegionLookup.Resolve(x.Ip)?.Country is { Length: > 0 } c ? c : "未知")
                .OrderByDescending(g => g.Count())
                .ToDictionary(g => g.Key, g => g.Count());

            return Ok(new { mode = "seed", written = rows.Count, locatedSummary });
        }

        /// <summary>
        /// 生成测试会话（IP 分布在 20 个国内省市基址 + 12 个海外节点，基址末段偏移扩展出多个 IP；
        /// 基址均为真实公共 DNS/运营商段，保证 ip2region 可按省市/国家解析）
        /// </summary>
        private static List<AuthSessionDto> BuildTestSessions(int count)
        {
            // 国内省市基址（20 个）：各省知名公共 DNS / 运营商段
            string[] cnBases =
            [
                "180.76.76.76", // 北京
                "202.96.209.133", // 上海
                "119.29.29.29", // 广东深圳
                "223.5.5.5", // 浙江杭州
                "114.114.114.114", // 江苏南京
                "61.139.2.69", // 四川成都
                "202.103.44.150", // 湖北武汉
                "202.102.152.3", // 山东济南
                "202.102.224.68", // 河南郑州
                "218.30.64.58", // 陕西西安
                "202.96.64.68", // 辽宁沈阳
                "202.101.98.54", // 福建福州
                "202.99.96.68", // 河北石家庄
                "202.103.96.68", // 湖南长沙
                "61.128.192.4", // 重庆
                "202.102.192.68", // 安徽合肥
                "202.98.96.68", // 云南昆明
                "202.113.16.10", // 天津
                "202.99.192.66", // 山西太原
                "202.97.224.68", // 黑龙江哈尔滨
            ];
            // 海外节点基址（仅保留经 ip2region 实测可解析的国家；公共 DNS 多为 anycast，未测通的国家会解析为"未知"）
            string[] globalBases =
            [
                // 美国（实测解析为 "United States"）
                "8.8.8.8", "1.1.1.1", "8.8.4.4", "9.9.9.9",
                "75.75.75.75", "208.67.222.222", "149.112.112.112",
                // 澳大利亚（实测解析为 "Australia"）
                "4.2.2.1", "4.2.2.2",
            ];

            var ips = new List<string>();
            foreach (var ip in cnBases)
            {
                for (var n = 1; n <= 9 && ips.Count < count; n++)
                    ips.Add($"{ip[..ip.LastIndexOf('.')]}.{n}");
            }
            foreach (var ip in globalBases)
            {
                for (var n = 1; n <= 3 && ips.Count < count; n++)
                    ips.Add($"{ip[..ip.LastIndexOf('.')]}.{n}");
            }

            var names = new[] { "张伟", "王芳", "李娜", "刘洋", "陈静", "杨帆", "赵磊", "黄敏", "周涛", "吴倩", "徐强", "孙丽" };
            string[] userAgents =
            [
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0.0.0 Safari/537.36",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/125.0.0.0 Safari/537.36 Edg/125.0.0.0",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:128.0) Gecko/20100101 Firefox/128.0",
                "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.5 Safari/605.1.15",
                "Mozilla/5.0 (Linux; Android 14; Pixel 8) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0.0.0 Mobile Safari/537.36",
                "Mozilla/5.0 (iPhone; CPU iPhone OS 17_5 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.5 Mobile/15E148 Safari/604.1",
            ];

            var now = DateTime.Now;
            var rows = new List<AuthSessionDto>(count);
            for (var i = 0; i < count && i < ips.Count; i++)
            {
                var login = now.AddMinutes(-(i * 3 + 1));
                rows.Add(new AuthSessionDto
                {
                    SessionId = Guid.NewGuid().ToString("N"),
                    UserId = 90_001 + i,
                    UserName = $"访问者{i + 1:0000}",
                    RealName = names[i % names.Length],
                    Ip = ips[i],
                    UserAgent = userAgents[i % userAgents.Length],
                    LoginTime = login,
                    // 过期时间统一落在 4 小时后：登录时间错开只影响展示排序，确保 200 条全部存活
                    ExpiredTime = now.AddHours(4),
                });
            }

            return rows;
        }
    }
}