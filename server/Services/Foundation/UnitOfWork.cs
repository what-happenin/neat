using DataAccess.Database;
using Microsoft.EntityFrameworkCore.Storage;
using Contracts.Foundation;

namespace Services.Foundation
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        private readonly AppDbContext _context = context;
        private IDbContextTransaction? _transaction;

        public AppDbContext Context => _context;

        public async Task BeginTransactionAsync()
        {
            // 仅当没有活跃事务时开启
            if (_transaction == null) 
            {
                _transaction = await _context.Database.BeginTransactionAsync();
            }
        }

        public async Task CommitAsync()
        {
            try
            {
                await _context.SaveChangesAsync(); // 确保内存变更已刷入数据库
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
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            DisposeTransaction();
            // Context 生命周期由 DI 管理 (Scoped)，此处无需 Dispose Context
            GC.SuppressFinalize(this);
        }

        private void DisposeTransaction()
        {
            if (_transaction != null)
            {
                _transaction.Dispose();
                _transaction = null;
            }
        }
    }
}
