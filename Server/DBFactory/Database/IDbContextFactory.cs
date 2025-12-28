using Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace DBFactory.Database
{
    public interface IDbContextFactory
    {
        AppDbContext CreateContext(WriteRoRead writeRoRead);
        
        /// <summary>
        /// 创建指定类型的 DbContext
        /// </summary>
        /// <typeparam name="TContext">Context 类型</typeparam>
        /// <param name="instanceName">实例名称（可选，用于同一 Context 类型对应多个配置实例）</param>
        /// <param name="type">读写类型</param>
        /// <returns></returns>
        TContext Create<TContext>(string? instanceName = null, WriteRoRead type = WriteRoRead.Read) where TContext : DbContext;
    }
}
