using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RefactorDataPermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                schema: "system",
                table: "User",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AlterColumn<string>(
                name: "Resource",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "资源(权限操作列表)",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true,
                oldComment: "资源");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateId",
                schema: "system",
                table: "User");

            migrationBuilder.AlterColumn<string>(
                name: "Resource",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "资源",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true,
                oldComment: "资源(权限操作列表)");
        }
    }
}
