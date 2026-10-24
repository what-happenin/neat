using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using DataAccess.Database;
using Core.Infrastructure.Id;

namespace DataAccess.Interceptors
{
    public class AuditInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            ApplyAudit(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            ApplyAudit(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private static void ApplyAudit(DbContext? context)
        {
            if (context is not AppDbContext dbContext)
            {
                return;
            }

            var now = DateTime.Now;
            var entries = dbContext.ChangeTracker.Entries().Where(static e =>
                e.State is EntityState.Added or EntityState.Modified);

            var currentUserId = dbContext.CurrentUserId;
            var currentUserName = dbContext.CurrentUserName;

            foreach (var entry in entries)
            {
                var entity = entry.Entity;

                // 1) 统一审计字段（IAuditableEntity）
                if (entity is IAuditableEntity aud)
                {
                    if (entry.State == EntityState.Added)
                    {
                        // 创建时间/人（若为空则填充）
                        if (aud.CreatedTime == default)
                        {
                            aud.CreatedTime = now;
                        }
                        // 尽力填充 CreatedBy（如无法获得用户名，可用 uid:xx 兜底或保持 null）
                        if (string.IsNullOrWhiteSpace(aud.CreatedBy))
                        {
                            aud.CreatedBy = !string.IsNullOrWhiteSpace(currentUserName) ? currentUserName : (currentUserId > 0 ? $"uid:{currentUserId}" : aud.CreatedBy);
                        }

                        // 新增时也同步设置修改时间
                        aud.ModifiedTime = now;
                        if (string.IsNullOrWhiteSpace(aud.ModifiedBy))
                        {
                            aud.ModifiedBy = !string.IsNullOrWhiteSpace(currentUserName) ? currentUserName : (currentUserId > 0 ? $"uid:{currentUserId}" : aud.ModifiedBy);
                        }
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        aud.ModifiedTime = now;
                        if (currentUserId > 0)
                        {
                            aud.ModifiedBy = $"uid:{currentUserId}";
                        }
                        else if (!string.IsNullOrWhiteSpace(currentUserName))
                        {
                            aud.ModifiedBy = currentUserName;
                        }
                    }
                }

                // 2) 数据范围归属（IDataScoped）
                if (entity is IDataScoped scoped && entry.State == EntityState.Added)
                {
                    // 当 CreateId 尚未正确赋值时，自动按当前上下文用户填充
                    // 注意：允许业务层显式指定 CreateId (如：管理员代建账号场景)，此时 CreateId > 0，跳过自动填充
                    if (scoped.CreateId <= 0 && currentUserId > 0)
                    {
                        scoped.CreateId = currentUserId;
                    }

                    // 当 OrgId 尚未正确赋值时，自动按当前上下文组织填充
                    if (!scoped.OrgId.HasValue && dbContext.CurrentOrgId.HasValue)
                    {
                        scoped.OrgId = dbContext.CurrentOrgId.Value;
                    }
                }

                // 3) 业务雪花ID（IBusinessSnowflakeId）
                if (entity is IBusinessSnowflakeId snow && entry.State == EntityState.Added)
                {
                    if (snow.SnowId <= 0)
                    {
                        snow.SnowId = Snowflake.Next();
                    }
                }
            }
        }
    }
}
