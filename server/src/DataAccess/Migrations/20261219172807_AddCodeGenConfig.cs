using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddCodeGenConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CodeGenConfig",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false, comment: "实体名（唯一键）"),
                    ModuleName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "模块名"),
                    FeatureName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "功能名"),
                    ChineseName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "中文名称"),
                    GenerateService = table.Column<bool>(type: "bit", nullable: false, comment: "是否生成Service"),
                    GenerateController = table.Column<bool>(type: "bit", nullable: false, comment: "是否生成Controller"),
                    GenerateVueApi = table.Column<bool>(type: "bit", nullable: false, comment: "是否生成VueApi"),
                    GenerateVuePages = table.Column<bool>(type: "bit", nullable: false, comment: "是否生成VuePages"),
                    UniqueFields = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "唯一字段（JSON 数组）"),
                    FieldOverrides = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "字段级自定义（JSON）"),
                    GenerateCount = table.Column<int>(type: "int", nullable: false, comment: "累计生成次数"),
                    LastGeneratedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最近生成时间"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CodeGenConfig", x => x.Id);
                },
                comment: "代码生成配置");

            migrationBuilder.CreateIndex(
                name: "IX_CodeGenConfig_EntityName",
                table: "CodeGenConfig",
                column: "EntityName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "CodeGenConfig",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "CodeGenConfig",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "CodeGenConfig",
                column: "OrgId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CodeGenConfig");
        }
    }
}
