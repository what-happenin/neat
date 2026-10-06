namespace DataAccess.Repositories
{
    /// <summary>
    /// 工作单元：以事务为单位封装对 DbContext 的提交控制。
    /// </summary>
    /// <remarks>
    /// 刻意不暴露 <c>AppDbContext</c>：事务边界由本接口的 Begin/Commit/Rollback 统一保证，
    /// 上层拿到 DbContext 会绕过该语义，故不提供访问入口。
    /// </remarks>
    public interface IUnitOfWork : IDisposable
    {
        // 当前是否已存在活跃事务（用于避免 SQL Server 同一连接下的嵌套事务）
        bool HasActiveTransaction { get; }

        // 显式开启事务
        Task BeginTransactionAsync();

        // 提交事务
        Task CommitAsync();

        // 回滚事务
        Task RollbackAsync();

        // 保存更改（但不一定提交事务，取决于是否开启了 BeginTransaction）
        Task<int> SaveChangesAsync();
    }
}
