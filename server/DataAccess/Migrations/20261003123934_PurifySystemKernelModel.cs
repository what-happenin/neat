using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class PurifySystemKernelModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payment_SortId",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Channel_SortId",
                table: "Channel");

            migrationBuilder.DropIndex(
                name: "IX_Area_SortId",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "AddBy",
                table: "SitePayment");

            migrationBuilder.DropColumn(
                name: "SortId",
                table: "SitePayment");

            migrationBuilder.DropColumn(
                name: "SortId",
                table: "SiteChannelField");

            migrationBuilder.DropColumn(
                name: "AddBy",
                table: "Site");

            migrationBuilder.DropColumn(
                name: "AddTime",
                table: "Site");

            migrationBuilder.DropColumn(
                name: "SortId",
                table: "Site");

            migrationBuilder.DropColumn(
                name: "SortId",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "AddBy",
                table: "Channel");

            migrationBuilder.DropColumn(
                name: "SortId",
                table: "Channel");

            migrationBuilder.DropColumn(
                name: "SortId",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Area");

            migrationBuilder.RenameColumn(
                name: "AddTime",
                table: "SitePayment",
                newName: "CreatedTime");

            migrationBuilder.RenameColumn(
                name: "Crod",
                table: "Site",
                newName: "IcpRecord");

            migrationBuilder.RenameColumn(
                name: "AddTime",
                table: "Channel",
                newName: "CreatedTime");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "SitePayment",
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
                table: "SitePayment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "SitePayment",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "SitePayment",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                table: "SitePayment",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<long>(
                name: "OrgId",
                table: "SitePayment",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "SitePayment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序值");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "SiteDomain",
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
                table: "SiteDomain",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "SiteDomain",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                table: "SiteDomain",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "创建时间");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "SiteDomain",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                table: "SiteDomain",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<long>(
                name: "OrgId",
                table: "SiteDomain",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AlterColumn<bool>(
                name: "IsRequired",
                table: "SiteChannelField",
                type: "bit",
                nullable: false,
                comment: "是否必填",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "是否必填");

            migrationBuilder.AlterColumn<bool>(
                name: "IsPassword",
                table: "SiteChannelField",
                type: "bit",
                nullable: false,
                comment: "是否密码框",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "是否密码框");

            migrationBuilder.AlterColumn<byte>(
                name: "EditorType",
                table: "SiteChannelField",
                type: "tinyint",
                nullable: false,
                comment: "编辑器类型",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "编辑器");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "SiteChannelField",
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
                table: "SiteChannelField",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "SiteChannelField",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                table: "SiteChannelField",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "创建时间");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "SiteChannelField",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                table: "SiteChannelField",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<long>(
                name: "OrgId",
                table: "SiteChannelField",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "SiteChannelField",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序值");

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                table: "Site",
                type: "tinyint",
                nullable: false,
                comment: "启用状态",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "状态");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDefault",
                table: "Site",
                type: "bit",
                nullable: false,
                comment: "是否默认站点",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "是否默认站");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Site",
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
                table: "Site",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Site",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                table: "Site",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "创建时间");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "Site",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                table: "Site",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<long>(
                name: "OrgId",
                table: "Site",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "Site",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序值");

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                table: "Payment",
                type: "tinyint",
                nullable: false,
                comment: "启用状态",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "状态");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Payment",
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
                table: "Payment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Payment",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                table: "Payment",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "创建时间");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "Payment",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                table: "Payment",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<long>(
                name: "OrgId",
                table: "Payment",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "Payment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序值");

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                table: "Channel",
                type: "tinyint",
                nullable: false,
                comment: "启用状态",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "状态");

            migrationBuilder.AlterColumn<bool>(
                name: "IsContribute",
                table: "Channel",
                type: "bit",
                nullable: false,
                comment: "是否允许投稿",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "是否允许投稿");

            migrationBuilder.AlterColumn<bool>(
                name: "IsComment",
                table: "Channel",
                type: "bit",
                nullable: false,
                comment: "是否开启评论",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "是否开启评论");

            migrationBuilder.AlterColumn<bool>(
                name: "IsAttach",
                table: "Channel",
                type: "bit",
                nullable: false,
                comment: "是否开启附件",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "是否开启附件");

            migrationBuilder.AlterColumn<bool>(
                name: "IsAlbum",
                table: "Channel",
                type: "bit",
                nullable: false,
                comment: "是否开启相册",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "是否开启相册");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Channel",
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
                table: "Channel",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Channel",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "Channel",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                table: "Channel",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<long>(
                name: "OrgId",
                table: "Channel",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "Channel",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序值");

            migrationBuilder.AlterColumn<int>(
                name: "ParentId",
                table: "Area",
                type: "int",
                nullable: true,
                comment: "父分类ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "父级ID");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Area",
                type: "int",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "自增ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Area",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                comment: "分类编码");

            migrationBuilder.AddColumn<string>(
                name: "Cover",
                table: "Area",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                comment: "分类封面图片");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "Area",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Area",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                table: "Area",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "创建时间");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedTime",
                table: "Area",
                type: "datetime2",
                nullable: true,
                comment: "删除时间");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Area",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "分类描述");

            migrationBuilder.AddColumn<bool>(
                name: "Enable",
                table: "Area",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否启用（已过时）");

            migrationBuilder.AddColumn<string>(
                name: "ExtendedProperties",
                table: "Area",
                type: "text",
                nullable: true,
                comment: "扩展属性");

            migrationBuilder.AddColumn<string>(
                name: "Icon",
                table: "Area",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "分类图标");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Area",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否启用");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Area",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否已删除");

            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "Area",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "分类层级");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "Area",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedTime",
                table: "Area",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Area",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                comment: "分类名称");

            migrationBuilder.AddColumn<long>(
                name: "OrgId",
                table: "Area",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<string>(
                name: "Path",
                table: "Area",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                comment: "分类路径");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "Area",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序值");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "SitePayment",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "SitePayment",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "SitePayment",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "SiteDomain",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "SiteDomain",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "SiteDomain",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "SiteChannelField",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "SiteChannelField",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "SiteChannelField",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Site",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Site",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Site",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Payment",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Payment",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Payment",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_SortOrder",
                table: "Payment",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_Channel_SortOrder",
                table: "Channel",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Channel",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Channel",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Channel",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Area_SortOrder",
                table: "Area",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Area",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Area",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Area",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Area",
                column: "OrgId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "SitePayment");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "SitePayment");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "SitePayment");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "SiteDomain");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "SiteDomain");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "SiteDomain");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "SiteChannelField");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "SiteChannelField");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "SiteChannelField");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "Site");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "Site");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "Site");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_SortOrder",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Channel_SortOrder",
                table: "Channel");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "Channel");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "Channel");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "Channel");

            migrationBuilder.DropIndex(
                name: "IX_Area_SortOrder",
                table: "Area");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "Area");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "Area");

            migrationBuilder.DropIndex(
                name: "IX_IsDeleted",
                table: "Area");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "SitePayment");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SitePayment");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "SitePayment");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                table: "SitePayment");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "SitePayment");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "SitePayment");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "SiteDomain");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SiteDomain");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                table: "SiteDomain");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "SiteDomain");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                table: "SiteDomain");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "SiteDomain");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "SiteChannelField");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SiteChannelField");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                table: "SiteChannelField");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "SiteChannelField");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                table: "SiteChannelField");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "SiteChannelField");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "SiteChannelField");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "Site");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Site");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                table: "Site");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Site");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                table: "Site");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "Site");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "Site");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "Channel");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Channel");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Channel");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                table: "Channel");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "Channel");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "Channel");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "Cover",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "DeletedTime",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "Enable",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "ExtendedProperties",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "Icon",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "Level",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "ModifiedTime",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "Path",
                table: "Area");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "Area");

            migrationBuilder.RenameColumn(
                name: "CreatedTime",
                table: "SitePayment",
                newName: "AddTime");

            migrationBuilder.RenameColumn(
                name: "IcpRecord",
                table: "Site",
                newName: "Crod");

            migrationBuilder.RenameColumn(
                name: "CreatedTime",
                table: "Channel",
                newName: "AddTime");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "SitePayment",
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
                table: "SitePayment",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<int>(
                name: "SortId",
                table: "SitePayment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序数字");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "SiteDomain",
                type: "int",
                nullable: false,
                comment: "自增ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<byte>(
                name: "IsRequired",
                table: "SiteChannelField",
                type: "tinyint",
                nullable: false,
                comment: "是否必填",
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否必填");

            migrationBuilder.AlterColumn<byte>(
                name: "IsPassword",
                table: "SiteChannelField",
                type: "tinyint",
                nullable: false,
                comment: "是否密码框",
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否密码框");

            migrationBuilder.AlterColumn<byte>(
                name: "EditorType",
                table: "SiteChannelField",
                type: "tinyint",
                nullable: false,
                comment: "编辑器",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "编辑器类型");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "SiteChannelField",
                type: "int",
                nullable: false,
                comment: "自增ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "SortId",
                table: "SiteChannelField",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                table: "Site",
                type: "tinyint",
                nullable: false,
                comment: "状态",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "启用状态");

            migrationBuilder.AlterColumn<byte>(
                name: "IsDefault",
                table: "Site",
                type: "tinyint",
                nullable: false,
                comment: "是否默认站",
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否默认站点");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Site",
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
                table: "Site",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<DateTime>(
                name: "AddTime",
                table: "Site",
                type: "datetime2",
                nullable: true,
                comment: "创建时间");

            migrationBuilder.AddColumn<int>(
                name: "SortId",
                table: "Site",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序数字");

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                table: "Payment",
                type: "tinyint",
                nullable: false,
                comment: "状态",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "启用状态");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Payment",
                type: "int",
                nullable: false,
                comment: "自增ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "SortId",
                table: "Payment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序数字");

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                table: "Channel",
                type: "tinyint",
                nullable: false,
                comment: "状态",
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldComment: "启用状态");

            migrationBuilder.AlterColumn<byte>(
                name: "IsContribute",
                table: "Channel",
                type: "tinyint",
                nullable: false,
                comment: "是否允许投稿",
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否允许投稿");

            migrationBuilder.AlterColumn<byte>(
                name: "IsComment",
                table: "Channel",
                type: "tinyint",
                nullable: false,
                comment: "是否开启评论",
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否开启评论");

            migrationBuilder.AlterColumn<byte>(
                name: "IsAttach",
                table: "Channel",
                type: "tinyint",
                nullable: false,
                comment: "是否开启附件",
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否开启附件");

            migrationBuilder.AlterColumn<byte>(
                name: "IsAlbum",
                table: "Channel",
                type: "tinyint",
                nullable: false,
                comment: "是否开启相册",
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否开启相册");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Channel",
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
                table: "Channel",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true,
                comment: "创建人");

            migrationBuilder.AddColumn<int>(
                name: "SortId",
                table: "Channel",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序数字");

            migrationBuilder.AlterColumn<int>(
                name: "ParentId",
                table: "Area",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "父级ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "父分类ID");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Area",
                type: "int",
                nullable: false,
                comment: "自增ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "SortId",
                table: "Area",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "排序数字");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Area",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                comment: "标题");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_SortId",
                table: "Payment",
                column: "SortId");

            migrationBuilder.CreateIndex(
                name: "IX_Channel_SortId",
                table: "Channel",
                column: "SortId");

            migrationBuilder.CreateIndex(
                name: "IX_Area_SortId",
                table: "Area",
                column: "SortId");
        }
    }
}
