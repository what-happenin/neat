using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DBFactory.Migrations
{
    /// <inheritdoc />
    public partial class AddQuestionbank1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QuestionBanks",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CourseId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Cover = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    QuestionCount = table.Column<int>(type: "int", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionBanks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuestionCategories",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    QuestionBankId = table.Column<long>(type: "bigint", nullable: false),
                    CourseId = table.Column<long>(type: "bigint", nullable: true),
                    Level = table.Column<int>(type: "int", nullable: false),
                    Path = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    QuestionCount = table.Column<int>(type: "int", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Content = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Options = table.Column<string>(type: "text", nullable: true),
                    Answer = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Explanation = table.Column<string>(type: "text", nullable: true),
                    Difficulty = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    CategoryId = table.Column<long>(type: "bigint", nullable: false),
                    CourseId = table.Column<long>(type: "bigint", nullable: false),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Tags = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UsageCount = table.Column<int>(type: "int", nullable: false),
                    CorrectRate = table.Column<decimal>(type: "decimal(5,4)", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(1869));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 2,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(2144));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 3,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(2298));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 6,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(2724));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 10,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(2870));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 20,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(2980));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 21,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(3086));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 23,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(3191));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 24,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(3314));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 25,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(3476));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 26,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(3588));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 27,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(3696));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 50,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(3806));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 51,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(3904));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 52,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(4018));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 53,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(4130));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 60,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(4232));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 61,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(4320));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 62,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(4419));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 63,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(4522));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 64,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(4635));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 70,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(4740));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 71,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(4825));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 72,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(4924));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 130,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(5356));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 131,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(5485));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 132,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(5594));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 133,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(5696));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 140,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(5809));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 141,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(5909));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 142,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(6026));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 143,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(6142));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 144,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(6245));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 145,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(6355));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 150,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(6467));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 151,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(6555));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 152,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(6653));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 153,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(6763));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 154,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(6872));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 155,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(6984));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 156,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(7107));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 157,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(7235));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 158,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(7406));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 159,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(7532));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 160,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(7658));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 161,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(7767));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 162,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(7884));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 163,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(8002));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 164,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(8131));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 165,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(8258));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 166,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(8384));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 167,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(8495));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 168,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(8615));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 169,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(8731));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 170,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(8848));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 171,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(8965));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 172,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(9081));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 173,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(9181));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 174,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(9295));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 175,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(9477));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 176,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(9594));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 177,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(9709));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 178,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(9831));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 179,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(9936));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 180,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(51));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 181,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(175));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 182,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(293));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 183,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(451));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 200,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(2439));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 201,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(574));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 202,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(704));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 203,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(820));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 210,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(934));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 211,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(1058));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 212,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(1174));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 213,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(1334));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 220,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(1449));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 221,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(1576));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 222,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(1682));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 300,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(2581));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 301,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(1794));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 302,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(1922));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 303,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(2047));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 304,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(2159));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 305,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(2270));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 306,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(2393));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 307,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(2496));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 308,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(2603));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 309,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(2712));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 310,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(2832));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 311,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(2948));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 312,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(3055));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 313,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(3174));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 314,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(3321));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 315,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(3427));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 316,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(3534));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 317,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(3655));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 318,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(3767));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 319,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(3876));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 320,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(3978));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 321,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(4083));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 401,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(4185));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 402,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(4313));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 403,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(4423));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 501,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(4529));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 502,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(4653));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 503,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 198, DateTimeKind.Local).AddTicks(4765));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 601,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(5026));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 602,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(5156));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 603,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 22, 52, 42, 197, DateTimeKind.Local).AddTicks(5255));

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsSystem", "Name", "NormalizedName", "RoleType", "Title" },
                values: new object[,]
                {
                    { 4, null, (byte)1, "SchoolAdmin", "SCHOOLADMIN", (byte)1, "学校管理员" },
                    { 5, null, (byte)1, "Teacher", "TEACHER", (byte)1, "教师" },
                    { 6, null, (byte)1, "AssistantTeacher", "ASSISTANTTEACHER", (byte)1, "助教" },
                    { 7, null, (byte)1, "Student", "STUDENT", (byte)0, "学生" }
                });

            migrationBuilder.UpdateData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "Company", "Copyright", "Crod", "Email", "SeoKeyword", "SeoTitle", "Tel" },
                values: new object[] { "xxx-3幢303室", "xxx有限公司", "版权所有 © 2009-2024 xxx软件有限公司 All Rights Reserved.", "浙ICP备xxxx298号", "info@cms.net", "CMS系统,ASP.NETCore开源,开源CMS,网站管理系统,互联网开发", "网站管理系统 - 开源cms_NetCore开源cms_vue开源cms", "13805791000" });

            migrationBuilder.UpdateData(
                table: "sysconfig",
                keyColumn: "Id",
                keyValue: 1,
                column: "JsonData",
                value: "{\"WebName\":\"cms内容管理系统\",\"WebCompany\":\"xxx软件有限公司\",\"WebAddress\":\"广东xxx街道\"}");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "NormalizedEmail", "PhoneNumber" },
                values: new object[] { "info@cms.net", "INFO@CMS.NET", "13800222000" });

            migrationBuilder.CreateIndex(
                name: "IX_QuestionBanks_CourseId",
                table: "QuestionBanks",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionCategories_CourseId",
                table: "QuestionCategories",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionCategories_ParentId",
                table: "QuestionCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionCategories_QuestionBankId",
                table: "QuestionCategories",
                column: "QuestionBankId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_CategoryId",
                table: "Questions",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_CourseId",
                table: "Questions",
                column: "CourseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuestionBanks");

            migrationBuilder.DropTable(
                name: "QuestionCategories");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DeleteData(
                table: "roles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "roles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "roles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "roles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(4962));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 2,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(5309));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 3,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(5534));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 6,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(6037));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 10,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(6201));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 20,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(6330));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 21,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(6450));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 23,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(6568));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 24,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(6694));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 25,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(6908));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 26,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(7038));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 27,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(7152));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 50,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(7273));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 51,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(7382));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 52,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(7496));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 53,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(7609));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 60,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(7721));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 61,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(7824));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 62,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(7934));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 63,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(8062));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 64,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(8179));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 70,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(8293));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 71,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(8394));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 72,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(8545));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 130,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(9078));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 131,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(9233));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 132,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(9365));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 133,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(9477));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 140,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(9593));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 141,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(9693));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 142,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(9812));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 143,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(9921));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 144,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(35));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 145,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(149));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 150,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(261));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 151,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(357));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 152,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(471));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 153,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(580));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 154,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(699));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 155,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(813));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 156,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(934));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 157,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(1051));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 158,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(1236));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 159,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(1361));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 160,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(1495));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 161,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(1615));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 162,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(1748));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 163,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(1874));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 164,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(2000));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 165,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(2126));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 166,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(2255));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 167,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(2370));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 168,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(2509));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 169,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(2641));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 170,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(2773));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 171,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(2913));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 172,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(3050));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 173,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(3167));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 174,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 175,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(3470));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 176,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(3608));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 177,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(3742));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 178,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(3882));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 179,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(4045));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 180,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(4187));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 181,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(4324));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 182,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(4459));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 183,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(4591));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 200,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(5702));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 201,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(4725));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 202,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(4854));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 203,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(4973));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 210,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(5092));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 211,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(5221));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 212,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(5409));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 213,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(5527));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 220,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(5648));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 221,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(5785));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 222,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(5898));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 300,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(5870));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 301,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(6018));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 302,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(6145));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 303,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(6265));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 304,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(6382));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 305,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(6498));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 306,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(6629));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 307,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(6747));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 308,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(6864));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 309,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(6976));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 310,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(7103));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 311,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(7212));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 312,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(7330));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 313,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(7458));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 314,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(7625));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 315,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(7742));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 316,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(7855));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 317,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(7991));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 318,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(8106));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 319,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(8228));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 320,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(8346));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 321,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(8472));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 401,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(8592));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 402,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(8731));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 403,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(8851));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 501,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(8967));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 502,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(9106));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 503,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 581, DateTimeKind.Local).AddTicks(9219));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 601,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(8675));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 602,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(8850));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 603,
                column: "AddTime",
                value: new DateTime(2025, 12, 10, 21, 8, 18, 580, DateTimeKind.Local).AddTicks(8963));

            migrationBuilder.UpdateData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "Company", "Copyright", "Crod", "Email", "SeoKeyword", "SeoTitle", "Tel" },
                values: new object[] { "深圳市宝安区西乡街道九围新村4区217-3幢303室", "深圳市动力启航软件有限公司", "版权所有 © 2009-2024 深圳市动力启航软件有限公司 All Rights Reserved.", "粤ICP备11064298号", "info@dtcms.net", "动力启航,DTCMS系统,ASP.NETCore开源,开源CMS,网站管理系统,互联网开发", "DTcms网站管理系统 - 动力启航_开源cms_NetCore开源cms_vue开源cms", "13800138000" });

            migrationBuilder.UpdateData(
                table: "sysconfig",
                keyColumn: "Id",
                keyValue: 1,
                column: "JsonData",
                value: "{\"WebName\":\"DTcms内容管理系统\",\"WebCompany\":\"深圳市动力启航软件有限公司\",\"WebAddress\":\"广东省深圳市宝安区西乡街道\"}");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "NormalizedEmail", "PhoneNumber" },
                values: new object[] { "info@dtcms.net", "INFO@DTCMS.NET", "13800138000" });
        }
    }
}
