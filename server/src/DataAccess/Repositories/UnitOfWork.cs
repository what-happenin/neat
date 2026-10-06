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
            // 仅当没有活跃事务时开启
            if (_transaction == null)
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
