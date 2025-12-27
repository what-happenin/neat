using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities;

namespace DBFactory.Configurations
{
    public class MemberModuleConfiguration : IEntityTypeConfiguration<Members>,
                                             IEntityTypeConfiguration<MemberGroups>
    {
        public void Configure(EntityTypeBuilder<Members> builder)
        {
            #region Members 配置
            builder.ToTable("Members");
            #endregion
        }

        public void Configure(EntityTypeBuilder<MemberGroups> builder)
        {
            #region MemberGroups 配置
            builder.ToTable("MemberGroups");
            #endregion
        }
    }
}
