using DataAccess.Database;
using Microsoft.EntityFrameworkCore.Storage;

namespace DataAccess.Repositories
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        private IDbContextTransaction? _transaction;

        public bool HasActiveTransaction => context.Database.CurrentTransaction != null;

        public async Task BeginTransactionAsync()
        {
            // 仅当没有活跃事务时开启（同时兼容外层事务：集成测试经 UseTransaction 挂到
            // DbContext 上的测试事务、或调用方已自建的事务都不再嵌套开启——
            // SQL Server 同一连接不支持嵌套事务，否则会抛 "connection is already in a transaction"）
            if (_transaction == null && context.Database.CurrentTransaction == null)
            {
                _transaction = await context.Database.BeginTransactionAsync();
            }
        }

        public async Task CommitAsync()
        {
            try
            {
                await context.SaveChangesAsync(); // 确保内存变更已刷入数据库
                if (_transaction != null)
                {
                    await _transaction.CommitAsync();
                }
            }
            catch
            {
                await RollbackAsync();
                throw;
            }
            finally
            {
                DisposeTransaction();
            }
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                DisposeTransaction();
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }

        public void Dispose()
        {
            DisposeTransaction();
            // Context 生命周期由 DI 管理 (Scoped)，此处无需 Dispose Context
            GC.SuppressFinalize(this);
        }

        private void DisposeTransaction()
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }
}
