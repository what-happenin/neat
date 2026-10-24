using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddUserMessageSenderChannelFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SendChannels",
                table: "UserMessage",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "实际触达渠道，逗号分隔（IN_APP,SSE,SMS）");

            migrationBuilder.AddColumn<int>(
                name: "SenderId",
                table: "UserMessage",
                type: "int",
                nullable: true,
                comment: "发送人ID（0 表示系统自动通知）");

            migrationBuilder.AddColumn<int>(
                name: "SmsRetryCount",
                table: "UserMessage",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "短信重试次数");

            migrationBuilder.AddColumn<int>(
                name: "SmsStatus",
                table: "UserMessage",
                type: "int",
                nullable: true,
                comment: "短信发送状态");

            migrationBuilder.CreateIndex(
                name: "IX_UserMessage_UserId_IsRead_CreatedTime",
                table: "UserMessage",
                columns: new[] { "UserId", "IsRead", "CreatedTime" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserMessage_UserId_IsRead_CreatedTime",
                table: "UserMessage");

            migrationBuilder.DropColumn(
                name: "SendChannels",
                table: "UserMessage");

            migrationBuilder.DropColumn(
                name: "SenderId",
                table: "UserMessage");

            migrationBuilder.DropColumn(
                name: "SmsRetryCount",
                table: "UserMessage");

            migrationBuilder.DropColumn(
                name: "SmsStatus",
                table: "UserMessage");
        }
    }
}
