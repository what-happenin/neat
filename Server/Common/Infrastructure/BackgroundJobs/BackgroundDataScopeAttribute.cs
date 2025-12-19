using System;

namespace Common.Infrastructure.BackgroundJobs
{
    /// <summary>
    /// 作业级数据权限特性：用于声明后台作业在执行期间是否绕过行级过滤。
    /// 默认不绕过（Bypass = false），即按照发起任务的用户（Job.CreateId）进行数据权限过滤。
    /// 若个别任务需要全局读取/写入（与用户无关），可将 Bypass 设置为 true。
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public sealed class BackgroundDataScopeAttribute : Attribute
    {
        /// <summary>
        /// 是否绕过 AppDbContext 的全局查询过滤器（行级权限）。
        /// </summary>
        public bool Bypass { get; set; } = false;
    }
}

