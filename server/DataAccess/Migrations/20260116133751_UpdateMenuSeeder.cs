using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMenuSeeder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Menu_ParentId",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropIndex(
                name: "IX_Menu_SortId",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropIndex(
                name: "IX_Menu_Status",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "AddBy",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "SortId",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "Title",
                schema: "system",
                table: "Menu");

            migrationBuilder.RenameColumn(
                name: "AddTime",
                schema: "system",
                table: "Menu",
                newName: "CreatedTime");

            // Drop Primary Key before altering Id
            migrationBuilder.DropPrimaryKey(
                name: "PK_Menu",
                schema: "system",
                table: "Menu");

            migrationBuilder.AlterColumn<long>(
                name: "ParentId",
                schema: "system",
                table: "Menu",
                type: "bigint",
                nullable: true,
                comment: "父分类ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "所属父级");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                schema: "system",
                table: "Menu",
                type: "bigint",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "自增ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            // Re-add Primary Key after altering Id
            migrationBuilder.AddPrimaryKey(
                name: "PK_Menu",
                schema: "system",
                table: "Menu",
                column: "Id");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "system",
                table: "Menu",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                comment: "分类编码");

            migrationBuilder.AddColumn<string>(
                name: "Cover",
                schema: "system",
                table: "Menu",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                comment: "分类封面图片");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                schema: "system",
                table: "Menu",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "system",
                table: "Menu",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedTime",
                schema: "system",
                table: "Menu",
                type: "datetime2",
                nullable: true,
                comment: "删除时间");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "system",
                table: "Menu",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "分类描述");

            migrationBuilder.AddColumn<bool>(
                name: "Enable",
                schema: "system",
                table: "Menu",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否启用（已过时）");

            migrationBuilder.AddColumn<string>(
                name: "ExtendedProperties",
                schema: "system",
                table: "Menu",
                type: "text",
                nullable: true,
                comment: "扩展属性");

            migrationBuilder.AddColumn<string>(
                name: "Icon",
                schema: "system",
                table: "Menu",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "分类图标");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "system",
                table: "Menu",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否启用");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "system",
                table: "Menu",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否已删除");

            migrationBuilder.AddColumn<int>(
                name: "Level",
                schema: "system",
                table: "Menu",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "分类层级");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "system",
                table: "Menu",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                schema: "system",
                table: "Menu",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "system",
                table: "Menu",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                comment: "分类名称");

            migrationBuilder.AddColumn<long>(
                name: "OrgId",
                schema: "system",
                table: "Menu",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<string>(
                name: "Path",
                schema: "system",
                table: "Menu",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                comment: "分类路径");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                schema: "system",
                table: "Menu",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序值");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "system",
                table: "Menu",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "Menu",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "system",
                table: "Menu",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "Menu",
                column: "OrgId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropIndex(
                name: "IX_IsDeleted",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "Cover",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "CreateId",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "DeletedTime",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "Enable",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "ExtendedProperties",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "Icon",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "Level",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "OrgId",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "Path",
                schema: "system",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                schema: "system",
                table: "Menu");

            migrationBuilder.RenameColumn(
                name: "CreatedTime",
                schema: "system",
                table: "Menu",
                newName: "AddTime");

            migrationBuilder.AlterColumn<int>(
                name: "ParentId",
                schema: "system",
                table: "Menu",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "所属父级",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "父分类ID");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                schema: "system",
                table: "Menu",
                type: "int",
                nullable: false,
                comment: "自增ID",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "AddBy",
                schema: "system",
                table: "Menu",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<int>(
                name: "SortId",
                schema: "system",
                table: "Menu",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序数字");

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                schema: "system",
                table: "Menu",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0,
                comment: "状态");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                schema: "system",
                table: "Menu",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "菜单标题");

            migrationBuilder.CreateIndex(
                name: "IX_Menu_ParentId",
                schema: "system",
                table: "Menu",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Menu_SortId",
                schema: "system",
                table: "Menu",
                column: "SortId");

            migrationBuilder.CreateIndex(
                name: "IX_Menu_Status",
                schema: "system",
                table: "Menu",
                column: "Status");
        }
    }
}
