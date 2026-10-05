using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthSecurityAndLoginLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedTime",
                table: "User",
                type: "datetime2",
                nullable: true,
                comment: "注销时间");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "User",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否已注销(逻辑删除)");

            migrationBuilder.CreateTable(
                name: "LoginLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "用户ID"),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "登录标识"),
                    LoginType = table.Column<int>(type: "int", nullable: false, comment: "登录方式：1密码 2短信 3三方 4刷新"),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false, comment: "是否成功"),
                    FailReason = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "失败原因"),
                    Ip = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true, comment: "登录IP"),
                    UserAgent = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "登录设备"),
                    LoginTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "登录时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginLogs", x => x.Id);
                },
                comment: "登录审计日志");

            migrationBuilder.CreateIndex(
                name: "IX_LoginLog_Time",
                table: "LoginLogs",
                column: "LoginTime");

            migrationBuilder.CreateIndex(
                name: "IX_LoginLog_User_Time",
                table: "LoginLogs",
                columns: new[] { "UserId", "LoginTime" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LoginLogs");

            migrationBuilder.DropColumn(
                name: "DeletedTime",
                table: "User");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "User");
        }
    }
}
