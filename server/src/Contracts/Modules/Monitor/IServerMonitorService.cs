using Domain.Dtos.Monitor;

namespace Contracts.Modules.Monitor
{
    /// <summary>
    /// 服务器监控服务接口：采集当前进程/容器视角的 CPU / 内存 / 磁盘 / 节点信息
    /// </summary>
    public interface IServerMonitorService
    {
        /// <summary>
        /// 采集服务器监控全量数据（概览 + CPU + 内存 + 磁盘 + 节点）
        /// </summary>
        /// <returns>服务器监控聚合数据</returns>
        Task<ServerMonitorDto> GetServerMonitorAsync();
    }
}