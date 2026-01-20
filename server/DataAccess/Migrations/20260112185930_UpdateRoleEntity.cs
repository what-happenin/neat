using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRoleEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "system",
                table: "Role",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                comment: "角色名",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldComment: "备注名");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "system",
                table: "Role",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                schema: "system",
                table: "Role",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "创建时间");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "system",
                table: "Role",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "system",
                table: "Role",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否启用");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "system",
                table: "Role",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                schema: "system",
                table: "Role",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                schema: "system",
                table: "Role",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "system",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                schema: "system",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "system",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "system",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "system",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                schema: "system",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                schema: "system",
                table: "Role");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "system",
                table: "Role",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                comment: "备注名",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldComment: "角色名");
        }
    }
}
