using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrgTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SysOrg",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<int>(type: "int", nullable: false, comment: "组织类型"),
                    Leader = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "负责人姓名"),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "联系电话"),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "详细地址"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "分类名称"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "分类编码"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "分类描述"),
                    ParentId = table.Column<long>(type: "bigint", nullable: true, comment: "父分类ID"),
                    Level = table.Column<int>(type: "int", nullable: false, comment: "分类层级"),
                    Path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "分类路径"),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "分类图标"),
                    Cover = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "分类封面图片"),
                    Enable = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用（已过时）"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序值"),
                    ExtendedProperties = table.Column<string>(type: "text", nullable: true, comment: "扩展属性")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_SysOrg", static x => x.Id);
                },
                comment: "组织架构表");

            migrationBuilder.CreateIndex(
                name: "IX_User_OrgId",
                schema: "system",
                table: "User",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "SysOrg",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "SysOrg",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "SysOrg",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "SysOrg",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_SysOrg_Code",
                table: "SysOrg",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_SysOrg_Type",
                table: "SysOrg",
                column: "Type");

            migrationBuilder.AddForeignKey(
                name: "FK_User_SysOrg_OrgId",
                schema: "system",
                table: "User",
                column: "OrgId",
                principalTable: "SysOrg",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_SysOrg_OrgId",
                schema: "system",
                table: "User");

            migrationBuilder.DropTable(
                name: "SysOrg");

            migrationBuilder.DropIndex(
                name: "IX_User_OrgId",
                schema: "system",
                table: "User");
        }
    }
}
