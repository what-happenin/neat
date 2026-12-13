using Core.Models;
using Domain.Dtos.Monitor;

namespace Contracts.Modules.Monitor
{
    /// <summary>
    /// 在线用户监控服务接口（管理员视角看的在线会话/最近登录/统计）
    /// </summary>
    /// <remarks>
    /// [L0 监控服务]
    /// 1. 在线与会话相关的类 Redis 会话服务（IAuthSessionService）承载，本服务只做跨用户聚合与展示清洗
    /// 2. 今日统计（登录/独立用户/失败）来自 LoginLog 表当日记录
    /// 3. IP 归属解析（省市区+运营商）走内建静态库，无法解析返回 null（前端显 --）
    /// </remarks>
    public interface IOnlineUserMonitorService
    {
        /// <summary>
        /// 统计卡（当前在线会话/在线用户/今日登录/今日独立用户/今日失败登录）
        /// </summary>
        /// <returns>统计卡数据</returns>
        Task<OnlineMonitorStatsDto> GetStatsAsync();

        /// <summary>
        /// 在线会话分页列表（跨用户聚合，支持 IP / 位置包含筛选）
        /// </summary>
        /// <param name="param">分页 + 筛选参数</param>
        /// <returns>在线会话分页结果（按登录时间倒序）</returns>
        Task<PaginationList<OnlineSessionDto>> GetOnlineSessionsAsync(OnlineSessionParameter param);

        /// <summary>
        /// 强退指定会话（管理员视角，危险操作，需 kick 权限）
        /// 服务端按 <paramref name="sessionId"/> 反查所属用户后吊销，**不信任客户端传入的 userId**（防 IDOR/误踢）。
        /// </summary>
        /// <param name="sessionId">会话标识（令牌 jti）</param>
        /// <returns>是否命中并移除了该会话（未命中视为已离线）</returns>
        Task<bool> KickSessionAsync(string sessionId);

        /// <summary>
        /// IP 分布地图数据（中国省份/全球国家聚合，基于在线会话实时解析，供地图与热门列表渲染）
        /// </summary>
        /// <returns>地图聚合数据（内网/不可定位会话不计入 LocatedSessions）</returns>
        Task<OnlineMonitorMapDto> GetMapDataAsync();

        /// <summary>
        /// IP 归属显示文案（离线 ip2region 库解析；内网「内网」，不可解析返回空字符串）
        /// </summary>
        /// <param name="ip">原始 IP</param>
        /// <returns>归属文案（如「福建省 福州市 中国电信」），无法解析返回空字符串</returns>
        string ResolveLocation(string? ip);
    }
}