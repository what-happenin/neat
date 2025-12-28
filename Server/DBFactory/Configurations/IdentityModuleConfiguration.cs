using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities;

namespace DBFactory.Configurations
{
    public class IdentityModuleConfiguration : IEntityTypeConfiguration<ApplicationUser>,
                                               IEntityTypeConfiguration<ApplicationRole>,
                                               IEntityTypeConfiguration<ApplicationUserLogin>,
                                               IEntityTypeConfiguration<ApplicationUserClaim>,
                                               IEntityTypeConfiguration<ApplicationUserRole>,
                                               IEntityTypeConfiguration<ApplicationRoleClaim>,
                                               IEntityTypeConfiguration<ApplicationUserToken>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            #region ApplicationUser 配置
            builder.ToTable("User", "system");
            builder.HasMany(e => e.Claims).WithOne(e => e.User).HasForeignKey(uc => uc.UserId).IsRequired();
            builder.HasMany(e => e.Logins).WithOne(e => e.User).HasForeignKey(ul => ul.UserId).IsRequired();
            builder.HasMany(e => e.Tokens).WithOne(e => e.User).HasForeignKey(ut => ut.UserId).IsRequired();
            builder.HasMany(e => e.UserRoles).WithOne(e => e.User).HasForeignKey(ur => ur.UserId).IsRequired();
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            #region ApplicationRole 配置
            builder.ToTable("Role", "system");
            builder.HasMany(e => e.UserRoles).WithOne(e => e.Role).HasForeignKey(ur => ur.RoleId).IsRequired();
            builder.HasMany(e => e.RoleClaims).WithOne(e => e.Role).HasForeignKey(rc => rc.RoleId).IsRequired();
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationUserLogin> builder)
        {
            #region ApplicationUserLogin 配置
            builder.ToTable("UserLogin", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationUserClaim> builder)
        {
            #region ApplicationUserClaim 配置
            builder.ToTable("UserClaim", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationUserRole> builder)
        {
            #region ApplicationUserRole 配置
            builder.ToTable("UserRole", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationRoleClaim> builder)
        {
            #region ApplicationRoleClaim 配置
            builder.ToTable("RoleClaim", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationUserToken> builder)
        {
            #region ApplicationUserToken 配置
            builder.ToTable("UserToken", "system");
            #endregion
        }
    }
}
