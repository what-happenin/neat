using DataAccess.Database;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Seeders
{
    public static class SeedHelper
    {
        public const int SeedUserId = 1;
        public const string SeedUserName = "system_seed";

        /// <summary>
        /// 创建并填充审计字段
        /// </summary>
        public static T Create<T>(T entity) where T : class
        {
            if (entity is AuditableEntity auditable)
            {
                auditable.CreateId = SeedUserId;
                auditable.CreatedBy = SeedUserName;
                auditable.CreatedTime = DateTime.UtcNow;
                // auditable.IsDeleted = false;
            }

            if (entity is IBusinessSnowflakeId snowflakeEntity)
            {
                if (snowflakeEntity.SnowId == 0)
                {
                    snowflakeEntity.SnowId = Core.Infrastructure.Id.Snowflake.Next();
                }
            }

            return entity;
        }

        /// <summary>
        /// 插入单个实体（走数据库自增主键，不开启 IDENTITY_INSERT）。
        /// 用于无需固定主键、避免与既有库 Id 冲突的少量场景（如演示账号）。
        /// </summary>
        /// <typeparam name="T">实体类型</typeparam>
        /// <param name="context">数据库上下文</param>
        /// <param name="entity">实体（Id 保持默认值 0 由数据库生成）</param>
        /// <returns>已入库实体（Id 已回填）</returns>
        public static async Task<T> CreateAsync<T>(AppDbContext context, T entity) where T : class
        {
            Create(entity);
            await context.Set<T>().AddAsync(entity);
            await context.SaveChangesAsync();
            return entity;
        }

        /// <summary>
        /// 批量插入实体（支持显式设置自增主键，走 IDENTITY_INSERT）。
        /// 用于基线数据等需要固定主键的播种场景。
        /// </summary>
        /// <typeparam name="T">实体类型</typeparam>
        /// <param name="context">数据库上下文</param>
        /// <param name="entities">要插入的实体集合（含显式 Id）</param>
        /// <returns></returns>
        public static async Task InsertWithIdentityAsync<T>(AppDbContext context, IEnumerable<T> entities) where T : class
        {
            if (entities == null || !entities.Any())
            {
                return;
            }

            // 获取实体对应的元数据（表名、Schema、主键信息）
            var entityType = context.Model.FindEntityType(typeof(T));
            var tableName = entityType?.GetTableName();
            var schema = entityType?.GetSchema() ?? "dbo";

            // 检查是否存在自增主键 (ValueGenerated.OnAdd 且类型为 int/long)
            bool hasIdentity = false;
            var pk = entityType?.FindPrimaryKey();
            if (pk != null && pk.Properties.Count == 1)
            {
                var pkProp = pk.Properties[0];
                if (pkProp.ValueGenerated == Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.OnAdd &&
                    (pkProp.ClrType == typeof(int) || pkProp.ClrType == typeof(long)))
                {
                    hasIdentity = true;
                }
            }

            // 使用执行策略（如重试机制）确保事务稳健性
            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                // 开启事务
                using var transaction = await context.Database.BeginTransactionAsync();
                try
                {
                    // 如果存在自增列，则需开启 IDENTITY_INSERT 允许插入显式ID
                    if (hasIdentity && !string.IsNullOrEmpty(tableName))
                    {
#pragma warning disable EF1002
                        await context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{schema}].[{tableName}] ON");
#pragma warning restore EF1002
                    }

                    // 预处理每个实体：填充审计字段 (CreateBy, CreateTime 等)
                    foreach (var entity in entities)
                    {
                        Create(entity);
                    }

                    // 批量添加到上下文并保存
                    await context.Set<T>().AddRangeAsync(entities);
                    await context.SaveChangesAsync();

                    // 关闭 IDENTITY_INSERT，恢复自增行为
                    if (hasIdentity && !string.IsNullOrEmpty(tableName))
                    {
#pragma warning disable EF1002
                        await context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{schema}].[{tableName}] OFF");
#pragma warning restore EF1002
                    }
                    // 提交事务
                    await transaction.CommitAsync();
                }
                catch
                {
                    // 发生异常回滚事务
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }
    }
}
