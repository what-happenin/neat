using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;



namespace DataAccess.Configurations
{
    public class IdentityModuleConfiguration : IEntityTypeConfiguration<ApplicationUser>,
                                               IEntityTypeConfiguration<ApplicationRole>,
                                               IEntityTypeConfiguration<ApplicationUserLogin>,
                                               IEntityTypeConfiguration<ApplicationUserClaim>,
                                               IEntityTypeConfiguration<ApplicationUserRole>,
                                               IEntityTypeConfiguration<ApplicationRoleClaim>,
                                               IEntityTypeConfiguration<ApplicationUserToken>,
                                               IEntityTypeConfiguration<ManagerMenus>,
                                               IEntityTypeConfiguration<ManagerLogs>,
                                               IEntityTypeConfiguration<Managers>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            #region ApplicationUser 配置
            builder.ToTable("User");
            builder.HasMany(static e => e.Claims).WithOne(static e => e.User).HasForeignKey(static uc => uc.UserId).IsRequired();
            builder.HasMany(static e => e.Logins).WithOne(static e => e.User).HasForeignKey(static ul => ul.UserId).IsRequired();
            builder.HasMany(static e => e.Tokens).WithOne(static e => e.User).HasForeignKey(static ut => ut.UserId).IsRequired();
            builder.HasMany(static e => e.UserRoles).WithOne(static e => e.User).HasForeignKey(static ur => ur.UserId).IsRequired();
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            #region ApplicationRole 配置
            builder.ToTable("Role");
            builder.HasMany(static e => e.UserRoles).WithOne(static e => e.Role).HasForeignKey(static ur => ur.RoleId).IsRequired();
            builder.HasMany(static e => e.RoleClaims).WithOne(static e => e.Role).HasForeignKey(static rc => rc.RoleId).IsRequired();
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationUserLogin> builder)
        {
            #region ApplicationUserLogin 配置
            builder.ToTable("UserLogin");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationUserClaim> builder)
        {
            #region ApplicationUserClaim 配置
            builder.ToTable("UserClaim");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationUserRole> builder)
        {
            #region ApplicationUserRole 配置
            builder.ToTable("UserRole");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationRoleClaim> builder)
        {
            #region ApplicationRoleClaim 配置
            builder.ToTable("RoleClaim");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationUserToken> builder)
        {
            #region ApplicationUserToken 配置
            builder.ToTable("UserToken");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ManagerMenus> builder)
        {
            #region ManagerMenus 配置
            builder.ToTable("ManagerMenu");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ManagerLogs> builder)
        {
            #region ManagerLogs 配置
            builder.ToTable("ManagerLog");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Managers> builder)
        {
            #region Managers 配置
            builder.ToTable("Manager");
            #endregion
        }


    }
}
