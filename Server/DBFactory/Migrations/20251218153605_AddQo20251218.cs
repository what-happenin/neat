using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBFactory.Migrations
{
    /// <inheritdoc />
    public partial class AddQo20251218 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FileAssets",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerUserId = table.Column<int>(type: "int", nullable: false, comment: "所有者用户ID（冗余以便查询）"),
                    StorageProvider = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false, comment: "存储提供者(Local/Oss等)"),
                    Path = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false, comment: "文件路径（相对/绝对）"),
                    Sha256 = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "文件哈希（SHA256）"),
                    Size = table.Column<long>(type: "bigint", nullable: false, comment: "字节大小"),
                    ContentType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "内容类型"),
                    MetaJson = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "扩展元数据（JSON）"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileAssets", x => x.Id);
                },
                comment: "通用文件资产");

            migrationBuilder.CreateTable(
                name: "JobItems",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobId = table.Column<long>(type: "bigint", nullable: false, comment: "所属任务ID"),
                    Status = table.Column<int>(type: "int", nullable: false, comment: "明细状态（Pending:待处理；Running:进行中；Succeeded:成功；Failed:失败；Skipped:跳过；Canceled:已取消）"),
                    PayloadJson = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "原始负载（JSON，如文件/段落信息）"),
                    ResultJson = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "处理结果（JSON）"),
                    IssuesJson = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "问题列表（JSON）"),
                    FinishedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "完成时间"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobItems", x => x.Id);
                },
                comment: "通用任务明细表");

            migrationBuilder.CreateTable(
                name: "Jobs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobCategory = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false, comment: "任务类别（如：QO）"),
                    Status = table.Column<int>(type: "int", nullable: false, comment: "任务状态（Pending:待处理；Running:进行中；Succeeded:全部成功；Failed:全部失败；PartiallySucceeded:部分成功；Canceled:已取消）"),
                    Total = table.Column<int>(type: "int", nullable: false, comment: "总项数"),
                    Succeeded = table.Column<int>(type: "int", nullable: false, comment: "成功项数"),
                    Failed = table.Column<int>(type: "int", nullable: false, comment: "失败项数"),
                    Progress = table.Column<int>(type: "int", nullable: false, comment: "进度百分比 0-100"),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "开始时间"),
                    FinishedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "完成时间"),
                    MetaJson = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "任务元数据（JSON）"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jobs", x => x.Id);
                },
                comment: "通用任务表");

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 416, DateTimeKind.Local).AddTicks(9730));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 2,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 416, DateTimeKind.Local).AddTicks(9967));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 3,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(99));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 6,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(743));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 10,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(870));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 20,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(970));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 21,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(1069));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 23,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(1165));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 24,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(1271));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 25,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(1376));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 26,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(1477));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 27,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(1570));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 50,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(1664));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 51,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(1754));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 52,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(1844));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 53,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(1936));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 60,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(2028));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 61,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(2108));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 62,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(2200));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 63,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(2294));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 64,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(2391));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 70,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(2486));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 71,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(2567));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 72,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(2662));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 130,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(3072));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 131,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(3162));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 132,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(3256));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 133,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(3350));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 140,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(3447));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 141,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(3528));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 142,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(3627));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 143,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(3722));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 144,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(3817));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 145,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(3910));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 146,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(4007));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 147,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(4088));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 148,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(4181));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 149,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(4275));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 150,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(4372));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 151,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(4454));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 152,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(4544));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 153,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(4638));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 154,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(4736));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 155,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(4835));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 156,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(4942));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 157,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(5049));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 158,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(5166));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 159,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(5270));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 160,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(5374));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 161,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(5466));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 162,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(5629));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 163,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(5730));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 164,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(5837));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 165,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(5939));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 166,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(6040));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 167,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(6130));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 168,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(6236));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 169,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(6337));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 170,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(6439));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 171,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(6544));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 172,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(6650));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 173,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(6742));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 174,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(6844));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 175,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(6946));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 176,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(7047));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 177,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(7151));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 178,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(7255));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 179,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(7344));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 180,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(7444));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 181,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(7548));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 182,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(7654));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 183,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(7758));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 200,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(396));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 201,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(7859));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 202,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(7961));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 203,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(8060));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 210,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(8155));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 211,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(8254));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 212,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(8353));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 213,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(8447));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 220,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(8541));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 221,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(8643));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 222,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(8734));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 300,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(609));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 301,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(8824));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 302,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(8925));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 303,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(9021));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 304,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(9115));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 305,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(9206));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 306,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(9308));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 307,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(9400));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 308,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(9489));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 309,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(9579));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 310,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(9686));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 311,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(9810));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 312,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(9905));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 313,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(4));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 314,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(97));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 315,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(189));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 316,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(280));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 317,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(382));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 318,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(471));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 319,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(565));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 320,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(705));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 321,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(859));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 401,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(950));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 402,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(1057));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 403,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(1147));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 501,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(1239));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 502,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(1345));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 503,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 418, DateTimeKind.Local).AddTicks(1437));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 601,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(2757));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 602,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(2881));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 603,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 23, 36, 4, 417, DateTimeKind.Local).AddTicks(2974));

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "FileAssets",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "FileAssets",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_FileAsset_OwnerUserId",
                table: "FileAssets",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FileAsset_Sha256",
                table: "FileAssets",
                column: "Sha256");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "FileAssets",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "FileAssets",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "JobItems",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "JobItems",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "JobItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_JobItem_JobId",
                table: "JobItems",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "JobItems",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Jobs",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Jobs",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Jobs",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Job_JobCategory",
                table: "Jobs",
                column: "JobCategory");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Jobs",
                column: "OrgId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FileAssets");

            migrationBuilder.DropTable(
                name: "JobItems");

            migrationBuilder.DropTable(
                name: "Jobs");

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(7175));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 2,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(7456));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 3,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(7592));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 6,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(7993));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 10,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(8129));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 20,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(8233));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 21,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(8334));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 23,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(8435));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 24,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(8547));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 25,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(8679));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 26,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(8780));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 27,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(8873));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 50,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(8963));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 51,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(9055));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 52,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(9148));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 53,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(9245));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 60,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(9336));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 61,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(9420));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 62,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(9516));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 63,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(9616));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 64,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(9714));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 70,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(9871));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 71,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(9958));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 72,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(56));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 130,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(485));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 131,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(572));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 132,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(670));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 133,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(769));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 140,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(864));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 141,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(950));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 142,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(1049));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 143,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(1143));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 144,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(1240));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 145,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(1337));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 146,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(1435));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 147,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(1520));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 148,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(1718));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 149,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(1842));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 150,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(1945));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 151,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(2030));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 152,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(2129));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 153,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(2225));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 154,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(2324));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 155,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(2424));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 156,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(2537));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 157,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(2646));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 158,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(2762));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 159,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(2870));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 160,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(2979));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 161,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(3077));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 162,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(3181));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 163,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(3289));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 164,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(3397));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 165,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(3504));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 166,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(3647));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 167,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(3741));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 168,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(3850));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 169,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(3954));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 170,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(4060));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 171,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(4167));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 172,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(4276));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 173,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(4372));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 174,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(4479));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 175,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(4587));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 176,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(4692));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 177,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(4797));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 178,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(4907));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 179,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(4999));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 180,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(5102));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 181,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(5247));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 182,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(5357));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 183,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(5466));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 200,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(7728));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 201,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(5574));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 202,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(5681));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 203,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(5777));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 210,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(5875));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 211,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(5979));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 212,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(6076));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 213,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(6168));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 220,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(6262));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 221,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(6368));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 222,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(6463));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 300,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 34, DateTimeKind.Local).AddTicks(7864));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 301,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(6559));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 302,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(6664));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 303,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(6762));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 304,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(7612));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 305,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(7799));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 306,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(7947));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 307,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(8631));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 308,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(8795));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 309,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(8951));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 310,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(9130));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 311,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(9264));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 312,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(9406));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 313,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(9520));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 314,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(9641));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 315,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(9764));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 316,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(9882));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 317,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 36, DateTimeKind.Local).AddTicks(38));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 318,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 36, DateTimeKind.Local).AddTicks(161));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 319,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 36, DateTimeKind.Local).AddTicks(293));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 320,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 36, DateTimeKind.Local).AddTicks(414));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 321,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 36, DateTimeKind.Local).AddTicks(567));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 401,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 36, DateTimeKind.Local).AddTicks(812));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 402,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 36, DateTimeKind.Local).AddTicks(988));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 403,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 36, DateTimeKind.Local).AddTicks(1104));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 501,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 36, DateTimeKind.Local).AddTicks(1204));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 502,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 36, DateTimeKind.Local).AddTicks(1315));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 503,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 36, DateTimeKind.Local).AddTicks(1408));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 601,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(158));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 602,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(290));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 603,
                column: "AddTime",
                value: new DateTime(2025, 12, 18, 16, 54, 15, 35, DateTimeKind.Local).AddTicks(386));
        }
    }
}
