using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.SqlServer.Migrations.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Update;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Linq;

namespace DataAccess.Database
{
    /// <summary>
    /// 自定义迁移 SQL 生成器：屏蔽外键相关 SQL（不在数据库落地外键约束）
    /// 说明：
    /// - 仅覆盖与外键相关的生成行为，其余保持默认
    /// - 使用导航属性与 Include 不受影响；仅迁移执行时不会创建/删除外键
    /// </summary>
    public sealed class MigrationsSqlGenerator : SqlServerMigrationsSqlGenerator
    {
        public MigrationsSqlGenerator(
            MigrationsSqlGeneratorDependencies dependencies,
            ICommandBatchPreparer commandBatchPreparer)
            : base(dependencies, commandBatchPreparer)
        {
        }

        /// <summary>
        /// 跳过创建外键约束
        /// </summary>
        protected override void Generate(AddForeignKeyOperation operation, IModel? model, MigrationCommandListBuilder builder, bool terminate = true)
        {
            // no-op: 不生成外键创建 SQL
        }

        /// <summary>
        /// 跳过删除外键约束
        /// </summary>
        protected override void Generate(DropForeignKeyOperation operation, IModel? model, MigrationCommandListBuilder builder, bool terminate = true)
        {
            // no-op: 不生成外键删除 SQL
        }

        /// <summary>
        /// CreateTable 中可能内联包含外键集合（取决于 EF 版本），此处清空再调用基类生成
        /// </summary>
        protected override void Generate(CreateTableOperation operation, IModel? model, MigrationCommandListBuilder builder, bool terminate = true)
        {
            var backupFks = operation.ForeignKeys?.ToList() ?? new();
            operation.ForeignKeys?.Clear();
            base.Generate(operation, model, builder);
            // 还原内存以避免影响其它流程（不会再次生成 SQL）
            if (backupFks.Count > 0)
            {
                foreach (var fk in backupFks)
                {
                    operation.ForeignKeys?.Add(fk);
                }
            }
        }
    }
}

