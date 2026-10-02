using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemoveManagerMenuModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ManagerMenuModel");

            migrationBuilder.AlterTable(
                name: "Work",
                schema: "learning",
                comment: "作业",
                oldComment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "Announcement",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "标题"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false, comment: "内容"),
                    Scope = table.Column<int>(type: "int", nullable: false, comment: "发布范围"),
                    ScopeValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "范围值"),
                    Status = table.Column<int>(type: "int", nullable: false, comment: "状态"),
                    PubTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "发布时间"),
                    ExpireTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "过期时间"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Announcement", static x => x.Id);
                },
                comment: "系统公告表");

            migrationBuilder.CreateTable(
                name: "AnnouncementRead",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnnouncementId = table.Column<long>(type: "bigint", nullable: false, comment: "公告ID"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "用户ID"),
                    ReadTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "阅读时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_AnnouncementRead", static x => x.Id);
                },
                comment: "公告已读记录表");

            migrationBuilder.CreateTable(
                name: "UserMessage",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "接收人ID"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "标题"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false, comment: "内容"),
                    Type = table.Column<int>(type: "int", nullable: false, comment: "类型"),
                    Priority = table.Column<int>(type: "int", nullable: false, comment: "优先级"),
                    IsRead = table.Column<bool>(type: "bit", nullable: false, comment: "是否已读"),
                    ReadTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "阅读时间"),
                    BizType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "业务类型"),
                    BizId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "业务ID"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_UserMessage", static x => x.Id);
                },
                comment: "站内信表");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Announcement",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Announcement",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Announcement",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Announcement",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_AnnouncementRead_AnnouncementId_UserId",
                table: "AnnouncementRead",
                columns: new[] { "AnnouncementId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "UserMessage",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "UserMessage",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "UserMessage",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "UserMessage",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_UserMessage_UserId",
                table: "UserMessage",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Announcement");

            migrationBuilder.DropTable(
                name: "AnnouncementRead");

            migrationBuilder.DropTable(
                name: "UserMessage");

            migrationBuilder.AlterTable(
                name: "Work",
                schema: "learning",
                comment: "完整审计实体基类",
                oldComment: "作业");

            migrationBuilder.CreateTable(
                name: "ManagerMenuModel",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Controller = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "控制器名称"),
                    IconUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "图标地址"),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "链接地址"),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "导航标识"),
                    NavType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "导航类型"),
                    ParentId = table.Column<int>(type: "int", nullable: false, comment: "父节点ID"),
                    Resource = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "资源权限"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    SubTitle = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "副标题"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标题")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_ManagerMenuModel", static x => x.Id);
                },
                comment: "导航菜单生成模型");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenuModel_NavType",
                table: "ManagerMenuModel",
                column: "NavType");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenuModel_ParentId",
                table: "ManagerMenuModel",
                column: "ParentId");
        }
    }
}
