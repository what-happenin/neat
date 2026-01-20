using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSysOrgStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "learning",
                table: "WorkTemplate",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "learning",
                table: "WorkSubmit",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "learning",
                table: "WorkReview",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "learning",
                table: "Work",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "DataScope",
                schema: "system",
                table: "User",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "数据范围");

            migrationBuilder.AddColumn<long>(
                name: "OrgId",
                schema: "system",
                table: "User",
                type: "bigint",
                nullable: true,
                comment: "主归属组织ID");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "system",
                table: "School",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AddColumn<int>(
                name: "DataScope",
                schema: "system",
                table: "Role",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "数据范围");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "learning",
                table: "Resource",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "dataorg",
                table: "RefineTemplateGroup",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "dataorg",
                table: "RefineTemplate",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "testing",
                table: "Quiz",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "testing",
                table: "QuestionCategory",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "testing",
                table: "QuestionBank",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "testing",
                table: "Question",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "testing",
                table: "PaperStrategy",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "testing",
                table: "PaperSection",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "testing",
                table: "PaperQuestion",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "testing",
                table: "Paper",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "system",
                table: "ManagerLog",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "system",
                table: "ManagerClass",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "system",
                table: "Manager",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "system",
                table: "JobItem",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "system",
                table: "Job",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "system",
                table: "FileAsset",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "learning",
                table: "CourseResourceMap",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "learning",
                table: "CourseCategory",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "learning",
                table: "Course",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "learning",
                table: "Content",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "system",
                table: "ClassInfo",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "learning",
                table: "Chapter",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "testing",
                table: "AnswerSheetItem",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<long>(
                name: "OrgId",
                schema: "testing",
                table: "AnswerSheet",
                type: "bigint",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "组织ID（预留）");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataScope",
                schema: "system",
                table: "User");

            migrationBuilder.DropColumn(
                name: "OrgId",
                schema: "system",
                table: "User");

            migrationBuilder.DropColumn(
                name: "DataScope",
                schema: "system",
                table: "Role");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "learning",
                table: "WorkTemplate",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "learning",
                table: "WorkSubmit",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "learning",
                table: "WorkReview",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "learning",
                table: "Work",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "system",
                table: "School",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "learning",
                table: "Resource",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "dataorg",
                table: "RefineTemplateGroup",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "dataorg",
                table: "RefineTemplate",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "testing",
                table: "Quiz",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "testing",
                table: "QuestionCategory",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "testing",
                table: "QuestionBank",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "testing",
                table: "Question",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "testing",
                table: "PaperStrategy",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "testing",
                table: "PaperSection",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "testing",
                table: "PaperQuestion",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "testing",
                table: "Paper",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "system",
                table: "ManagerLog",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "system",
                table: "ManagerClass",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "system",
                table: "Manager",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "system",
                table: "JobItem",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "system",
                table: "Job",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "system",
                table: "FileAsset",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "learning",
                table: "CourseResourceMap",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "learning",
                table: "CourseCategory",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "learning",
                table: "Course",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "learning",
                table: "Content",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "system",
                table: "ClassInfo",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "learning",
                table: "Chapter",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "testing",
                table: "AnswerSheetItem",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");

            migrationBuilder.AlterColumn<int>(
                name: "OrgId",
                schema: "testing",
                table: "AnswerSheet",
                type: "int",
                nullable: true,
                comment: "组织ID（预留）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "组织ID（预留）");
        }
    }
}
