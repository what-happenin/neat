using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddOAuthUniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_OAuthProvider_Provider_Type",
                table: "OAuthProvider",
                columns: new[] { "Provider", "Type" },
                unique: true,
                filter: "[Provider] IS NOT NULL AND [Type] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthLoginRecord_Provider_OpenId",
                table: "OAuthLoginRecord",
                columns: new[] { "Provider", "OpenId" },
                unique: true,
                filter: "[Provider] IS NOT NULL AND [OpenId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OAuthProvider_Provider_Type",
                table: "OAuthProvider");

            migrationBuilder.DropIndex(
                name: "IX_OAuthLoginRecord_Provider_OpenId",
                table: "OAuthLoginRecord");
        }
    }
}
