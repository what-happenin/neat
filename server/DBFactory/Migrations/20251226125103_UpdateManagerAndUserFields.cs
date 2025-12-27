using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBFactory.Migrations
{
    /// <inheritdoc />
    public partial class UpdateManagerAndUserFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastTime",
                table: "Users",
                newName: "LastLoginTime");

            migrationBuilder.RenameColumn(
                name: "LastIp",
                table: "Users",
                newName: "LastLoginIp");

            migrationBuilder.AlterTable(
                name: "Managers",
                comment: "完整审计实体基类");

            migrationBuilder.AddColumn<string>(
                name: "LastUserAgent",
                table: "Users",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LoginCount",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "Managers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Managers",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                table: "Managers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "创建时间");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedTime",
                table: "Managers",
                type: "datetime2",
                nullable: true,
                comment: "删除时间");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Managers",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否已删除");

            migrationBuilder.AddColumn<bool>(
                name: "IsSuperAdmin",
                table: "Managers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ManagerCode",
                table: "Managers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "Managers",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                table: "Managers",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "Managers",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Managers",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Managers",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Managers",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Managers",
                column: "OrgId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "Managers");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "Managers");

            migrationBuilder.DropIndex(
                name: "IX_IsDeleted",
                table: "Managers");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "LastUserAgent",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LoginCount",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "DeletedTime",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "IsSuperAdmin",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "ManagerCode",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "Managers");

            migrationBuilder.RenameColumn(
                name: "LastLoginTime",
                table: "Users",
                newName: "LastTime");

            migrationBuilder.RenameColumn(
                name: "LastLoginIp",
                table: "Users",
                newName: "LastIp");

            migrationBuilder.AlterTable(
                name: "Managers",
                oldComment: "完整审计实体基类");
        }
    }
}
