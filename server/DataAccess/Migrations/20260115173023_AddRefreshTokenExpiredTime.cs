using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddRefreshTokenExpiredTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnswerSheetItem_PaperQuestion_TestPaperQuestionId1",
                schema: "testing",
                table: "AnswerSheetItem");

            migrationBuilder.DropForeignKey(
                name: "FK_Quiz_Paper_TestPaperId1",
                schema: "testing",
                table: "Quiz");

            migrationBuilder.DropIndex(
                name: "IX_Quiz_TestPaperId1",
                schema: "testing",
                table: "Quiz");

            migrationBuilder.DropIndex(
                name: "IX_AnswerSheetItem_TestPaperQuestionId1",
                schema: "testing",
                table: "AnswerSheetItem");

            migrationBuilder.DropColumn(
                name: "TestPaperId1",
                schema: "testing",
                table: "Quiz");

            migrationBuilder.DropColumn(
                name: "TestPaperId2",
                schema: "testing",
                table: "Quiz");

            migrationBuilder.DropColumn(
                name: "TestPaperQuestionId1",
                schema: "testing",
                table: "AnswerSheetItem");

            migrationBuilder.AddColumn<DateTime>(
                name: "RefreshTokenExpiredTime",
                schema: "system",
                table: "User",
                type: "datetime2",
                nullable: true,
                comment: "刷新Token过期时间");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RefreshTokenExpiredTime",
                schema: "system",
                table: "User");

            migrationBuilder.AddColumn<long>(
                name: "TestPaperId1",
                schema: "testing",
                table: "Quiz",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "TestPaperId2",
                schema: "testing",
                table: "Quiz",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "TestPaperQuestionId1",
                schema: "testing",
                table: "AnswerSheetItem",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Quiz_TestPaperId1",
                schema: "testing",
                table: "Quiz",
                column: "TestPaperId1");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheetItem_TestPaperQuestionId1",
                schema: "testing",
                table: "AnswerSheetItem",
                column: "TestPaperQuestionId1");

            migrationBuilder.AddForeignKey(
                name: "FK_AnswerSheetItem_PaperQuestion_TestPaperQuestionId1",
                schema: "testing",
                table: "AnswerSheetItem",
                column: "TestPaperQuestionId1",
                principalSchema: "testing",
                principalTable: "PaperQuestion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Quiz_Paper_TestPaperId1",
                schema: "testing",
                table: "Quiz",
                column: "TestPaperId1",
                principalSchema: "testing",
                principalTable: "Paper",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
