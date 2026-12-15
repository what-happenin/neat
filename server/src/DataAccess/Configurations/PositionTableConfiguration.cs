using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Identity;

namespace DataAccess.Configurations
{
    /// <summary>
    /// 岗位表 EF 表配置。
    /// 注册方式：在 {Module}ModuleConfiguration 中增加 `IEntityTypeConfiguration&lt;Position&gt;`，
    /// 并补充 `Configure(EntityTypeBuilder&lt;Position&gt;)` 重载（或在其中 `builder.ToTable(...)`）。
    /// </summary>
    public class PositionTableConfiguration : IEntityTypeConfiguration<Position>
    {
        public void Configure(EntityTypeBuilder<Position> builder)
        {
            builder.ToTable("Position");

            // 岗位编码唯一（过滤索引口径：空编码允许多条，与新增/更新"空编码跳过校验"对齐）。
            // 并发场景由数据库兜底拦截重复编码（服务层 ExistsAsync 为软校验）。
            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("IX_Position_Code")
                .HasFilter("[Code] IS NOT NULL AND [Code] <> ''");
        }
    }
}