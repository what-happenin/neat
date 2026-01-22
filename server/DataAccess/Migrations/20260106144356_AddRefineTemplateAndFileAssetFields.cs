using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddRefineTemplateAndFileAssetFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileExtension",
                schema: "system",
                table: "FileAsset",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true,
                comment: "文件扩展名");

            migrationBuilder.AddColumn<string>(
                name: "OriginalName",
                schema: "system",
                table: "FileAsset",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                comment: "原始文件名");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileExtension",
                schema: "system",
                table: "FileAsset");

            migrationBuilder.DropColumn(
                name: "OriginalName",
                schema: "system",
                table: "FileAsset");
        }
    }
}
