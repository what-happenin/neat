using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    /// <summary>
    /// 第三方开放平台模块配置
    /// </summary>
    public class OAuthModuleConfiguration : IEntityTypeConfiguration<OAuthProviders>,
                                            IEntityTypeConfiguration<OAuthLoginRecords>
    {
        public void Configure(EntityTypeBuilder<OAuthProviders> builder)
        {
            #region OAuthProviders 配置
            builder.ToTable("OAuthProvider");
            #endregion
        }

        public void Configure(EntityTypeBuilder<OAuthLoginRecords> builder)
        {
            #region OAuthLoginRecords 配置
            builder.ToTable("OAuthLoginRecord");
            #endregion
        }
    }
}
