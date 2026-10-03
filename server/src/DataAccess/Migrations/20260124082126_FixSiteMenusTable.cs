using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FixSiteMenusTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Menu",
                table: "Menu");

            migrationBuilder.RenameTable(
                name: "Menu",
                newName: "SiteMenus");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SiteMenus",
                table: "SiteMenus",
                column: "Id");

            migrationBuilder.Sql("TRUNCATE TABLE [SiteMenus]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SiteMenus",
                table: "SiteMenus");

            migrationBuilder.RenameTable(
                name: "SiteMenus",
                newName: "Menu");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Menu",
                table: "Menu",
                column: "Id");
        }
    }
}
