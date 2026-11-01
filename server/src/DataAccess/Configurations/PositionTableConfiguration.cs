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
        }
    }
}