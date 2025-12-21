using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBFactory.Migrations
{
    /// <inheritdoc />
    public partial class AddDataScopeFields20251218 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "TestPaperStrategies",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "TestPaperSection",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "TestPaperSection",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "TestPapers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "TestPapers",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "TestPaperQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "TestPaperQuestions",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "Resources",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "Resources",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "Quizzes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "Quizzes",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "Questions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "Questions",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "QuestionCategories",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "QuestionCategories",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "QuestionBanks",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "QuestionBanks",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "Courses",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "Courses",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "CourseResourceMaps",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "CourseResourceMaps",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "CourseCategories",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "CourseCategories",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "Contents",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "Contents",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "Chapters",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "Chapters",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "AnswerSheets",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "AnswerSheets",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "CreateId",
                table: "AnswerSheetItems",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "创建人ID（数据拥有者）");

            migrationBuilder.AddColumn<int>(
                name: "OrgId",
                table: "AnswerSheetItems",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）");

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

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsSystem", "Name", "NormalizedName", "RoleType", "Title" },
                values: new object[] { 8, null, (byte)1, "User", "User", (byte)3, "普通用户" });

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "TestPaperStrategies",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "TestPaperStrategies",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "TestPaperSection",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "TestPaperSection",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "TestPapers",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "TestPapers",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "TestPaperQuestions",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "TestPaperQuestions",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Resources",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Resources",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Quizzes",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Quizzes",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Questions",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Questions",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "QuestionCategories",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "QuestionCategories",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "QuestionBanks",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "QuestionBanks",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Courses",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Courses",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "CourseResourceMaps",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "CourseResourceMaps",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "CourseCategories",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "CourseCategories",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Contents",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Contents",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Chapters",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Chapters",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "AnswerSheets",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "AnswerSheets",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "AnswerSheetItems",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "AnswerSheetItems",
                column: "OrgId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "TestPaperStrategies");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "TestPaperStrategies");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "TestPaperSection");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "TestPaperSection");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "TestPapers");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "TestPapers");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "TestPaperQuestions");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "TestPaperQuestions");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "Resources");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "Resources");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "Quizzes");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "Quizzes");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "Questions");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "Questions");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "QuestionCategories");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "QuestionCategories");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "QuestionBanks");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "QuestionBanks");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "CourseResourceMaps");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "CourseResourceMaps");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "CourseCategories");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "CourseCategories");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "Contents");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "Contents");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "Chapters");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "Chapters");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "AnswerSheets");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "AnswerSheets");

            migrationBuilder.DropIndex(
                name: "IX_CreateId",
                table: "AnswerSheetItems");

            migrationBuilder.DropIndex(
                name: "IX_OrgId",
                table: "AnswerSheetItems");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "TestPaperStrategies");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "TestPaperStrategies");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "TestPaperSection");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "TestPaperSection");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "TestPapers");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "TestPapers");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "TestPaperQuestions");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "TestPaperQuestions");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "Resources");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "Resources");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "QuestionCategories");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "QuestionCategories");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "QuestionBanks");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "QuestionBanks");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "CourseResourceMaps");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "CourseResourceMaps");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "CourseCategories");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "CourseCategories");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "Contents");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "Contents");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "Chapters");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "Chapters");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "AnswerSheets");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "AnswerSheets");

            migrationBuilder.DropColumn(
                name: "CreateId",
                table: "AnswerSheetItems");

            migrationBuilder.DropColumn(
                name: "OrgId",
                table: "AnswerSheetItems");

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(4086));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 2,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(4340));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 3,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(4478));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 6,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(4883));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 10,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(5017));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 20,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(5122));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 21,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(5223));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 23,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(5322));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 24,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(5433));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 25,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(5537));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 26,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(5639));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 27,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(5730));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 50,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(5822));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 51,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(5907));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 52,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(5999));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 53,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(6094));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 60,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(6190));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 61,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(6281));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 62,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(6372));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 63,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(6465));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 64,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(6565));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 70,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(6668));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 71,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(6751));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 72,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(6849));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 130,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(7266));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 131,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(7407));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 132,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(7512));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 133,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(7613));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 140,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(7710));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 141,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(7798));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 142,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(7899));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 143,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(7996));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 144,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(8091));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 145,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(8183));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 146,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(8283));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 147,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(8368));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 148,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(8464));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 149,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(8558));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 150,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(8656));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 151,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(8781));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 152,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(8880));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 153,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(8976));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 154,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(9080));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 155,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(9179));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 156,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(9286));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 157,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(9392));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 158,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(9500));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 159,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(9604));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 160,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(9712));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 161,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(9819));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 162,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(9923));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 163,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(31));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 164,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(142));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 165,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(248));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 166,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(354));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 167,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(449));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 168,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(560));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 169,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(700));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 170,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(803));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 171,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(911));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 172,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(1018));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 173,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(1111));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 174,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(1216));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 175,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(1325));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 176,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(1433));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 177,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(1541));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 178,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(1649));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 179,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(1740));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 180,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(1845));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 181,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(1954));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 182,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(2065));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 183,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(2199));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 200,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(4611));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 201,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(2305));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 202,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(2412));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 203,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(2509));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 210,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(2603));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 211,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(2706));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 212,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(2804));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 213,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(2897));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 220,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(2991));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 221,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(3103));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 222,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(3196));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 300,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(4746));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 301,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(3290));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 302,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(3393));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 303,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(3493));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 304,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(3588));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 305,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(3680));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 306,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(3783));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 307,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(3879));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 308,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(3999));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 309,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(4092));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 310,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(4198));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 311,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(4293));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 312,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(4388));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 313,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(4489));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 314,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(4587));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 315,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(4683));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 316,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(4777));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 317,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(4877));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 318,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(4974));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 319,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(5071));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 320,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(5163));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 321,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(5262));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 401,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(5354));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 402,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(5465));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 403,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(5561));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 501,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(5686));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 502,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(5794));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 503,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 465, DateTimeKind.Local).AddTicks(5887));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 601,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(6946));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 602,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(7077));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 603,
                column: "AddTime",
                value: new DateTime(2025, 12, 17, 18, 39, 57, 464, DateTimeKind.Local).AddTicks(7170));
        }
    }
}
