using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBFactory.Migrations
{
    /// <inheritdoc />
    public partial class AddResourceMap1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Resources",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(5944));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 2,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(6241));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 3,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(6432));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 6,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(6977));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 10,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(7156));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 20,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(7296));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 21,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(7424));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 23,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(7554));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 24,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(7711));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 25,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(7860));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 26,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(7991));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 27,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(8110));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 50,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(8239));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 51,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(8352));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 52,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(8470));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 53,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(8600));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 60,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(8729));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 61,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(8837));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 62,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(8962));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 63,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(9093));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 64,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(9224));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 70,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(9343));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 71,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(9447));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 72,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(9569));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 130,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(116));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 131,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(237));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 132,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(375));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 133,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(508));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 140,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(642));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 141,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(750));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 142,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(873));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 143,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(993));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 144,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(1111));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 145,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(1234));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 150,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(1365));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 151,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(1475));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 152,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(1602));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 153,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(1732));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 154,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(1866));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 155,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(1994));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 156,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(2146));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 157,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(2295));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 158,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(2456));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 159,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(2596));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 160,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(2778));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 161,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(2921));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 162,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(3062));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 163,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(3214));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 164,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(3363));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 165,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(3515));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 166,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(3664));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 167,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(3796));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 168,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(3948));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 169,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(4098));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 170,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(4245));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 171,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(4404));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 172,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(4556));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 173,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(4690));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 174,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(4835));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 175,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(5038));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 176,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(5183));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 177,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(5326));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 178,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(5471));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 179,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(5595));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 180,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(5735));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 181,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(5877));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 182,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(6018));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 183,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(6155));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 200,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(6625));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 201,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(6298));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 202,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(6436));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 203,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(6559));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 210,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(6688));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 211,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(6836));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 212,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(6961));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 213,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(7091));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 220,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(7217));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 221,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(7361));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 222,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(7499));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 300,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(6806));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 301,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(7631));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 302,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(7775));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 303,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(7986));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 304,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(8121));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 305,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(8254));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 306,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(8399));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 307,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(8529));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 308,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(8665));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 309,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(8798));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 310,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(8946));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 311,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(9075));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 312,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(9205));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 313,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(9356));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 314,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(9489));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 315,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(9627));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 316,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(9760));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 317,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 198, DateTimeKind.Local).AddTicks(9914));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 318,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 199, DateTimeKind.Local).AddTicks(46));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 319,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 199, DateTimeKind.Local).AddTicks(177));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 320,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 199, DateTimeKind.Local).AddTicks(366));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 321,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 199, DateTimeKind.Local).AddTicks(498));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 401,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 199, DateTimeKind.Local).AddTicks(625));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 402,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 199, DateTimeKind.Local).AddTicks(780));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 403,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 199, DateTimeKind.Local).AddTicks(917));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 501,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 199, DateTimeKind.Local).AddTicks(1051));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 502,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 199, DateTimeKind.Local).AddTicks(1199));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 503,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 199, DateTimeKind.Local).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 601,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(9689));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 602,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(9867));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 603,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 23, 33, 8, 197, DateTimeKind.Local).AddTicks(9987));

            migrationBuilder.CreateIndex(
                name: "IX_CourseResourceMaps_CourseId",
                table: "CourseResourceMaps",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseResourceMaps_ResourceId",
                table: "CourseResourceMaps",
                column: "ResourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseResourceMaps_Courses_CourseId",
                table: "CourseResourceMaps",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseResourceMaps_Resources_ResourceId",
                table: "CourseResourceMaps",
                column: "ResourceId",
                principalTable: "Resources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseResourceMaps_Courses_CourseId",
                table: "CourseResourceMaps");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseResourceMaps_Resources_ResourceId",
                table: "CourseResourceMaps");

            migrationBuilder.DropIndex(
                name: "IX_CourseResourceMaps_CourseId",
                table: "CourseResourceMaps");

            migrationBuilder.DropIndex(
                name: "IX_CourseResourceMaps_ResourceId",
                table: "CourseResourceMaps");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Resources");

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(4356));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 2,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(4616));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 3,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(4757));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 6,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(5182));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 10,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(5407));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 20,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(5627));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 21,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(5774));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 23,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(5910));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 24,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(6057));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 25,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(6199));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 26,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(6332));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 27,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(6454));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 50,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(6577));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 51,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(6685));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 52,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(6808));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 53,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(6933));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 60,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(318));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 61,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(460));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 62,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(589));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 63,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(719));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 64,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(848));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 70,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(978));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 71,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(1320));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 72,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(1455));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 130,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(8024));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 131,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(8153));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 132,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(8303));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 133,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(8434));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 140,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(8578));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 141,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(8694));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 142,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(8826));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 143,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(9631));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 144,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 145,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(1439));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 150,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(1593));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 151,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(1708));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 152,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(1833));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 153,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(2128));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 154,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(2317));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 155,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(2463));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 156,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(2889));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 157,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(3049));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 158,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(3301));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 159,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(3451));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 160,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(3598));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 161,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(3731));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 162,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(3876));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 163,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(4020));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 164,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(4169));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 165,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(4312));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 166,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(4457));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 167,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(4585));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 168,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(4732));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 169,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(4879));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 170,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(5025));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 171,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(5172));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 172,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(5375));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 173,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(5505));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 174,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(5724));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 175,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(5885));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 176,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(6038));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 177,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(6184));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 178,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(6334));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 179,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(6460));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 180,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(6607));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 181,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(6753));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 182,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(6893));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 183,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(7038));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 200,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(4896));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 201,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(7183));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 202,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(7332));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 203,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(7462));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 210,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(7593));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 211,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(7736));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 212,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(7921));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 213,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(8054));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 220,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(8187));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 221,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(8334));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 222,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(8462));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 300,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 782, DateTimeKind.Local).AddTicks(5033));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 301,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(8589));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 302,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(8730));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 303,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(8860));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 304,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(8990));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 305,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(9122));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 306,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(9265));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 307,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(9397));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 308,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(9526));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 309,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(9654));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 310,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(9796));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 311,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 784, DateTimeKind.Local).AddTicks(9926));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 312,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(52));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 313,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(196));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 314,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(399));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 315,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(525));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 316,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(651));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 317,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(792));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 318,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(922));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 319,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(1051));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 320,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(1178));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 321,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(1312));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 401,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(1442));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 402,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(1593));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 403,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(1728));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 501,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(1855));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 502,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(2002));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 503,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 785, DateTimeKind.Local).AddTicks(2130));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 601,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(1791));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 602,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(7741));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 603,
                column: "AddTime",
                value: new DateTime(2025, 12, 13, 16, 32, 42, 783, DateTimeKind.Local).AddTicks(7894));
        }
    }
}
