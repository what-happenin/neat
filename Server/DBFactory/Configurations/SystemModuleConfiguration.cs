using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities;

namespace DBFactory.Configurations
{
    public class SystemModuleConfiguration : IEntityTypeConfiguration<SysConfig>,
                                             IEntityTypeConfiguration<Sites>,
                                             IEntityTypeConfiguration<SiteChannels>,
                                             IEntityTypeConfiguration<SiteMenus>,
                                             IEntityTypeConfiguration<Payments>,
                                             IEntityTypeConfiguration<Areas>
    {
        public void Configure(EntityTypeBuilder<SysConfig> builder)
        {
            #region SysConfig 配置
            builder.ToTable("SysConfigs");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Sites> builder)
        {
            #region Sites 配置
            builder.ToTable("Sites");
            #endregion
        }

        public void Configure(EntityTypeBuilder<SiteChannels> builder)
        {
            #region SiteChannels 配置
            builder.ToTable("SiteChannels");
            #endregion
        }

        public void Configure(EntityTypeBuilder<SiteMenus> builder)
        {
            #region SiteMenus 配置
            builder.ToTable("SiteMenus");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Payments> builder)
        {
            #region Payments 配置
            builder.ToTable("Payments");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Areas> builder)
        {
            #region Areas 配置
            builder.ToTable("Areas");
            #endregion
        }
    }
}
