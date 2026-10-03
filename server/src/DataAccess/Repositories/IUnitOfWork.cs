using DataAccess.Database;

namespace DataAccess.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        // 获取当前 DbContext (可选，用于高级操作)
        AppDbContext Context { get; }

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
