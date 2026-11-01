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

            // 同一平台 + 同一接口类型只能有一份配置（避免新增重复后取到不确定的那一行）
            builder.HasIndex(x => new { x.Provider, x.Type })
                .IsUnique()
                .HasDatabaseName("IX_OAuthProvider_Provider_Type");
            #endregion
        }

        public void Configure(EntityTypeBuilder<OAuthLoginRecords> builder)
        {
            #region OAuthLoginRecords 配置
            builder.ToTable("OAuthLoginRecord");

            // (Provider, OpenId) 唯一：防止并发/重放产生重复绑定
            builder.HasIndex(x => new { x.Provider, x.OpenId })
                .IsUnique()
                .HasDatabaseName("IX_OAuthLoginRecord_Provider_OpenId");
            #endregion
        }
    }
}
