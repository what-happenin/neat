using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddSysAppAndMenus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SysApp",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "应用名称"),
                    AppKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "应用Key"),
                    AppSecret = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "应用密钥（加密或哈希存储）"),
                    Permissions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "权限范围Scopes，JSON或空格分隔"),
                    OwnerUserId = table.Column<int>(type: "int", nullable: true, comment: "拥有者用户ID"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    RateLimitPerMinute = table.Column<int>(type: "int", nullable: true, comment: "每分钟限流次数，null表示使用全局默认值"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "备注"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_SysApp", static x => x.Id);
                },
                comment: "三方应用配置");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "system",
                table: "SysApp",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "SysApp",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "SysApp",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_SysApp_AppKey",
                schema: "system",
                table: "SysApp",
                column: "AppKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SysApp_IsActive",
                schema: "system",
                table: "SysApp",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SysApp_SortOrder",
                schema: "system",
                table: "SysApp",
                column: "SortOrder");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SysApp",
                schema: "system");
        }
    }
}
