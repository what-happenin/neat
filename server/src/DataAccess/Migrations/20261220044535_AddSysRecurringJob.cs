using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddSysRecurringJob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SysRecurringJob",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobId = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false, comment: "任务唯一标识（JobId）"),
                    DisplayName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true, comment: "任务显示名"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "任务描述"),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "备注"),
                    Tag = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "分组标签"),
                    Cron = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false, comment: "Cron 表达式"),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    TimeoutSeconds = table.Column<int>(type: "int", nullable: false, comment: "执行超时（秒，预留）"),
                    MaxRetry = table.Column<int>(type: "int", nullable: false, comment: "失败最大重试次数（预留）"),
                    ArgsJson = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "任务参数（JSON）"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序号"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SysRecurringJob", x => x.Id);
                },
                comment: "周期任务配置");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "SysRecurringJob",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "SysRecurringJob",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "SysRecurringJob",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_SysRecurringJob_JobId",
                table: "SysRecurringJob",
                column: "JobId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SysRecurringJob");
        }
    }
}
