using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class DropRolePermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RolePermission");

            migrationBuilder.AlterColumn<int>(
                name: "DataScope",
                table: "Role",
                type: "int",
                nullable: false,
                comment: "数据范围（预留，当前不参与过滤）",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "数据范围");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "DataScope",
                table: "Role",
                type: "int",
                nullable: false,
                comment: "数据范围",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "数据范围（预留，当前不参与过滤）");

            migrationBuilder.CreateTable(
                name: "RolePermission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false, comment: "角色ID"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CustomCondition = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "自定义条件"),
                    DataScope = table.Column<byte>(type: "tinyint", nullable: false, comment: "数据范围"),
                    EntityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "实体名称"),
                    FieldPermissions = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "字段权限"),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    Operations = table.Column<byte>(type: "tinyint", nullable: false, comment: "操作权限"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermission_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "角色数据权限配置");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "RolePermission",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "RolePermission",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "RolePermission",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermission_EntityName",
                table: "RolePermission",
                column: "EntityName");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermission_RoleId",
                table: "RolePermission",
                column: "RoleId");
        }
    }
}
