using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBFactory.Migrations
{
    /// <inheritdoc />
    public partial class AddManagerLogActionField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "StatusCode",
                table: "ManagerLogs",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "响应状态码",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ResponseBody",
                table: "ManagerLogs",
                type: "nvarchar(max)",
                nullable: true,
                comment: "响应体(JSON)",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RequestHeaders",
                table: "ManagerLogs",
                type: "nvarchar(max)",
                nullable: true,
                comment: "请求头信息",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Query",
                table: "ManagerLogs",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                comment: "请求URL参数",
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Path",
                table: "ManagerLogs",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                comment: "请求路径",
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OsInfo",
                table: "ManagerLogs",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "操作系统信息",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Method",
                table: "ManagerLogs",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "请求方法(GET/POST/PUT/DELETE)",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IP",
                table: "ManagerLogs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                comment: "客户端IP",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ErrorMessage",
                table: "ManagerLogs",
                type: "nvarchar(max)",
                nullable: true,
                comment: "异常信息",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "Duration",
                table: "ManagerLogs",
                type: "bigint",
                nullable: false,
                comment: "耗时(毫秒)",
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<string>(
                name: "ControllerName",
                table: "ManagerLogs",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "控制器名称",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BrowserInfo",
                table: "ManagerLogs",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "浏览器信息",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Body",
                table: "ManagerLogs",
                type: "nvarchar(max)",
                nullable: true,
                comment: "请求体(JSON)",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActionName",
                table: "ManagerLogs",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "Action名称");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLogs_ActionName",
                table: "ManagerLogs",
                column: "ActionName");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLogs_ControllerName",
                table: "ManagerLogs",
                column: "ControllerName");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLogs_CreatedTime",
                table: "ManagerLogs",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLogs_Method",
                table: "ManagerLogs",
                column: "Method");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ManagerLogs_ActionName",
                table: "ManagerLogs");

            migrationBuilder.DropIndex(
                name: "IX_ManagerLogs_ControllerName",
                table: "ManagerLogs");

            migrationBuilder.DropIndex(
                name: "IX_ManagerLogs_CreatedTime",
                table: "ManagerLogs");

            migrationBuilder.DropIndex(
                name: "IX_ManagerLogs_Method",
                table: "ManagerLogs");

            migrationBuilder.DropColumn(
                name: "ActionName",
                table: "ManagerLogs");

            migrationBuilder.AlterColumn<string>(
                name: "StatusCode",
                table: "ManagerLogs",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true,
                oldComment: "响应状态码");

            migrationBuilder.AlterColumn<string>(
                name: "ResponseBody",
                table: "ManagerLogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "响应体(JSON)");

            migrationBuilder.AlterColumn<string>(
                name: "RequestHeaders",
                table: "ManagerLogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "请求头信息");

            migrationBuilder.AlterColumn<string>(
                name: "Query",
                table: "ManagerLogs",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true,
                oldComment: "请求URL参数");

            migrationBuilder.AlterColumn<string>(
                name: "Path",
                table: "ManagerLogs",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true,
                oldComment: "请求路径");

            migrationBuilder.AlterColumn<string>(
                name: "OsInfo",
                table: "ManagerLogs",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "操作系统信息");

            migrationBuilder.AlterColumn<string>(
                name: "Method",
                table: "ManagerLogs",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true,
                oldComment: "请求方法(GET/POST/PUT/DELETE)");

            migrationBuilder.AlterColumn<string>(
                name: "IP",
                table: "ManagerLogs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "客户端IP");

            migrationBuilder.AlterColumn<string>(
                name: "ErrorMessage",
                table: "ManagerLogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "异常信息");

            migrationBuilder.AlterColumn<long>(
                name: "Duration",
                table: "ManagerLogs",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "耗时(毫秒)");

            migrationBuilder.AlterColumn<string>(
                name: "ControllerName",
                table: "ManagerLogs",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true,
                oldComment: "控制器名称");

            migrationBuilder.AlterColumn<string>(
                name: "BrowserInfo",
                table: "ManagerLogs",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "浏览器信息");

            migrationBuilder.AlterColumn<string>(
                name: "Body",
                table: "ManagerLogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "请求体(JSON)");
        }
    }
}
