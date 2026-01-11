using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DBFactory.Database;
using Microsoft.EntityFrameworkCore;
using Model.Abstractions.Entities;
using Model.Entities;

namespace DBFactory.Seeders
{
    public static class SeedHelper
    {
        public const int SeedUserId = 1;
        public const string SeedUserName = "system_seed";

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
                    snowflakeEntity.SnowId = Common.Infrastructure.Id.Snowflake.Next();
                }
            }

            return entity;
        }

        public static async Task InsertWithIdentityAsync<T>(AppDbContext context, IEnumerable<T> entities) where T : class
        {
            if (entities == null || !entities.Any()) return;

            var entityType = context.Model.FindEntityType(typeof(T));
            var tableName = entityType?.GetTableName();
            var schema = entityType?.GetSchema() ?? "dbo";
            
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

            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await context.Database.BeginTransactionAsync();
                try
                {
                    if (hasIdentity && !string.IsNullOrEmpty(tableName))
                    {
#pragma warning disable EF1002
                        await context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{schema}].[{tableName}] ON");
#pragma warning restore EF1002
                    }

                    // Apply default fields
                    foreach (var entity in entities)
                    {
                        Create(entity);
                    }

                    await context.Set<T>().AddRangeAsync(entities);
                    await context.SaveChangesAsync();

                    if (hasIdentity && !string.IsNullOrEmpty(tableName))
                    {
#pragma warning disable EF1002
                        await context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{schema}].[{tableName}] OFF");
#pragma warning restore EF1002
                    }
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }
    }
}
