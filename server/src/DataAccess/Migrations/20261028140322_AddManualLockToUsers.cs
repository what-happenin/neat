using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddManualLockToUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsManualLocked",
                table: "User",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否被管理员手动锁定");

            migrationBuilder.AddColumn<string>(
                name: "LockReason",
                table: "User",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "锁定原因(可选)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsManualLocked",
                table: "User");

            migrationBuilder.DropColumn(
                name: "LockReason",
                table: "User");
        }
    }
}
