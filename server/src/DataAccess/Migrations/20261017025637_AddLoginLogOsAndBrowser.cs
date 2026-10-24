using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddLoginLogOsAndBrowser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Browser",
                table: "LoginLog",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                comment: "浏览器");

            migrationBuilder.AddColumn<string>(
                name: "OperatingSystem",
                table: "LoginLog",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "操作系统");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Browser",
                table: "LoginLog");

            migrationBuilder.DropColumn(
                name: "OperatingSystem",
                table: "LoginLog");
        }
    }
}
