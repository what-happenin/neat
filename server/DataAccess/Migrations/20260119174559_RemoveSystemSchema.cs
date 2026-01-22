using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSystemSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "UserToken",
                schema: "system",
                newName: "UserToken");

            migrationBuilder.RenameTable(
                name: "UserRole",
                schema: "system",
                newName: "UserRole");

            migrationBuilder.RenameTable(
                name: "UserLogin",
                schema: "system",
                newName: "UserLogin");

            migrationBuilder.RenameTable(
                name: "UserClaim",
                schema: "system",
                newName: "UserClaim");

            migrationBuilder.RenameTable(
                name: "User",
                schema: "system",
                newName: "User");

            migrationBuilder.RenameTable(
                name: "SitePayment",
                schema: "system",
                newName: "SitePayment");

            migrationBuilder.RenameTable(
                name: "SiteOAuthLogin",
                schema: "system",
                newName: "SiteOAuthLogin");

            migrationBuilder.RenameTable(
                name: "SiteOAuth",
                schema: "system",
                newName: "SiteOAuth");

            migrationBuilder.RenameTable(
                name: "SiteDomain",
                schema: "system",
                newName: "SiteDomain");

            migrationBuilder.RenameTable(
                name: "SiteChannelField",
                schema: "system",
                newName: "SiteChannelField");

            migrationBuilder.RenameTable(
                name: "Site",
                schema: "system",
                newName: "Site");

            migrationBuilder.RenameTable(
                name: "RoleClaim",
                schema: "system",
                newName: "RoleClaim");

            migrationBuilder.RenameTable(
                name: "Role",
                schema: "system",
                newName: "Role");

            migrationBuilder.RenameTable(
                name: "Payment",
                schema: "system",
                newName: "Payment");

            migrationBuilder.RenameTable(
                name: "NotifyTemplate",
                schema: "system",
                newName: "NotifyTemplate");

            migrationBuilder.RenameTable(
                name: "Menu",
                schema: "system",
                newName: "Menu");

            migrationBuilder.RenameTable(
                name: "JobItem",
                schema: "system",
                newName: "JobItem");

            migrationBuilder.RenameTable(
                name: "Job",
                schema: "system",
                newName: "Job");

            migrationBuilder.RenameTable(
                name: "FileAsset",
                schema: "system",
                newName: "FileAsset");

            migrationBuilder.RenameTable(
                name: "Config",
                schema: "system",
                newName: "Config");

            migrationBuilder.RenameTable(
                name: "Channel",
                schema: "system",
                newName: "Channel");

            migrationBuilder.RenameTable(
                name: "Area",
                schema: "system",
                newName: "Area");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "UserToken",
                newName: "UserToken",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "UserRole",
                newName: "UserRole",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "UserLogin",
                newName: "UserLogin",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "UserClaim",
                newName: "UserClaim",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "User",
                newName: "User",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "SitePayment",
                newName: "SitePayment",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "SiteOAuthLogin",
                newName: "SiteOAuthLogin",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "SiteOAuth",
                newName: "SiteOAuth",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "SiteDomain",
                newName: "SiteDomain",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "SiteChannelField",
                newName: "SiteChannelField",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "Site",
                newName: "Site",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "RoleClaim",
                newName: "RoleClaim",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "Role",
                newName: "Role",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "Payment",
                newName: "Payment",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "NotifyTemplate",
                newName: "NotifyTemplate",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "Menu",
                newName: "Menu",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "JobItem",
                newName: "JobItem",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "Job",
                newName: "Job",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "FileAsset",
                newName: "FileAsset",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "Config",
                newName: "Config",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "Channel",
                newName: "Channel",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "Area",
                newName: "Area",
                newSchema: "system");
        }
    }
}
