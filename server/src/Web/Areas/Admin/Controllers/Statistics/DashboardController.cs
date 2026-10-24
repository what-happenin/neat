using Contracts.Modules.Statistics;
using Core.Constants;
using Domain.Dtos.Statistics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.Admin.Controllers.Statistics
{
    /// <summary>
    /// 首页统计控制器：Dashboard 各卡片/图表的真实统计数据来源
    /// </summary>
    [Area("Admin")]
    [ApiController]
    [Route("api/admin/statistics/dashboard")]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize]
    public class DashboardController(IDashboardService dashboardService) : ControllerBase
    {
        private readonly IDashboardService _dashboardService = dashboardService;

        /// <summary>
        /// 顶部统计卡（今日活跃登录/用户总数/组织数量/近 7 天操作数）
        /// </summary>
        /// <returns>顶部统计概览</returns>
        [HttpGet("overview")]
        public async Task<ActionResult<DashboardOverviewDto>> GetOverview()
            => Ok(await _dashboardService.GetOverviewAsync());

        /// <summary>
        /// 登录趋势（按日登录次数，days=7/30/365）
        /// </summary>
        /// <param name="days">统计天数，默认 30</param>
        /// <param name="onlySuccess">是否只统计成功登录（默认 false 统计全部）</param>
        [HttpGet("trends")]
        public async Task<ActionResult<List<TrendPointDto>>> GetTrends([FromQuery] int days = DashboardDefaults.DefaultDays, [FromQuery] bool onlySuccess = false)
            => Ok(await _dashboardService.GetTrendsAsync(days, onlySuccess));

        /// <summary>
        /// 浏览器 UA 分布（近 N 天登录日志浏览器家族分类）
        /// </summary>
        /// <param name="days">统计天数，默认 30</param>
        [HttpGet("login-ua")]
        public async Task<ActionResult<List<DistributionItemDto>>> GetLoginUa([FromQuery] int days = DashboardDefaults.DefaultDays)
            => Ok(await _dashboardService.GetLoginUaAsync(days));

        /// <summary>
        /// 系统健康度（近 N 天审计日志 2xx 为正常）
        /// </summary>
        /// <param name="days">统计天数，默认 7</param>
        [HttpGet("health")]
        public async Task<ActionResult<SystemHealthDto>> GetHealth([FromQuery] int days = DashboardDefaults.DefaultHealthDays)
            => Ok(await _dashboardService.GetHealthAsync(days));

        /// <summary>
        /// 运行环境信息（.NET 版本 / 操作系统 / 数据库类型 / 磁盘使用率）
        /// </summary>
        /// <returns>运行环境信息</returns>
        [HttpGet("environment")]
        public async Task<ActionResult<SystemEnvironmentDto>> GetEnvironment()
            => Ok(await _dashboardService.GetEnvironmentAsync());
    }
}
