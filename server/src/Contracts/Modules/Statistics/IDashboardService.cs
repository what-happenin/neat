using Domain.Dtos.Statistics;

namespace Contracts.Modules.Statistics
{
    /// <summary>
    /// 首页统计服务接口：提供 Dashboard 各卡片/图表的真实统计数据
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>
        /// 顶部统计卡：今日活跃登录数 / 用户总数 / 组织数量 / 近 7 天操作数
        /// </summary>
        /// <returns>顶部统计概览</returns>
        Task<DashboardOverviewDto> GetOverviewAsync();

        /// <summary>
        /// 登录趋势：按日统计登录次数（缺省天数自动补 0）
        /// </summary>
        /// <param name="days">统计天数（7/30/365，非法值回落 30）</param>
        /// <param name="onlySuccess">是否只统计成功登录（默认 false 统计全部）</param>
        /// <returns>趋势点列表（升序）</returns>
        Task<List<TrendPointDto>> GetTrendsAsync(int days, bool onlySuccess = false);

        /// <summary>
        /// 浏览器 UA 分布：近 N 天登录日志按浏览器家族分类
        /// </summary>
        /// <param name="days">统计天数（非法值回落 30）</param>
        /// <returns>分布列表（数量倒序，Top5 + 其他）</returns>
        Task<List<DistributionItemDto>> GetLoginUaAsync(int days);

        /// <summary>
        /// 系统健康度：近 N 天审计日志中 2xx 为正常、其余为异常
        /// </summary>
        /// <param name="days">统计天数（非法值回落 30）</param>
        /// <returns>正常/异常计数</returns>
        Task<SystemHealthDto> GetHealthAsync(int days);

        /// <summary>
        /// 运行环境信息：.NET 版本 / 操作系统 / 数据库类型 / 磁盘使用率
        /// </summary>
        /// <returns>运行环境信息</returns>
        Task<SystemEnvironmentDto> GetEnvironmentAsync();
    }
}