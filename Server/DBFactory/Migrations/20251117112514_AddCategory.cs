using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBFactory.Migrations
{
    /// <inheritdoc />
    public partial class AddCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CourseCategory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ShowInNav = table.Column<bool>(type: "bit", nullable: false),
                    CourseCount = table.Column<int>(type: "int", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    Level = table.Column<int>(type: "int", nullable: false),
                    Path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Cover = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Enable = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    ExtendedProperties = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseCategory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseCategory_CourseCategory_ParentId",
                        column: x => x.ParentId,
                        principalTable: "CourseCategory",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Course",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Summary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Cover = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsRecommended = table.Column<bool>(type: "bit", nullable: false),
                    IsHot = table.Column<bool>(type: "bit", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OriginalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsFree = table.Column<bool>(type: "bit", nullable: false),
                    MaxStudents = table.Column<int>(type: "int", nullable: true),
                    CurrentStudents = table.Column<int>(type: "int", nullable: false),
                    EstimatedHours = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RegistrationDeadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Rating = table.Column<decimal>(type: "decimal(3,2)", nullable: true),
                    ReviewCount = table.Column<int>(type: "int", nullable: false),
                    ViewCount = table.Column<int>(type: "int", nullable: false),
                    FavoriteCount = table.Column<int>(type: "int", nullable: false),
                    InstructorId = table.Column<long>(type: "bigint", nullable: true),
                    CategoryId = table.Column<long>(type: "bigint", nullable: true),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: true),
                    CourseCategoryId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Course", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Course_CourseCategory_CourseCategoryId",
                        column: x => x.CourseCategoryId,
                        principalTable: "CourseCategory",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(2876));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 2,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(3198));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 3,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(3389));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 6,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(3614));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 10,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(3774));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 20,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(3897));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 21,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(4020));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 23,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(4134));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 24,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(4261));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 25,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(4373));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 26,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(4542));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 27,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(4668));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 50,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(4826));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 51,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(4920));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 52,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(5032));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 53,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(5140));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 60,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(5249));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 61,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(5346));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 62,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(5464));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 63,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(5622));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 64,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(5734));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 70,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(5846));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 71,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(5942));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 72,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(6053));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 130,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(6162));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 131,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(6260));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 132,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(6369));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 133,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(6503));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 140,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(6688));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 141,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(6789));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 142,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(6930));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 143,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(7047));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 144,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(7177));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 145,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(7294));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 150,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(7406));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 151,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(7503));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 152,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(7623));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 153,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(7734));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 154,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(7848));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 155,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(7964));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 156,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(8090));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 157,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(8214));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 158,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(8340));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 159,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(8469));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 160,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(8599));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 161,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(8708));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 162,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(8836));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 163,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(9000));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 164,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(9127));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 165,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(9251));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 166,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(9383));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 167,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(9495));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 168,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(9622));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 169,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(9792));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 170,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 0, DateTimeKind.Local).AddTicks(9938));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 171,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(65));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 172,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(195));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 173,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(309));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 174,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(436));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 175,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(565));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 176,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(693));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 177,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(874));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 178,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(1006));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 179,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(1122));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 180,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(1267));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 181,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(1403));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 182,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(1531));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 183,
                column: "AddTime",
                value: new DateTime(2025, 11, 17, 19, 25, 14, 1, DateTimeKind.Local).AddTicks(1661));

            migrationBuilder.CreateIndex(
                name: "IX_Course_CourseCategoryId",
                table: "Course",
                column: "CourseCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseCategory_ParentId",
                table: "CourseCategory",
                column: "ParentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Course");

            migrationBuilder.DropTable(
                name: "CourseCategory");

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(4902));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 2,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(5175));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 3,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(5327));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 6,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(5457));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 10,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(5584));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 20,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(5683));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 21,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(5783));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 23,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(5880));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 24,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(5981));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 25,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(6072));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 26,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(6175));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 27,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(6270));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 50,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(6408));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 51,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(6488));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 52,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(6578));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 53,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(6684));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 60,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(6791));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 61,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(6871));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 62,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(6963));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 63,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(7057));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 64,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(7148));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 70,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(7237));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 71,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(7317));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 72,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(7404));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 130,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(7495));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 131,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(7571));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 132,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(7661));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 133,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(7752));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 140,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(7842));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 141,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(7920));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 142,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(8044));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 143,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(8140));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 144,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(8244));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 145,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(8339));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 150,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(8429));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 151,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(8508));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 152,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(8602));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 153,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(8696));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 154,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(8786));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 155,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(8879));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 156,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(8985));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 157,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(9092));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 158,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(9194));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 159,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(9299));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 160,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(9404));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 161,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(9496));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 162,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(9601));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 163,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(9736));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 164,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(9840));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 165,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 64, DateTimeKind.Local).AddTicks(9943));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 166,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(52));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 167,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(141));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 168,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(240));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 169,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(344));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 170,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(447));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 171,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(551));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 172,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(656));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 173,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(751));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 174,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(855));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 175,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(959));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 176,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(1062));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 177,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(1165));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 178,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(1271));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 179,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(1365));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 180,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(1514));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 181,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(1621));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 182,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(1724));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 183,
                column: "AddTime",
                value: new DateTime(2025, 11, 15, 18, 45, 26, 65, DateTimeKind.Local).AddTicks(1830));
        }
    }
}
