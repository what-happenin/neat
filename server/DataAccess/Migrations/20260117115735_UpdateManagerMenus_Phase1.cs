using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateManagerMenus_Phase1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ManagerMenu_Status",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "AddBy",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "AddTime",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Remark",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true,
                oldComment: "标题");

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                schema: "system",
                table: "ManagerMenu",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "状态");

            migrationBuilder.AlterColumn<int>(
                name: "SortId",
                schema: "system",
                table: "ManagerMenu",
                type: "int",
                nullable: false,
                comment: "排序值",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "排序数字");

            migrationBuilder.AlterColumn<string>(
                name: "Resource",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "资源",
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ParentId",
                schema: "system",
                table: "ManagerMenu",
                type: "int",
                nullable: true,
                comment: "父分类ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "父导航ID");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                comment: "分类编码",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true,
                oldComment: "导航标识");

            migrationBuilder.AlterColumn<bool>(
                name: "IsSystem",
                schema: "system",
                table: "ManagerMenu",
                type: "bit",
                nullable: false,
                comment: "系统默认",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "系统默认");

            migrationBuilder.AlterColumn<string>(
                name: "IconUrl",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "分类图标",
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true,
                oldComment: "图标地址");

            migrationBuilder.AlterColumn<string>(
                name: "Controller",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "控制器",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true,
                oldComment: "控制器名称");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                schema: "system",
                table: "ManagerMenu",
                type: "int",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "自增ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "Badge",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                comment: "徽标");

            migrationBuilder.AddColumn<string>(
                name: "Component",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "组件路径");

            migrationBuilder.AddColumn<string>(
                name: "Cover",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                comment: "分类封面图片");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                schema: "system",
                table: "ManagerMenu",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                schema: "system",
                table: "ManagerMenu",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "创建时间");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedTime",
                schema: "system",
                table: "ManagerMenu",
                type: "datetime2",
                nullable: true,
                comment: "删除时间");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "分类描述");

            migrationBuilder.AddColumn<bool>(
                name: "Enable",
                schema: "system",
                table: "ManagerMenu",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否启用（已过时）");

            migrationBuilder.AddColumn<string>(
                name: "ExtendedProperties",
                schema: "system",
                table: "ManagerMenu",
                type: "text",
                nullable: true,
                comment: "扩展属性");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "system",
                table: "ManagerMenu",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否启用");

            migrationBuilder.AddColumn<bool>(
                name: "IsAffix",
                schema: "system",
                table: "ManagerMenu",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否固定");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "system",
                table: "ManagerMenu",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否已删除");

            migrationBuilder.AddColumn<bool>(
                name: "IsKeepAlive",
                schema: "system",
                table: "ManagerMenu",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否缓存");

            migrationBuilder.AddColumn<int>(
                name: "Level",
                schema: "system",
                table: "ManagerMenu",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "分类层级");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                schema: "system",
                table: "ManagerMenu",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<long>(
                name: "OrgId",
                schema: "system",
                table: "ManagerMenu",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<string>(
                name: "Path",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                comment: "分类路径");

            migrationBuilder.AddColumn<string>(
                name: "Permission",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "权限标识");

            migrationBuilder.AddColumn<string>(
                name: "Redirect",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "重定向路径");

            migrationBuilder.AddColumn<string>(
                name: "RouterPath",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "路由路径");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "system",
                table: "ManagerMenu",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "ManagerMenu",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "system",
                table: "ManagerMenu",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_IsActive",
                schema: "system",
                table: "ManagerMenu",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_Title",
                schema: "system",
                table: "ManagerMenu",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "ManagerMenu",
                column: "OrgId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropIndex(
                name: "IX_IsDeleted",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropIndex(
                name: "IX_ManagerMenu_IsActive",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropIndex(
                name: "IX_ManagerMenu_Title",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Badge",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Component",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Cover",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "CreateId",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "DeletedTime",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Enable",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "ExtendedProperties",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "IsAffix",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "IsKeepAlive",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Level",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "OrgId",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Path",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Permission",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "Redirect",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.DropColumn(
                name: "RouterPath",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "标题",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                schema: "system",
                table: "ManagerMenu",
                type: "tinyint",
                nullable: false,
                comment: "状态",
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<int>(
                name: "SortId",
                schema: "system",
                table: "ManagerMenu",
                type: "int",
                nullable: false,
                comment: "排序数字",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "排序值");

            migrationBuilder.AlterColumn<string>(
                name: "Resource",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true,
                oldComment: "资源");

            migrationBuilder.AlterColumn<int>(
                name: "ParentId",
                schema: "system",
                table: "ManagerMenu",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "父导航ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "父分类ID");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "导航标识",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "分类编码");

            migrationBuilder.AlterColumn<byte>(
                name: "IsSystem",
                schema: "system",
                table: "ManagerMenu",
                type: "tinyint",
                nullable: false,
                comment: "系统默认",
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "系统默认");

            migrationBuilder.AlterColumn<string>(
                name: "IconUrl",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                comment: "图标地址",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "分类图标");

            migrationBuilder.AlterColumn<string>(
                name: "Controller",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "控制器名称",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true,
                oldComment: "控制器");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                schema: "system",
                table: "ManagerMenu",
                type: "int",
                nullable: false,
                comment: "自增ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "AddBy",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AddTime",
                schema: "system",
                table: "ManagerMenu",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Remark",
                schema: "system",
                table: "ManagerMenu",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                comment: "备注说明");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_Status",
                schema: "system",
                table: "ManagerMenu",
                column: "Status");
        }
    }
}
