using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities.Manager;

namespace DBFactory.Configurations
{
    public class ManagerModuleConfiguration : IEntityTypeConfiguration<Managers>,
                                              IEntityTypeConfiguration<School>,
                                              IEntityTypeConfiguration<ClassInfo>,
                                              IEntityTypeConfiguration<ManagerClass>,
                                              IEntityTypeConfiguration<ManagerLogs>,
                                              IEntityTypeConfiguration<ManagerMenuModels>,
                                              IEntityTypeConfiguration<ManagerMenus>
    {
        public void Configure(EntityTypeBuilder<Managers> builder)
        {
            #region Managers 配置
            builder.ToTable("Manager", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<School> builder)
        {
            #region School 配置
            builder.ToTable("School", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ClassInfo> builder)
        {
            #region ClassInfo 配置
            builder.ToTable("ClassInfo", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ManagerClass> builder)
        {
            #region ManagerClass 配置
            builder.ToTable("ManagerClass", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ManagerLogs> builder)
        {
            #region ManagerLogs 配置
            builder.ToTable("ManagerLog", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ManagerMenuModels> builder)
        {
            #region ManagerMenuModels 配置
            builder.ToTable("ManagerMenuModel", "system");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ManagerMenus> builder)
        {
            #region ManagerMenus 配置
            builder.ToTable("ManagerMenu", "system");

            // Index for ParentId
            builder.HasIndex(x => x.ParentId);
            #endregion
        }
    }
}
