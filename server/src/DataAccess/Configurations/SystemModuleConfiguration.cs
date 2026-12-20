using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class SystemModuleConfiguration : IEntityTypeConfiguration<SystemConfig>,
                                             IEntityTypeConfiguration<Areas>,
                                             IEntityTypeConfiguration<UserOrg>,
                                             IEntityTypeConfiguration<Job>,
                                             IEntityTypeConfiguration<JobItem>,
                                            IEntityTypeConfiguration<FileAsset>,
                                            IEntityTypeConfiguration<OpenApiClient>,
                                            IEntityTypeConfiguration<LoginLog>,
                                            IEntityTypeConfiguration<CodeGenConfig>,
                                            IEntityTypeConfiguration<SysRecurringJob>
    {
        public void Configure(EntityTypeBuilder<SystemConfig> builder)
        {
            #region Config 配置
            builder.ToTable("Config");
            #endregion
        }

        public void Configure(EntityTypeBuilder<SysRecurringJob> builder)
        {
            #region SysRecurringJob 配置
            builder.ToTable("SysRecurringJob");

            // JobId 唯一：每个周期任务仅一条配置（DB 优先的唯一事实源）
            builder.HasIndex(x => x.JobId)
                .IsUnique()
                .HasDatabaseName("IX_SysRecurringJob_JobId");
            #endregion
        }

        public void Configure(EntityTypeBuilder<CodeGenConfig> builder)
        {
            #region CodeGenConfig 配置
            builder.ToTable("CodeGenConfig");

            // 实体名唯一：每实体仅保留一条配置（upsert 键）
            builder.HasIndex(x => x.EntityName)
                .IsUnique()
                .HasDatabaseName("IX_CodeGenConfig_EntityName");
            #endregion
        }

        public void Configure(EntityTypeBuilder<OpenApiClient> builder)
        {
            // Attribute configuration is sufficient for OpenApiClient (Table, Index, etc.)
            // Just need to ensure it's part of the model if explicit config is needed.
        }

        public void Configure(EntityTypeBuilder<Areas> builder)
        {
            #region Areas 配置
            builder.ToTable("Area");
            #endregion
        }


        public void Configure(EntityTypeBuilder<UserOrg> builder)
        {
            #region UserOrg 配置
            builder.ToTable("UserOrg");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Job> builder)
        {
            #region Jobs 配置
            builder.ToTable("Job");
            #endregion
        }

        public void Configure(EntityTypeBuilder<JobItem> builder)
        {
            #region JobItems 配置
            builder.ToTable("JobItem");
            #endregion
        }

        public void Configure(EntityTypeBuilder<FileAsset> builder)
        {
            #region FileAssets 配置
            builder.ToTable("FileAsset");
            #endregion
        }

        public void Configure(EntityTypeBuilder<LoginLog> builder)
        {
            #region LoginLog 配置
            builder.ToTable("LoginLog");
            #endregion
        }
    }
}
