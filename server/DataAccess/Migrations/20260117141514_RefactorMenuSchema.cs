using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RefactorMenuSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ManagerMenu_Title",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Title",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.RenameColumn(
                name: "SortId",
                schema: "system",
                table: "ManagerMenu",
                newName: "SortOrder");

            migrationBuilder.RenameColumn(
                name: "IconUrl",
                schema: "system",
                table: "ManagerMenu",
                newName: "Icon");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                comment: "分类名称",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "分类编码");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                comment: "分类编码");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_Code",
                schema: "system",
                table: "ManagerMenu",
                column: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ManagerMenu_Code",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.RenameColumn(
                name: "SortOrder",
                schema: "system",
                table: "ManagerMenu",
                newName: "SortId");

            migrationBuilder.RenameColumn(
                name: "Icon",
                schema: "system",
                table: "ManagerMenu",
                newName: "IconUrl");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                comment: "分类编码",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldComment: "分类名称");

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                schema: "system",
                table: "ManagerMenu",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_Title",
                schema: "system",
                table: "ManagerMenu",
                column: "Title");
        }
    }
}
