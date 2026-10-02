using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddRefineTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dataorg");

            migrationBuilder.CreateTable(
                name: "RefineTemplateGroup",
                schema: "dataorg",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false, comment: "分组名称"),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "分组描述"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_RefineTemplateGroup", static x => x.Id);
                },
                comment: "智能精炼 - 模板分组");

            migrationBuilder.CreateTable(
                name: "RefineTemplate",
                schema: "dataorg",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupId = table.Column<long>(type: "bigint", nullable: true, comment: "分组ID"),
                    TemplateFileId = table.Column<long>(type: "bigint", nullable: true, comment: "模板文件资产ID"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "模板名称"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "模板描述"),
                    PromptContent = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "提示词内容"),
                    ExampleData = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "示例数据"),
                    ResultSchema = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "结果结构定义(JSON Schema)"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_RefineTemplate", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefineTemplate_FileAsset_TemplateFileId",
                        column: static x => x.TemplateFileId,
                        principalSchema: "system",
                        principalTable: "FileAsset",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RefineTemplate_RefineTemplateGroup_GroupId",
                        column: static x => x.GroupId,
                        principalSchema: "dataorg",
                        principalTable: "RefineTemplateGroup",
                        principalColumn: "Id");
                },
                comment: "智能精炼 - 模板");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "dataorg",
                table: "RefineTemplate",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "dataorg",
                table: "RefineTemplate",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "dataorg",
                table: "RefineTemplate",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "dataorg",
                table: "RefineTemplate",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_RefineTemplate_GroupId",
                schema: "dataorg",
                table: "RefineTemplate",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_RefineTemplate_SortOrder",
                schema: "dataorg",
                table: "RefineTemplate",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_RefineTemplate_TemplateFileId",
                schema: "dataorg",
                table: "RefineTemplate",
                column: "TemplateFileId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "dataorg",
                table: "RefineTemplateGroup",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "dataorg",
                table: "RefineTemplateGroup",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "dataorg",
                table: "RefineTemplateGroup",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "dataorg",
                table: "RefineTemplateGroup",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_RefineTemplateGroup_SortOrder",
                schema: "dataorg",
                table: "RefineTemplateGroup",
                column: "SortOrder");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RefineTemplate",
                schema: "dataorg");

            migrationBuilder.DropTable(
                name: "RefineTemplateGroup",
                schema: "dataorg");
        }
    }
}
