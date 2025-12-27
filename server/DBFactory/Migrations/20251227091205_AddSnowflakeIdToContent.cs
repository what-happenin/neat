using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBFactory.Migrations
{
    /// <inheritdoc />
    public partial class AddSnowflakeIdToContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "SnowId",
                table: "Contents",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                comment: "业务唯一ID (Snowflake)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SnowId",
                table: "Contents");
        }
    }
}
