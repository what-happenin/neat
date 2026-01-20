using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;

namespace DataAccess.Configurations
{
    public class MemberModuleConfiguration : IEntityTypeConfiguration<Members>,
                                             IEntityTypeConfiguration<MemberGroups>,
                                             IEntityTypeConfiguration<MemberRecharges>,
                                             IEntityTypeConfiguration<MemberPointRecords>,
                                             IEntityTypeConfiguration<MemberMessages>,
                                             IEntityTypeConfiguration<MemberBalanceRecords>,
                                             IEntityTypeConfiguration<MemberAttachRecords>
    {
        public void Configure(EntityTypeBuilder<Members> builder)
        {
            #region Members 配置
            // builder.ToTable("Member", "member");
            #endregion
        }

        public void Configure(EntityTypeBuilder<MemberGroups> builder)
        {
            #region MemberGroups 配置
            // builder.ToTable("Group", "member");
            #endregion
        }

        public void Configure(EntityTypeBuilder<MemberRecharges> builder)
        {
            #region MemberRecharges 配置
            // builder.ToTable("Recharge", "member");
            #endregion
        }
        public void Configure(EntityTypeBuilder<MemberPointRecords> builder)
        {
            #region MemberPointRecords 配置
            // builder.ToTable("PointRecord", "member");
            #endregion
        }

        public void Configure(EntityTypeBuilder<MemberMessages> builder)
        {
            #region MemberMessages 配置
            // builder.ToTable("Message", "member");
            #endregion
        }

        public void Configure(EntityTypeBuilder<MemberBalanceRecords> builder)
        {
            #region MemberBalanceRecords 配置
            // builder.ToTable("BalanceRecord", "member");
            #endregion
        }

        public void Configure(EntityTypeBuilder<MemberAttachRecords> builder)
        {
            #region MemberAttachRecords 配置
            // builder.ToTable("AttachRecord", "member");
            #endregion
        }

    }
}
