using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBFactory.Migrations
{
    /// <inheritdoc />
    public partial class AddManagerLogEnhancedFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterTable(
                name: "ManagerLogs",
                comment: "可审计实体基类");

            migrationBuilder.AddColumn<string>(
                name: "BrowserInfo",
                table: "ManagerLogs",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ControllerName",
                table: "ManagerLogs",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "ManagerLogs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "ManagerLogs",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                table: "ManagerLogs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "创建时间");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "ManagerLogs",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                table: "ManagerLogs",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "ManagerLogs",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<string>(
                name: "OsInfo",
                table: "ManagerLogs",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestHeaders",
                table: "ManagerLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResponseBody",
                table: "ManagerLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "ManagerLogs",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "ManagerLogs",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "ManagerLogs",
                column: "OrgId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "ManagerLogs");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "ManagerLogs");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "ManagerLogs");

            migrationBuilder.DropColumn(
                name: "BrowserInfo",
                table: "ManagerLogs");

            migrationBuilder.DropColumn(
                name: "ControllerName",
                table: "ManagerLogs");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "ManagerLogs");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ManagerLogs");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                table: "ManagerLogs");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ManagerLogs");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                table: "ManagerLogs");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "ManagerLogs");

            migrationBuilder.DropColumn(
                name: "OsInfo",
                table: "ManagerLogs");

            migrationBuilder.DropColumn(
                name: "RequestHeaders",
                table: "ManagerLogs");

            migrationBuilder.DropColumn(
                name: "ResponseBody",
                table: "ManagerLogs");

            migrationBuilder.AlterTable(
                name: "ManagerLogs",
                oldComment: "可审计实体基类");
        }
    }
}
