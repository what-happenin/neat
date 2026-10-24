using Core.Enums;

namespace Core.Infrastructure.Security.DataScope
{
    /// <summary>
    /// 后台/非请求态下的“数据权限上下文”Ambient 访问器。
    /// 使用 AsyncLocal 承载当前执行链路的用户/权限/绕过过滤标记，
    /// 供 DbContextFactory 在无 HttpContext 时注入到 AppDbContext，使全局查询过滤器参数化生效。
    /// </summary>
    public sealed class DataScopeContext
    {
        /// <summary>
        /// 当前用户 Id（可空；后台作业一般不需要具体用户）
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// 当前用户名（用于审计友好显示）
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 用户角色名集合（如：Admin、SuperAdmin 等）
        /// </summary>
        public List<string>? Roles { get; set; }

        /// <summary>
        /// 角色 Claims（可选，type:value 文本列表）
        /// </summary>
        public List<string>? RoleClaims { get; set; }

        /// <summary>
        /// 是否超级管理员（超级管理员不应用数据范围过滤）
        /// </summary>
        public bool IsSuperAdmin { get; set; }

        /// <summary>
        /// 组织 Id（预留，当前未启用）
        /// </summary>
        public long? OrgId { get; set; }

        /// <summary>
        /// 允许访问的组织ID列表
        /// </summary>
        public List<long> AllowedOrgIds { get; set; } = new();

        /// <summary>
        /// 数据权限范围模式
        /// </summary>
        public DataScopeMode ScopeMode { get; set; } = DataScopeMode.Self;

        /// <summary>
        /// 是否集中绕过全局查询过滤器（后台作业可开启）
        /// </summary>
        public bool BypassQueryFilters { get; set; }
    }

    public interface IDataScopeContextAccessor
    {
        /// <summary>
        /// 获取当前 Ambient 数据权限上下文
        /// </summary>
        DataScopeContext? Current { get; }

        /// <summary>
        /// 进入一个新的 Ambient 数据权限作用域（Dispose 后恢复先前上下文）
        /// </summary>
        IDisposable Use(DataScopeContext ctx);
    }

    public sealed class DataScopeContextAccessor : IDataScopeContextAccessor
    {
        private static readonly AsyncLocal<DataScopeContext?> Ambient = new();

        public DataScopeContext? Current => Ambient.Value;

        public IDisposable Use(DataScopeContext ctx)
        {
            var prev = Ambient.Value;
            Ambient.Value = ctx;
            return new PopOnDispose(() => Ambient.Value = prev);
        }

        private sealed class PopOnDispose : IDisposable
        {
            private readonly Action _pop;
            public PopOnDispose(Action pop)
            {
                _pop = pop;
            }

            public void Dispose()
            {
                _pop();
            }
        }
    }
}

