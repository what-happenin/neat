using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddDictModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DictData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "归属字典类型编码"),
                    Label = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "数据标签"),
                    Value = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "数据键值"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序号"),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false, comment: "是否默认"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "状态"),
                    ListClass = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "样式属性"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "描述"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DictData", x => x.Id);
                },
                comment: "字典数据");

            migrationBuilder.CreateTable(
                name: "DictType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "字典名称"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "字典类型编码"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "状态"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "描述"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DictType", x => x.Id);
                },
                comment: "字典类型");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "DictData",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "DictData",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_DictData_TypeCode_Value",
                table: "DictData",
                columns: new[] { "TypeCode", "Value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "DictData",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "DictType",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "DictType",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_DictType_Code",
                table: "DictType",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "DictType",
                column: "OrgId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DictData");

            migrationBuilder.DropTable(
                name: "DictType");
        }
    }
}
