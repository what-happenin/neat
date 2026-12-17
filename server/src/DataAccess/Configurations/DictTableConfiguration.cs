using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.System;

namespace DataAccess.Configurations
{
    /// <summary>
    /// 字典类型 + 字典数据 EF 表配置。
    /// 注册方式：DataAccess/Database/AppDbContext.OnModelCreating 的 ApplyConfigurationsFromAssembly 自动扫描本类。
    /// </summary>
    public class DictTableConfiguration : IEntityTypeConfiguration<DictType>,
                                          IEntityTypeConfiguration<DictData>
    {
        public void Configure(EntityTypeBuilder<DictType> builder)
        {
            builder.ToTable("DictType");

            // 类型编码唯一（全局唯一，业务引用键）
            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("IX_DictType_Code");
        }

        public void Configure(EntityTypeBuilder<DictData> builder)
        {
            builder.ToTable("DictData");

            // 同类型下 value 唯一（保证业务按 value 落库取值稳定）
            builder.HasIndex(x => new { x.TypeCode, x.Value })
                .IsUnique()
                .HasDatabaseName("IX_DictData_TypeCode_Value");
        }
    }
}