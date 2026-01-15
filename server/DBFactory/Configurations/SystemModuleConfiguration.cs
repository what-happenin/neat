using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities.System;

namespace DBFactory.Configurations
{
    public class SystemModuleConfiguration : IEntityTypeConfiguration<SysConfig>,
                                             IEntityTypeConfiguration<Areas>,
                                             IEntityTypeConfiguration<SiteMenus>,
                                             IEntityTypeConfiguration<Sites>,
                                             IEntityTypeConfiguration<SiteChannels>,
                                             IEntityTypeConfiguration<SiteChannelFields>,
                                             IEntityTypeConfiguration<SiteDomains>,
                                             IEntityTypeConfiguration<SiteOAuthLogins>,
                                             IEntityTypeConfiguration<SiteOAuths>,
                                             IEntityTypeConfiguration<SitePayments>,
                                             IEntityTypeConfiguration<Payments>,
                                             IEntityTypeConfiguration<Job>,
                                             IEntityTypeConfiguration<JobItem>,
                                             IEntityTypeConfiguration<FileAsset>,
                                             IEntityTypeConfiguration<NotifyTemplates>,
                                             IEntityTypeConfiguration<SysApp>
    {
        public void Configure(EntityTypeBuilder<SysConfig> builder)
        {
            #region SysConfig 配置
            builder.ToTable("Config", "system");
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
            builder.ToTable("Area", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<SiteMenus> builder)
        {
            #region SiteMenus 配置
            builder.ToTable("Menu", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Sites> builder)
        {
            #region Sites 配置
            builder.ToTable("Site", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<SiteChannels> builder)
        {
            #region SiteChannels 配置
            builder.ToTable("Channel", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<SiteChannelFields> builder)
        {
            #region SiteChannelFields 配置
            builder.ToTable("SiteChannelField", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<SiteDomains> builder)
        {
            #region SiteDomains 配置
            builder.ToTable("SiteDomain", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<SiteOAuthLogins> builder)
        {
            #region SiteOAuthLogins 配置
            builder.ToTable("SiteOAuthLogin", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<SiteOAuths> builder)
        {
            #region SiteOAuths 配置
            builder.ToTable("SiteOAuth", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<SitePayments> builder)
        {
            #region SitePayments 配置
            builder.ToTable("SitePayment", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Payments> builder)
        {
            #region Payments 配置
            builder.ToTable("Payment", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Job> builder)
        {
            #region Jobs 配置
            builder.ToTable("Job", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<JobItem> builder)
        {
            #region JobItems 配置
            builder.ToTable("JobItem", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<FileAsset> builder)
        {
            #region FileAssets 配置
            builder.ToTable("FileAsset", "system");
            #endregion
        }

        

        public void Configure(EntityTypeBuilder<NotifyTemplates> builder)
        {
            #region NotifyTemplates 配置
            builder.ToTable("NotifyTemplate", "system");
            #endregion
        }
    }
}
