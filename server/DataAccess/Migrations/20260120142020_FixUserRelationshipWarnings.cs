using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FixUserRelationshipWarnings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttachRecord_User_UserId",
                schema: "member",
                table: "AttachRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_BalanceRecord_User_UserId",
                schema: "member",
                table: "BalanceRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_Comment_User_UserId",
                schema: "article",
                table: "Comment");

            migrationBuilder.DropForeignKey(
                name: "FK_Like_User_UserId",
                schema: "article",
                table: "Like");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "article",
                table: "Like",
                type: "int",
                nullable: true,
                comment: "所属用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "所属用户ID");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "article",
                table: "Comment",
                type: "int",
                nullable: true,
                comment: "评论用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "评论用户ID");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "member",
                table: "BalanceRecord",
                type: "int",
                nullable: true,
                comment: "所属用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "所属用户ID");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "member",
                table: "AttachRecord",
                type: "int",
                nullable: true,
                comment: "所属用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "所属用户ID");

            migrationBuilder.AddForeignKey(
                name: "FK_AttachRecord_User_UserId",
                schema: "member",
                table: "AttachRecord",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BalanceRecord_User_UserId",
                schema: "member",
                table: "BalanceRecord",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Comment_User_UserId",
                schema: "article",
                table: "Comment",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Like_User_UserId",
                schema: "article",
                table: "Like",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttachRecord_User_UserId",
                schema: "member",
                table: "AttachRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_BalanceRecord_User_UserId",
                schema: "member",
                table: "BalanceRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_Comment_User_UserId",
                schema: "article",
                table: "Comment");

            migrationBuilder.DropForeignKey(
                name: "FK_Like_User_UserId",
                schema: "article",
                table: "Like");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "article",
                table: "Like",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "所属用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "所属用户ID");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "article",
                table: "Comment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "评论用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "评论用户ID");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "member",
                table: "BalanceRecord",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "所属用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "所属用户ID");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "member",
                table: "AttachRecord",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "所属用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "所属用户ID");

            migrationBuilder.AddForeignKey(
                name: "FK_AttachRecord_User_UserId",
                schema: "member",
                table: "AttachRecord",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BalanceRecord_User_UserId",
                schema: "member",
                table: "BalanceRecord",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Comment_User_UserId",
                schema: "article",
                table: "Comment",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Like_User_UserId",
                schema: "article",
                table: "Like",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
