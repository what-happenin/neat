using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FixUserIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Member_User_UserId",
                schema: "member",
                table: "Member");

            migrationBuilder.DropForeignKey(
                name: "FK_Message_User_UserId",
                schema: "member",
                table: "Message");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderPayments_User_UserId",
                schema: "order",
                table: "OrderPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_PointRecord_User_UserId",
                schema: "member",
                table: "PointRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_Recharge_User_UserId",
                schema: "member",
                table: "Recharge");

            migrationBuilder.DropForeignKey(
                name: "FK_SiteOAuthLogin_User_UserId",
                table: "SiteOAuthLogin");

            migrationBuilder.DropIndex(
                name: "IX_Member_UserId",
                schema: "member",
                table: "Member");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "SiteOAuthLogin",
                type: "int",
                nullable: true,
                comment: "所属用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "所属用户ID");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "member",
                table: "Recharge",
                type: "int",
                nullable: true,
                comment: "所属用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "所属用户ID");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "member",
                table: "PointRecord",
                type: "int",
                nullable: true,
                comment: "所属用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "所属用户ID");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "order",
                table: "OrderPayments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "member",
                table: "Message",
                type: "int",
                nullable: true,
                comment: "接收用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "接收用户ID");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "member",
                table: "Member",
                type: "int",
                nullable: true,
                comment: "所属用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "所属用户ID");

            migrationBuilder.CreateIndex(
                name: "IX_Member_UserId",
                schema: "member",
                table: "Member",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Member_User_UserId",
                schema: "member",
                table: "Member",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Message_User_UserId",
                schema: "member",
                table: "Message",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderPayments_User_UserId",
                schema: "order",
                table: "OrderPayments",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PointRecord_User_UserId",
                schema: "member",
                table: "PointRecord",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Recharge_User_UserId",
                schema: "member",
                table: "Recharge",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SiteOAuthLogin_User_UserId",
                table: "SiteOAuthLogin",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Member_User_UserId",
                schema: "member",
                table: "Member");

            migrationBuilder.DropForeignKey(
                name: "FK_Message_User_UserId",
                schema: "member",
                table: "Message");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderPayments_User_UserId",
                schema: "order",
                table: "OrderPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_PointRecord_User_UserId",
                schema: "member",
                table: "PointRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_Recharge_User_UserId",
                schema: "member",
                table: "Recharge");

            migrationBuilder.DropForeignKey(
                name: "FK_SiteOAuthLogin_User_UserId",
                table: "SiteOAuthLogin");

            migrationBuilder.DropIndex(
                name: "IX_Member_UserId",
                schema: "member",
                table: "Member");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "SiteOAuthLogin",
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
                table: "Recharge",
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
                table: "PointRecord",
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
                schema: "order",
                table: "OrderPayments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "member",
                table: "Message",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "接收用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "接收用户ID");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                schema: "member",
                table: "Member",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "所属用户ID",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "所属用户ID");

            migrationBuilder.CreateIndex(
                name: "IX_Member_UserId",
                schema: "member",
                table: "Member",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Member_User_UserId",
                schema: "member",
                table: "Member",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Message_User_UserId",
                schema: "member",
                table: "Message",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderPayments_User_UserId",
                schema: "order",
                table: "OrderPayments",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PointRecord_User_UserId",
                schema: "member",
                table: "PointRecord",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Recharge_User_UserId",
                schema: "member",
                table: "Recharge",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SiteOAuthLogin_User_UserId",
                table: "SiteOAuthLogin",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
