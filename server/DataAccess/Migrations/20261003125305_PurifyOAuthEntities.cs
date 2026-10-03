using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class PurifyOAuthEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddBy",
                table: "OAuthProvider");

            migrationBuilder.DropColumn(
                name: "SortId",
                table: "OAuthProvider");

            migrationBuilder.RenameColumn(
                name: "AddTime",
                table: "OAuthProvider",
                newName: "CreatedTime");

            migrationBuilder.RenameColumn(
                name: "AddTime",
                table: "OAuthLoginRecord",
                newName: "CreatedTime");

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                table: "OAuthProvider",
                type: "tinyint",
                nullable: false,
                comment: "启用状态",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "状态");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "OAuthProvider",
                type: "int",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "自增ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "OAuthProvider",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "OAuthProvider",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "OAuthProvider",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                table: "OAuthProvider",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<long>(
                name: "OrgId",
                table: "OAuthProvider",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "OAuthProvider",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序值");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "OAuthLoginRecord",
                type: "int",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "自增ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "OAuthLoginRecord",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "OAuthLoginRecord",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "OAuthLoginRecord",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                table: "OAuthLoginRecord",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<long>(
                name: "OrgId",
                table: "OAuthLoginRecord",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "OAuthProvider",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "OAuthProvider",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "OAuthProvider",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "OAuthLoginRecord",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "OAuthLoginRecord",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "OAuthLoginRecord",
                column: "OrgId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "OAuthProvider");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "OAuthProvider");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "OAuthProvider");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "OAuthLoginRecord");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "OAuthLoginRecord");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "OAuthLoginRecord");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "OAuthProvider");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "OAuthProvider");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "OAuthProvider");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                table: "OAuthProvider");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "OAuthProvider");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "OAuthProvider");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "OAuthLoginRecord");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "OAuthLoginRecord");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "OAuthLoginRecord");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                table: "OAuthLoginRecord");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "OAuthLoginRecord");

            migrationBuilder.RenameColumn(
                name: "CreatedTime",
                table: "OAuthProvider",
                newName: "AddTime");

            migrationBuilder.RenameColumn(
                name: "CreatedTime",
                table: "OAuthLoginRecord",
                newName: "AddTime");

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                table: "OAuthProvider",
                type: "tinyint",
                nullable: false,
                comment: "状态",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "启用状态");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "OAuthProvider",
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
                table: "OAuthProvider",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<int>(
                name: "SortId",
                table: "OAuthProvider",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序数字");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "OAuthLoginRecord",
                type: "int",
                nullable: false,
                comment: "自增ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");
        }
    }
}
