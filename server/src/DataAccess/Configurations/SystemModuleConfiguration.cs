using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class SystemModuleConfiguration : IEntityTypeConfiguration<SysConfig>,
                                             IEntityTypeConfiguration<Areas>,
                                             #region (Site)
                                             IEntityTypeConfiguration<SiteMenus>,
                                             IEntityTypeConfiguration<Sites>,
                                             IEntityTypeConfiguration<SiteChannels>,
                                             IEntityTypeConfiguration<SiteChannelFields>,
                                             IEntityTypeConfiguration<SiteDomains>,
                                             IEntityTypeConfiguration<SitePayments>,
                                             #endregion
                                             IEntityTypeConfiguration<Payments>,
                                             IEntityTypeConfiguration<SysUserOrg>,
                                             IEntityTypeConfiguration<RolePermission>,
                                             IEntityTypeConfiguration<Job>,
                                             IEntityTypeConfiguration<JobItem>,
                                            IEntityTypeConfiguration<FileAsset>,
                                            IEntityTypeConfiguration<SysApp>
    {
        public void Configure(EntityTypeBuilder<SysConfig> builder)
        {
            #region SysConfig 配置
            builder.ToTable("Config");
            #endregion
        }

        public void Configure(EntityTypeBuilder<SysApp> builder)
        {
            // Attribute configuration is sufficient for SysApp (Table, Index, etc.)
            // Just need to ensure it's part of the model if explicit config is needed.
        }

        public void Configure(EntityTypeBuilder<Areas> builder)
        {
            #region Areas 配置
            builder.ToTable("Area");
            #endregion
        }

        #region (Site)
        public void Configure(EntityTypeBuilder<SiteMenus> builder)
        {
            builder.ToTable("SiteMenus");
        }

        public void Configure(EntityTypeBuilder<Sites> builder)
        {
            builder.ToTable("Site");
        }

        public void Configure(EntityTypeBuilder<SiteChannels> builder)
        {
            builder.ToTable("Channel");
        }

        public void Configure(EntityTypeBuilder<SiteChannelFields> builder)
        {
            builder.ToTable("SiteChannelField");
        }

        public void Configure(EntityTypeBuilder<SiteDomains> builder)
        {
            builder.ToTable("SiteDomain");
        }

        public void Configure(EntityTypeBuilder<SitePayments> builder)
        {
            builder.ToTable("SitePayment");
        }
        #endregion

        public void Configure(EntityTypeBuilder<Payments> builder)
        {
            #region Payments 配置
            builder.ToTable("Payment");
            #endregion
        }

        public void Configure(EntityTypeBuilder<SysUserOrg> builder)
        {
            #region SysUserOrg 配置
            builder.ToTable("SysUserOrg");
            #endregion
        }

        public void Configure(EntityTypeBuilder<RolePermission> builder)
        {
            #region RolePermission 配置
            builder.ToTable("RolePermission");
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
    }
}
