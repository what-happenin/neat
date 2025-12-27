using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities;
using Model.Entities.Manager;

namespace DBFactory.Configurations
{
    public class ManagerModuleConfiguration : IEntityTypeConfiguration<Managers>,
                                              IEntityTypeConfiguration<School>,
                                              IEntityTypeConfiguration<ClassInfo>,
                                              IEntityTypeConfiguration<ManagerClass>,
                                              IEntityTypeConfiguration<ManagerLogs>
    {
        public void Configure(EntityTypeBuilder<Managers> builder)
        {
            #region Managers 配置
            builder.ToTable("Managers");
            #endregion
        }

        public void Configure(EntityTypeBuilder<School> builder)
        {
            #region School 配置
            builder.ToTable("Schools");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ClassInfo> builder)
        {
            #region ClassInfo 配置
            builder.ToTable("ClassInfos");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ManagerClass> builder)
        {
            #region ManagerClass 配置
            builder.ToTable("ManagerClasses");
            #endregion
        }

        public void Configure(EntityTypeBuilder<ManagerLogs> builder)
        {
            #region ManagerLogs 配置
            builder.ToTable("ManagerLogs");
            #endregion
        }
    }
}
