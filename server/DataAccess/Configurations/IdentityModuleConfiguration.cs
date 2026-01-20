using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;
using Domain.Entities.Manager;
using Domain.Entities.System;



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
                                               IEntityTypeConfiguration<Managers>,
                                               IEntityTypeConfiguration<ManagerMenuModels>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            #region ApplicationUser 配置
            builder.ToTable("User");
            builder.HasMany(e => e.Claims).WithOne(e => e.User).HasForeignKey(uc => uc.UserId).IsRequired();
            builder.HasMany(e => e.Logins).WithOne(e => e.User).HasForeignKey(ul => ul.UserId).IsRequired();
            builder.HasMany(e => e.Tokens).WithOne(e => e.User).HasForeignKey(ut => ut.UserId).IsRequired();
            builder.HasMany(e => e.UserRoles).WithOne(e => e.User).HasForeignKey(ur => ur.UserId).IsRequired();
            #endregion
        }

        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            #region ApplicationRole 配置
            builder.ToTable("Role");
            builder.HasMany(e => e.UserRoles).WithOne(e => e.Role).HasForeignKey(ur => ur.RoleId).IsRequired();
            builder.HasMany(e => e.RoleClaims).WithOne(e => e.Role).HasForeignKey(rc => rc.RoleId).IsRequired();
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

        public void Configure(EntityTypeBuilder<ManagerMenuModels> builder)
        {
            #region ManagerMenuModels 配置
            builder.ToTable("ManagerMenuModel");
            #endregion
        }
    }
}