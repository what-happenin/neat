using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBFactory.Migrations
{
    /// <inheritdoc />
    public partial class AddQuiz251214 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_CourseCategories_ParentId",
                table: "CourseCategories",
                newName: "IX_CourseCategory_ParentId");

            migrationBuilder.AlterTable(
                name: "Resources",
                comment: "完整审计实体基类");

            migrationBuilder.AlterTable(
                name: "Questions",
                comment: "题目表");

            migrationBuilder.AlterTable(
                name: "QuestionCategories",
                comment: "分类实体基类");

            migrationBuilder.AlterTable(
                name: "QuestionBanks",
                comment: "可审计实体基类");

            migrationBuilder.AlterTable(
                name: "Courses",
                comment: "课程表");

            migrationBuilder.AlterTable(
                name: "CourseResourceMaps",
                comment: "可审计实体基类");

            migrationBuilder.AlterTable(
                name: "CourseCategories",
                comment: "课程分类表");

            migrationBuilder.AlterTable(
                name: "Contents",
                comment: "可审计实体基类");

            migrationBuilder.AlterTable(
                name: "Chapters",
                comment: "分类实体基类");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "Resources",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "Resources",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "Resources",
                type: "bit",
                nullable: false,
                comment: "是否已删除",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedTime",
                table: "Resources",
                type: "datetime2",
                nullable: true,
                comment: "删除时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "Resources",
                type: "datetime2",
                nullable: false,
                comment: "创建时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Resources",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Resources",
                type: "bigint",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "UsageCount",
                table: "Questions",
                type: "int",
                nullable: false,
                comment: "使用次数",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "Questions",
                type: "int",
                nullable: false,
                comment: "题目类型",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Questions",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                comment: "题目标题",
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Tags",
                table: "Questions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "题目标签",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "Questions",
                type: "int",
                nullable: false,
                comment: "排序",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Score",
                table: "Questions",
                type: "decimal(5,2)",
                nullable: true,
                comment: "题目分值",
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Options",
                table: "Questions",
                type: "text",
                nullable: true,
                comment: "选项内容（JSON）",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "Questions",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsVisible",
                table: "Questions",
                type: "bit",
                nullable: false,
                comment: "是否显示",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Questions",
                type: "bit",
                nullable: false,
                comment: "是否启用",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Explanation",
                table: "Questions",
                type: "text",
                nullable: true,
                comment: "答案解析",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Difficulty",
                table: "Questions",
                type: "int",
                nullable: true,
                comment: "题目难度",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "Questions",
                type: "datetime2",
                nullable: false,
                comment: "创建时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "CourseId",
                table: "Questions",
                type: "bigint",
                nullable: true,
                comment: "所属课程ID",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "CorrectRate",
                table: "Questions",
                type: "decimal(5,4)",
                nullable: false,
                comment: "正确率",
                oldClrType: typeof(decimal),
                oldType: "decimal(5,4)");

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "Questions",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                comment: "题目内容",
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000);

            migrationBuilder.AlterColumn<long>(
                name: "CategoryId",
                table: "Questions",
                type: "bigint",
                nullable: false,
                comment: "题目分类ID",
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<string>(
                name: "Answer",
                table: "Questions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "正确答案",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Questions",
                type: "bigint",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "QuestionCategories",
                type: "int",
                nullable: false,
                comment: "排序值",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Path",
                table: "QuestionCategories",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                comment: "分类路径",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "ParentId",
                table: "QuestionCategories",
                type: "bigint",
                nullable: true,
                comment: "父分类ID",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "QuestionCategories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                comment: "分类名称",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "QuestionCategories",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "QuestionCategories",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Level",
                table: "QuestionCategories",
                type: "int",
                nullable: false,
                comment: "分类层级",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Icon",
                table: "QuestionCategories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "分类图标",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "QuestionCategories",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "分类描述",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "QuestionCategories",
                type: "datetime2",
                nullable: false,
                comment: "创建时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "QuestionCategories",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "QuestionCategories",
                type: "bigint",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "QuestionCategories",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                comment: "分类编码");

            migrationBuilder.AddColumn<string>(
                name: "Cover",
                table: "QuestionCategories",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                comment: "分类封面图片");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedTime",
                table: "QuestionCategories",
                type: "datetime2",
                nullable: true,
                comment: "删除时间");

            migrationBuilder.AddColumn<bool>(
                name: "Enable",
                table: "QuestionCategories",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否启用（已过时）");

            migrationBuilder.AddColumn<string>(
                name: "ExtendedProperties",
                table: "QuestionCategories",
                type: "text",
                nullable: true,
                comment: "扩展属性");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "QuestionCategories",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否启用");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "QuestionCategories",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否已删除");

            migrationBuilder.AlterColumn<string>(
                name: "Tags",
                table: "QuestionBanks",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "题库标签",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "QuestionBanks",
                type: "int",
                nullable: false,
                comment: "排序",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "QuestionCount",
                table: "QuestionBanks",
                type: "int",
                nullable: false,
                comment: "题目总数",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "QuestionBanks",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                comment: "题库名称",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "QuestionBanks",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "QuestionBanks",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "QuestionBanks",
                type: "bit",
                nullable: false,
                comment: "是否启用",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "QuestionBanks",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                comment: "题库描述",
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "QuestionBanks",
                type: "datetime2",
                nullable: false,
                comment: "创建时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "QuestionBanks",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cover",
                table: "QuestionBanks",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                comment: "题库封面图片",
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "CourseId",
                table: "QuestionBanks",
                type: "bigint",
                nullable: false,
                comment: "所属课程ID",
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "QuestionBanks",
                type: "bigint",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "ViewCount",
                table: "Courses",
                type: "int",
                nullable: false,
                comment: "课程浏览次数",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "Courses",
                type: "int",
                nullable: false,
                comment: "课程类型 1=公开 2=私有",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Tags",
                table: "Courses",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "课程标签（JSON格式）",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Summary",
                table: "Courses",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "课程简介",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Courses",
                type: "int",
                nullable: false,
                comment: "课程状态 0=草稿 1=已发布 2=已归档 3=已暂停",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                table: "Courses",
                type: "datetime2",
                nullable: true,
                comment: "课程开始时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "Courses",
                type: "int",
                nullable: false,
                comment: "课程排序",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ReviewCount",
                table: "Courses",
                type: "int",
                nullable: false,
                comment: "课程评价数量",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RegistrationDeadline",
                table: "Courses",
                type: "datetime2",
                nullable: true,
                comment: "课程报名截止时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Rating",
                table: "Courses",
                type: "decimal(3,2)",
                nullable: true,
                comment: "课程评分",
                oldClrType: typeof(decimal),
                oldType: "decimal(3,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Courses",
                type: "decimal(18,2)",
                nullable: true,
                comment: "课程价格",
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "OriginalPrice",
                table: "Courses",
                type: "decimal(18,2)",
                nullable: true,
                comment: "课程原价",
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "OrganizationId",
                table: "Courses",
                type: "bigint",
                nullable: true,
                comment: "课程所属机构ID",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Courses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                comment: "课程名称",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "Courses",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MaxStudents",
                table: "Courses",
                type: "int",
                nullable: true,
                comment: "课程最大学员数量",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Level",
                table: "Courses",
                type: "int",
                nullable: true,
                comment: "课程难度级别 1=初级 2=中级 3=高级 4=专家级",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsRecommended",
                table: "Courses",
                type: "bit",
                nullable: false,
                comment: "课程是否推荐",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsHot",
                table: "Courses",
                type: "bit",
                nullable: false,
                comment: "课程是否热门",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsFree",
                table: "Courses",
                type: "bit",
                nullable: false,
                comment: "课程是否免费",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "Courses",
                type: "bit",
                nullable: false,
                comment: "是否已删除",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Courses",
                type: "bit",
                nullable: false,
                comment: "课程是否启用",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<long>(
                name: "InstructorId",
                table: "Courses",
                type: "bigint",
                nullable: true,
                comment: "课程主讲师ID",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FavoriteCount",
                table: "Courses",
                type: "int",
                nullable: false,
                comment: "课程收藏次数",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "EstimatedHours",
                table: "Courses",
                type: "int",
                nullable: true,
                comment: "课程预计学习时长（小时）",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndTime",
                table: "Courses",
                type: "datetime2",
                nullable: true,
                comment: "课程结束时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Courses",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                comment: "课程描述",
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedTime",
                table: "Courses",
                type: "datetime2",
                nullable: true,
                comment: "删除时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CurrentStudents",
                table: "Courses",
                type: "int",
                nullable: false,
                comment: "课程当前学员数量",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "Courses",
                type: "datetime2",
                nullable: false,
                comment: "创建时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cover",
                table: "Courses",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                comment: "课程封面图片URL",
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Courses",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                comment: "课程编码 - 唯一标识",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<long>(
                name: "CategoryId",
                table: "Courses",
                type: "bigint",
                nullable: true,
                comment: "课程分类ID",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Courses",
                type: "bigint",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "CourseResourceMaps",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "CourseResourceMaps",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "CourseResourceMaps",
                type: "datetime2",
                nullable: false,
                comment: "创建时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "CourseResourceMaps",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "CourseResourceMaps",
                type: "bigint",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "CourseCategories",
                type: "int",
                nullable: false,
                comment: "排序值",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<bool>(
                name: "ShowInNav",
                table: "CourseCategories",
                type: "bit",
                nullable: false,
                comment: "是否显示在导航中",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Remark",
                table: "CourseCategories",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                comment: "分类备注",
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Path",
                table: "CourseCategories",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                comment: "分类路径",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<long>(
                name: "ParentId",
                table: "CourseCategories",
                type: "bigint",
                nullable: true,
                comment: "父分类ID",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "CourseCategories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                comment: "分类名称",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "CourseCategories",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "CourseCategories",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Level",
                table: "CourseCategories",
                type: "int",
                nullable: false,
                comment: "分类层级",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "CourseCategories",
                type: "bit",
                nullable: false,
                comment: "是否已删除",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Icon",
                table: "CourseCategories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "分类图标",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ExtendedProperties",
                table: "CourseCategories",
                type: "text",
                nullable: true,
                comment: "扩展属性",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Enable",
                table: "CourseCategories",
                type: "bit",
                nullable: false,
                comment: "是否启用（已过时）",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "CourseCategories",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "分类描述",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedTime",
                table: "CourseCategories",
                type: "datetime2",
                nullable: true,
                comment: "删除时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "CourseCategories",
                type: "datetime2",
                nullable: false,
                comment: "创建时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "CourseCategories",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cover",
                table: "CourseCategories",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                comment: "分类封面图片",
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CourseCount",
                table: "CourseCategories",
                type: "int",
                nullable: false,
                comment: "分类下的课程数量",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "CourseCategories",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                comment: "分类颜色",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "CourseCategories",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                comment: "分类编码",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "CourseCategories",
                type: "bigint",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "CourseCategories",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "是否启用");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "Contents",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "Contents",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "Contents",
                type: "datetime2",
                nullable: false,
                comment: "创建时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Contents",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Contents",
                type: "bigint",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<long>(
                name: "CourseId",
                table: "Contents",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "Chapters",
                type: "int",
                nullable: false,
                comment: "排序值",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Path",
                table: "Chapters",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                comment: "分类路径",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<long>(
                name: "ParentId",
                table: "Chapters",
                type: "bigint",
                nullable: true,
                comment: "父分类ID",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Chapters",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                comment: "分类名称",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "Chapters",
                type: "datetime2",
                nullable: true,
                comment: "最后修改时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "Chapters",
                type: "nvarchar(max)",
                nullable: true,
                comment: "最后修改人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Level",
                table: "Chapters",
                type: "int",
                nullable: false,
                comment: "分类层级",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "Chapters",
                type: "bit",
                nullable: false,
                comment: "是否已删除",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Icon",
                table: "Chapters",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "分类图标",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ExtendedProperties",
                table: "Chapters",
                type: "text",
                nullable: true,
                comment: "扩展属性",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Enable",
                table: "Chapters",
                type: "bit",
                nullable: false,
                comment: "是否启用（已过时）",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Chapters",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "分类描述",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedTime",
                table: "Chapters",
                type: "datetime2",
                nullable: true,
                comment: "删除时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "Chapters",
                type: "datetime2",
                nullable: false,
                comment: "创建时间",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Chapters",
                type: "nvarchar(max)",
                nullable: true,
                comment: "创建人",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cover",
                table: "Chapters",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                comment: "分类封面图片",
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Chapters",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                comment: "分类编码",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Chapters",
                type: "bigint",
                nullable: false,
                comment: "主键ID",
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.CreateTable(
                name: "TestPapers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "试卷名称"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "试卷编码"),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "试卷描述"),
                    Type = table.Column<int>(type: "int", nullable: false, comment: "试卷类型"),
                    Status = table.Column<int>(type: "int", nullable: false, comment: "试卷状态"),
                    Difficulty = table.Column<int>(type: "int", nullable: false, comment: "难度级别"),
                    Scope = table.Column<int>(type: "int", nullable: false, comment: "适用范围"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    IsComposed = table.Column<bool>(type: "bit", nullable: false, comment: "是否已组卷"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    TotalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "总分"),
                    PassScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "及格分数"),
                    QuestionCount = table.Column<int>(type: "int", nullable: false, comment: "题目总数"),
                    Tags = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "试卷标签"),
                    QuestionBankId = table.Column<long>(type: "bigint", nullable: true, comment: "关联题库ID"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestPapers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestPapers_QuestionBanks_QuestionBankId",
                        column: x => x.QuestionBankId,
                        principalTable: "QuestionBanks",
                        principalColumn: "Id");
                },
                comment: "可审计实体基类");

            migrationBuilder.CreateTable(
                name: "Quizzes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "测验名称"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "测验编码"),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "测验描述"),
                    Type = table.Column<int>(type: "int", nullable: false, comment: "测验类型"),
                    PracticeType = table.Column<int>(type: "int", nullable: true, comment: "练习类型，仅当测验类型=练习(Practice)时有效"),
                    ContentType = table.Column<int>(type: "int", nullable: false, comment: "测验内容类型：理论/实操/混合"),
                    Status = table.Column<int>(type: "int", nullable: false, comment: "测验状态"),
                    CoverUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "封面图片"),
                    EnableAutoOperationScore = table.Column<bool>(type: "bit", nullable: false, comment: "启用自动实操评分"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "开始时间"),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "结束时间"),
                    Duration = table.Column<int>(type: "int", nullable: false, comment: "时长"),
                    IsFlexibleTime = table.Column<bool>(type: "bit", nullable: false, comment: "随到随考"),
                    OnlyVisibleOnExamDay = table.Column<bool>(type: "bit", nullable: false, comment: "仅考试当天可见"),
                    PassScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "及格分数"),
                    ShowScoreAfterSubmit = table.Column<bool>(type: "bit", nullable: false, comment: "显示成绩"),
                    AllowViewWrongAnswers = table.Column<bool>(type: "bit", nullable: false, comment: "允许查看错题"),
                    MaxAttempts = table.Column<int>(type: "int", nullable: false, comment: "最大考试次数"),
                    IsDifferentForEach = table.Column<bool>(type: "bit", nullable: false, comment: "每人题目不同"),
                    ShuffleQuestions = table.Column<bool>(type: "bit", nullable: false, comment: "打乱题目顺序"),
                    ShuffleOptions = table.Column<bool>(type: "bit", nullable: false, comment: "打乱选项顺序"),
                    MonitorWindowBlur = table.Column<bool>(type: "bit", nullable: false, comment: "监控切屏"),
                    ShowHelp = table.Column<bool>(type: "bit", nullable: false, comment: "显示帮助"),
                    AllowViewAnswer = table.Column<bool>(type: "bit", nullable: false, comment: "允许查看答案"),
                    AllowViewExplanation = table.Column<bool>(type: "bit", nullable: false, comment: "允许查看解析"),
                    Instructions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true, comment: "考试说明"),
                    HasHalftime = table.Column<bool>(type: "bit", nullable: false, comment: "中场休息"),
                    HalftimeStartTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "中场休息开始时间"),
                    HalftimeEndTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "中场休息结束时间"),
                    IsJudgeTimeRestricted = table.Column<bool>(type: "bit", nullable: false, comment: "限制评卷时间"),
                    JudgeStartTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "评卷开始时间"),
                    JudgeEndTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "评卷结束时间"),
                    IncludeAllTeachers = table.Column<bool>(type: "bit", nullable: false, comment: "是否包含全校老师可以评卷"),
                    CourseId = table.Column<long>(type: "bigint", nullable: true, comment: "关联课程Id"),
                    TestPaperId = table.Column<long>(type: "bigint", nullable: false, comment: "关联试卷Id"),
                    TestPaperId1 = table.Column<long>(type: "bigint", nullable: false),
                    TestPaperId2 = table.Column<long>(type: "bigint", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quizzes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quizzes_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Quizzes_TestPapers_TestPaperId",
                        column: x => x.TestPaperId,
                        principalTable: "TestPapers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Quizzes_TestPapers_TestPaperId1",
                        column: x => x.TestPaperId1,
                        principalTable: "TestPapers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "测验(包括:考试/作业/练习/比赛等所有类型的测验)");

            migrationBuilder.CreateTable(
                name: "TestPaperQuestions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionNumber = table.Column<int>(type: "int", nullable: false),
                    SourceType = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AllowPartialScore = table.Column<bool>(type: "bit", nullable: false),
                    MinScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DisplayMode = table.Column<int>(type: "int", nullable: false),
                    ShowScore = table.Column<bool>(type: "bit", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    AllowSkip = table.Column<bool>(type: "bit", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Instructions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TestPaperId = table.Column<long>(type: "bigint", nullable: false),
                    SectionId = table.Column<long>(type: "bigint", nullable: false),
                    QuestionId = table.Column<long>(type: "bigint", nullable: true),
                    QuestionCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestPaperQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestPaperQuestions_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TestPaperQuestions_TestPapers_TestPaperId",
                        column: x => x.TestPaperId,
                        principalTable: "TestPapers",
                        principalColumn: "Id");
                },
                comment: "可审计实体基类");

            migrationBuilder.CreateTable(
                name: "TestPaperSection",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    QuestionCount = table.Column<int>(type: "int", nullable: false),
                    ActualQuestionCount = table.Column<int>(type: "int", nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    AllowSkip = table.Column<bool>(type: "bit", nullable: false),
                    TotalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ScorePerQuestion = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ScoringMethod = table.Column<int>(type: "int", nullable: false),
                    AllowPartialScore = table.Column<bool>(type: "bit", nullable: false),
                    ShowQuestionNumber = table.Column<bool>(type: "bit", nullable: false),
                    ShowScore = table.Column<bool>(type: "bit", nullable: false),
                    IsPaginated = table.Column<bool>(type: "bit", nullable: false),
                    QuestionsPerPage = table.Column<int>(type: "int", nullable: true),
                    IsTimeRestricted = table.Column<bool>(type: "bit", nullable: false),
                    TimeLimit = table.Column<int>(type: "int", nullable: true),
                    ShowCountdown = table.Column<bool>(type: "bit", nullable: false),
                    Instructions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TestPaperId = table.Column<long>(type: "bigint", nullable: false),
                    QuestionCategoryId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestPaperSection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestPaperSection_TestPapers_TestPaperId",
                        column: x => x.TestPaperId,
                        principalTable: "TestPapers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "AnswerSheets",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MainTestPaperId = table.Column<long>(type: "bigint", nullable: false),
                    TestPaperId = table.Column<long>(type: "bigint", nullable: false, comment: "关联试卷Id"),
                    QuizId = table.Column<long>(type: "bigint", nullable: false, comment: "关联测验Id"),
                    MemberId = table.Column<int>(type: "int", nullable: false, comment: "关联会员Id"),
                    IsSubmitted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已交卷"),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "交卷时间"),
                    IsPassed = table.Column<bool>(type: "bit", nullable: true, comment: "是否及格"),
                    Status = table.Column<int>(type: "int", nullable: false, comment: "答卷状态"),
                    ClientIpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "客户端IP地址"),
                    DeviceType = table.Column<int>(type: "int", nullable: false, comment: "设备类型"),
                    MemberAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "会员代理信息"),
                    QuizDurationSeconds = table.Column<int>(type: "int", nullable: false, comment: "测验总时长"),
                    ActualDurationSeconds = table.Column<int>(type: "int", nullable: false, comment: "实际答题时长"),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "开始答题时间"),
                    LastActivityAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后活动时间"),
                    WindowBlurCount = table.Column<int>(type: "int", nullable: false, comment: "切屏次数"),
                    CopyCount = table.Column<int>(type: "int", nullable: false, comment: "复制次数"),
                    PasteCount = table.Column<int>(type: "int", nullable: false, comment: "粘贴次数"),
                    AbnormalBehaviors = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true, comment: "异常行为记录"),
                    ObjectiveScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "客观题得分"),
                    ObjectiveScoredAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "客观题评分时间"),
                    SubjectiveScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "主观题得分"),
                    SubjectiveScoredAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "主观题人工评分时间"),
                    OperationAutoScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "实操题自动评分"),
                    OperationAutoScoredAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "实操题自动评分时间"),
                    OperationManualScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "实操题人工评分"),
                    OperationManualScoredAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "实操题人工评分时间"),
                    TotalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "总成绩"),
                    FinalScoredAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最终评分时间"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnswerSheets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnswerSheets_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quizzes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AnswerSheets_members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "members",
                        principalColumn: "Id");
                },
                comment: "可审计实体基类");

            migrationBuilder.CreateTable(
                name: "TestPaperStrategies",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StrategyType = table.Column<int>(type: "int", nullable: false),
                    DrawStrategy = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    TestPaperId = table.Column<long>(type: "bigint", nullable: false),
                    SectionId = table.Column<long>(type: "bigint", nullable: true),
                    QuestionCategoryId = table.Column<long>(type: "bigint", nullable: true),
                    QuestionType = table.Column<int>(type: "int", nullable: true),
                    UnlimitedDifficultyCount = table.Column<int>(type: "int", nullable: false),
                    EasyCount = table.Column<int>(type: "int", nullable: false),
                    MediumCount = table.Column<int>(type: "int", nullable: false),
                    HardCount = table.Column<int>(type: "int", nullable: false),
                    ScorePerQuestion = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ScoreByDifficulty = table.Column<bool>(type: "bit", nullable: false),
                    EasyScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MediumScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HardScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestPaperStrategies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestPaperStrategies_QuestionCategories_QuestionCategoryId",
                        column: x => x.QuestionCategoryId,
                        principalTable: "QuestionCategories",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TestPaperStrategies_TestPaperSection_SectionId",
                        column: x => x.SectionId,
                        principalTable: "TestPaperSection",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TestPaperStrategies_TestPapers_TestPaperId",
                        column: x => x.TestPaperId,
                        principalTable: "TestPapers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "可审计实体基类");

            migrationBuilder.CreateTable(
                name: "AnswerSheetItems",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnswerSheetId = table.Column<long>(type: "bigint", nullable: false, comment: "关联答卷Id"),
                    TestPaperId = table.Column<long>(type: "bigint", nullable: false, comment: "关联试卷Id"),
                    TestPaperQuestionId = table.Column<long>(type: "bigint", nullable: false, comment: "关联试卷题目Id"),
                    QuestionId = table.Column<long>(type: "bigint", nullable: false, comment: "关联题目Id"),
                    MemberAnswer = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "会员答案"),
                    AnswerType = table.Column<int>(type: "int", nullable: false, comment: "答案类型"),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: true, comment: "是否正确"),
                    ObjectiveScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OperationScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OperationAutoScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OperationManualScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ScoreStatus = table.Column<int>(type: "int", nullable: false),
                    OperationTaskId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OperationResultData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastSyncAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SyncMessage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SyncStatus = table.Column<int>(type: "int", nullable: false),
                    TestPaperQuestionId1 = table.Column<long>(type: "bigint", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnswerSheetItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnswerSheetItems_AnswerSheets_AnswerSheetId",
                        column: x => x.AnswerSheetId,
                        principalTable: "AnswerSheets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AnswerSheetItems_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AnswerSheetItems_TestPaperQuestions_TestPaperQuestionId",
                        column: x => x.TestPaperQuestionId,
                        principalTable: "TestPaperQuestions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AnswerSheetItems_TestPaperQuestions_TestPaperQuestionId1",
                        column: x => x.TestPaperQuestionId1,
                        principalTable: "TestPaperQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AnswerSheetItems_TestPapers_TestPaperId",
                        column: x => x.TestPaperId,
                        principalTable: "TestPapers",
                        principalColumn: "Id");
                },
                comment: "完整审计实体基类");

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(512));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 2,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(866));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 3,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1044));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 6,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1574));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 10,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1749));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 20,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1881));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 21,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1996));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 23,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2111));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 24,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2234));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 25,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2355));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 26,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2471));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 27,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2574));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 50,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2679));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 51,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2771));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 52,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2870));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 53,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2973));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 60,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3087));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 61,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3178));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 62,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3279));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 63,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3384));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 64,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3490));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 70,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3596));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 71,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3686));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 72,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3787));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 130,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4224));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 131,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4350));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 132,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4463));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 133,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4565));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 140,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4668));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 141,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4761));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 142,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4865));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 143,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4967));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 144,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5067));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 145,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5168));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 150,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5271));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 151,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5361));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 152,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5461));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 153,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5562));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 154,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5667));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 155,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5776));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 156,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5895));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 157,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6019));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 158,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6146));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 159,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6263));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 160,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6441));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 161,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6553));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 162,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6670));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 163,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6789));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 164,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 165,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7031));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 166,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7153));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 167,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7254));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 168,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7378));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 169,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7501));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 170,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7622));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 171,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7741));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 172,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7864));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 173,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7968));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 174,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(8088));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 175,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(9553));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 176,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(9752));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 177,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(9873));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 178,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(9998));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 179,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(100));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 180,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(219));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 181,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(342));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 182,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(460));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 183,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(576));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 200,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1222));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 201,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(697));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 202,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(815));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 203,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(921));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 210,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1026));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 211,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1146));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 212,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1255));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 213,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1362));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 220,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1466));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 221,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1615));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 222,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1723));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 300,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1403));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 301,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1826));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 302,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1940));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 303,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2048));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 304,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2157));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 305,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2264));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 306,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2381));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 307,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2524));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 308,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2659));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 309,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2761));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 310,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2879));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 311,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2989));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 312,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3095));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 313,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3216));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 314,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3321));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 315,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3426));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 316,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3530));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 317,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3688));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 318,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3790));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 319,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3894));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 320,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3999));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 321,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4105));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 401,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4209));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 402,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4337));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 403,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4440));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 501,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4545));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 502,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4666));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 503,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4767));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 601,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3890));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 602,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4020));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 603,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4121));

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Resources",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Resources",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Questions",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "QuestionCategories",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "QuestionCategories",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "QuestionBanks",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_Course_CategoryId",
                table: "Courses",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Course_Code_Unique",
                table: "Courses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Course_Status_IsActive",
                table: "Courses",
                columns: new[] { "Status", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Courses",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Courses",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "CourseResourceMaps",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CourseCategory_IsActive_SortOrder",
                table: "CourseCategories",
                columns: new[] { "IsActive", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "CourseCategories",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "CourseCategories",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Contents_ChapterId",
                table: "Contents",
                column: "ChapterId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Contents",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_Chapters_ParentId",
                table: "Chapters",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Chapters",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Chapters",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheetItems_AnswerSheetId",
                table: "AnswerSheetItems",
                column: "AnswerSheetId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheetItems_QuestionId",
                table: "AnswerSheetItems",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheetItems_TestPaperId",
                table: "AnswerSheetItems",
                column: "TestPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheetItems_TestPaperQuestionId",
                table: "AnswerSheetItems",
                column: "TestPaperQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheetItems_TestPaperQuestionId1",
                table: "AnswerSheetItems",
                column: "TestPaperQuestionId1");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "AnswerSheetItems",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "AnswerSheetItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheets_MemberId",
                table: "AnswerSheets",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheets_QuizId",
                table: "AnswerSheets",
                column: "QuizId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheets_TestPaperId",
                table: "AnswerSheets",
                column: "TestPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "AnswerSheets",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Quizzes",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_Code",
                table: "Quizzes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_CourseId",
                table: "Quizzes",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_TestPaperId",
                table: "Quizzes",
                column: "TestPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_TestPaperId1",
                table: "Quizzes",
                column: "TestPaperId1");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "TestPaperQuestions",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_TestPaperQuestions_QuestionCategoryId",
                table: "TestPaperQuestions",
                column: "QuestionCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TestPaperQuestions_QuestionId",
                table: "TestPaperQuestions",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_TestPaperQuestions_SectionId",
                table: "TestPaperQuestions",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_TestPaperQuestions_TestPaperId",
                table: "TestPaperQuestions",
                column: "TestPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "TestPapers",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_TestPapers_Code",
                table: "TestPapers",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_TestPapers_QuestionBankId",
                table: "TestPapers",
                column: "QuestionBankId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "TestPaperSection",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "TestPaperSection",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TestPaperSection_TestPaperId",
                table: "TestPaperSection",
                column: "TestPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "TestPaperStrategies",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_TestPaperStrategies_QuestionCategoryId",
                table: "TestPaperStrategies",
                column: "QuestionCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TestPaperStrategies_SectionId",
                table: "TestPaperStrategies",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_TestPaperStrategies_TestPaperId",
                table: "TestPaperStrategies",
                column: "TestPaperId");

            migrationBuilder.AddForeignKey(
                name: "FK_Chapters_Chapters_ParentId",
                table: "Chapters",
                column: "ParentId",
                principalTable: "Chapters",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Contents_Chapters_ChapterId",
                table: "Contents",
                column: "ChapterId",
                principalTable: "Chapters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Chapters_Chapters_ParentId",
                table: "Chapters");

            migrationBuilder.DropForeignKey(
                name: "FK_Contents_Chapters_ChapterId",
                table: "Contents");

            migrationBuilder.DropTable(
                name: "AnswerSheetItems");

            migrationBuilder.DropTable(
                name: "TestPaperStrategies");

            migrationBuilder.DropTable(
                name: "AnswerSheets");

            migrationBuilder.DropTable(
                name: "TestPaperQuestions");

            migrationBuilder.DropTable(
                name: "TestPaperSection");

            migrationBuilder.DropTable(
                name: "Quizzes");

            migrationBuilder.DropTable(
                name: "TestPapers");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "Resources");

            migrationBuilder.DropIndex(
                name: "IX_IsDeleted",
                table: "Resources");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "Questions");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "QuestionCategories");

            migrationBuilder.DropIndex(
                name: "IX_IsDeleted",
                table: "QuestionCategories");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "QuestionBanks");

            migrationBuilder.DropIndex(
                name: "IX_Course_CategoryId",
                table: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_Course_Code_Unique",
                table: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_Course_Status_IsActive",
                table: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_IsDeleted",
                table: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "CourseResourceMaps");

            migrationBuilder.DropIndex(
                name: "IX_CourseCategory_IsActive_SortOrder",
                table: "CourseCategories");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "CourseCategories");

            migrationBuilder.DropIndex(
                name: "IX_IsDeleted",
                table: "CourseCategories");

            migrationBuilder.DropIndex(
                name: "IX_Contents_ChapterId",
                table: "Contents");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "Contents");

            migrationBuilder.DropIndex(
                name: "IX_Chapters_ParentId",
                table: "Chapters");

            migrationBuilder.DropIndex(
                name: "IX_CreatedTime",
                table: "Chapters");

            migrationBuilder.DropIndex(
                name: "IX_IsDeleted",
                table: "Chapters");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "QuestionCategories");

            migrationBuilder.DropColumn(
                name: "Cover",
                table: "QuestionCategories");

            migrationBuilder.DropColumn(
                name: "DeletedTime",
                table: "QuestionCategories");

            migrationBuilder.DropColumn(
                name: "Enable",
                table: "QuestionCategories");

            migrationBuilder.DropColumn(
                name: "ExtendedProperties",
                table: "QuestionCategories");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "QuestionCategories");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "QuestionCategories");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "CourseCategories");

            migrationBuilder.DropColumn(
                name: "CourseId",
                table: "Contents");

            migrationBuilder.RenameIndex(
                name: "IX_CourseCategory_ParentId",
                table: "CourseCategories",
                newName: "IX_CourseCategories_ParentId");

            migrationBuilder.AlterTable(
                name: "Resources",
                oldComment: "完整审计实体基类");

            migrationBuilder.AlterTable(
                name: "Questions",
                oldComment: "题目表");

            migrationBuilder.AlterTable(
                name: "QuestionCategories",
                oldComment: "分类实体基类");

            migrationBuilder.AlterTable(
                name: "QuestionBanks",
                oldComment: "可审计实体基类");

            migrationBuilder.AlterTable(
                name: "Courses",
                oldComment: "课程表");

            migrationBuilder.AlterTable(
                name: "CourseResourceMaps",
                oldComment: "可审计实体基类");

            migrationBuilder.AlterTable(
                name: "CourseCategories",
                oldComment: "课程分类表");

            migrationBuilder.AlterTable(
                name: "Contents",
                oldComment: "可审计实体基类");

            migrationBuilder.AlterTable(
                name: "Chapters",
                oldComment: "分类实体基类");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "Resources",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "最后修改时间");

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "Resources",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "最后修改人");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "Resources",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否已删除");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedTime",
                table: "Resources",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "删除时间");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "Resources",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldComment: "创建时间");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Resources",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "创建人");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Resources",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "UsageCount",
                table: "Questions",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "使用次数");

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "Questions",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "题目类型");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Questions",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true,
                oldComment: "题目标题");

            migrationBuilder.AlterColumn<string>(
                name: "Tags",
                table: "Questions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "题目标签");

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "Questions",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "排序");

            migrationBuilder.AlterColumn<decimal>(
                name: "Score",
                table: "Questions",
                type: "decimal(5,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldNullable: true,
                oldComment: "题目分值");

            migrationBuilder.AlterColumn<string>(
                name: "Options",
                table: "Questions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "选项内容（JSON）");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "Questions",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "最后修改时间");

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "最后修改人");

            migrationBuilder.AlterColumn<bool>(
                name: "IsVisible",
                table: "Questions",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否显示");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Questions",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否启用");

            migrationBuilder.AlterColumn<string>(
                name: "Explanation",
                table: "Questions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "答案解析");

            migrationBuilder.AlterColumn<int>(
                name: "Difficulty",
                table: "Questions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "题目难度");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "Questions",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldComment: "创建时间");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "创建人");

            migrationBuilder.AlterColumn<long>(
                name: "CourseId",
                table: "Questions",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "所属课程ID");

            migrationBuilder.AlterColumn<decimal>(
                name: "CorrectRate",
                table: "Questions",
                type: "decimal(5,4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,4)",
                oldComment: "正确率");

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "Questions",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldComment: "题目内容");

            migrationBuilder.AlterColumn<long>(
                name: "CategoryId",
                table: "Questions",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "题目分类ID");

            migrationBuilder.AlterColumn<string>(
                name: "Answer",
                table: "Questions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "正确答案");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Questions",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "QuestionCategories",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "排序值");

            migrationBuilder.AlterColumn<string>(
                name: "Path",
                table: "QuestionCategories",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldComment: "分类路径");

            migrationBuilder.AlterColumn<long>(
                name: "ParentId",
                table: "QuestionCategories",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "父分类ID");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "QuestionCategories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldComment: "分类名称");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "QuestionCategories",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "最后修改时间");

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "QuestionCategories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "最后修改人");

            migrationBuilder.AlterColumn<int>(
                name: "Level",
                table: "QuestionCategories",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "分类层级");

            migrationBuilder.AlterColumn<string>(
                name: "Icon",
                table: "QuestionCategories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "分类图标");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "QuestionCategories",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "分类描述");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "QuestionCategories",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldComment: "创建时间");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "QuestionCategories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "创建人");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "QuestionCategories",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<string>(
                name: "Tags",
                table: "QuestionBanks",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "题库标签");

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "QuestionBanks",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "排序");

            migrationBuilder.AlterColumn<int>(
                name: "QuestionCount",
                table: "QuestionBanks",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "题目总数");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "QuestionBanks",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldComment: "题库名称");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "QuestionBanks",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "最后修改时间");

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "QuestionBanks",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "最后修改人");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "QuestionBanks",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否启用");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "QuestionBanks",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true,
                oldComment: "题库描述");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "QuestionBanks",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldComment: "创建时间");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "QuestionBanks",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "创建人");

            migrationBuilder.AlterColumn<string>(
                name: "Cover",
                table: "QuestionBanks",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true,
                oldComment: "题库封面图片");

            migrationBuilder.AlterColumn<long>(
                name: "CourseId",
                table: "QuestionBanks",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "所属课程ID");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "QuestionBanks",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "ViewCount",
                table: "Courses",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "课程浏览次数");

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "Courses",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "课程类型 1=公开 2=私有");

            migrationBuilder.AlterColumn<string>(
                name: "Tags",
                table: "Courses",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "课程标签（JSON格式）");

            migrationBuilder.AlterColumn<string>(
                name: "Summary",
                table: "Courses",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "课程简介");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Courses",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "课程状态 0=草稿 1=已发布 2=已归档 3=已暂停");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                table: "Courses",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "课程开始时间");

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "Courses",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "课程排序");

            migrationBuilder.AlterColumn<int>(
                name: "ReviewCount",
                table: "Courses",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "课程评价数量");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RegistrationDeadline",
                table: "Courses",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "课程报名截止时间");

            migrationBuilder.AlterColumn<decimal>(
                name: "Rating",
                table: "Courses",
                type: "decimal(3,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(3,2)",
                oldNullable: true,
                oldComment: "课程评分");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Courses",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true,
                oldComment: "课程价格");

            migrationBuilder.AlterColumn<decimal>(
                name: "OriginalPrice",
                table: "Courses",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true,
                oldComment: "课程原价");

            migrationBuilder.AlterColumn<long>(
                name: "OrganizationId",
                table: "Courses",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "课程所属机构ID");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Courses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldComment: "课程名称");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "Courses",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "最后修改时间");

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "最后修改人");

            migrationBuilder.AlterColumn<int>(
                name: "MaxStudents",
                table: "Courses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "课程最大学员数量");

            migrationBuilder.AlterColumn<int>(
                name: "Level",
                table: "Courses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "课程难度级别 1=初级 2=中级 3=高级 4=专家级");

            migrationBuilder.AlterColumn<bool>(
                name: "IsRecommended",
                table: "Courses",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "课程是否推荐");

            migrationBuilder.AlterColumn<bool>(
                name: "IsHot",
                table: "Courses",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "课程是否热门");

            migrationBuilder.AlterColumn<bool>(
                name: "IsFree",
                table: "Courses",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "课程是否免费");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "Courses",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否已删除");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Courses",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "课程是否启用");

            migrationBuilder.AlterColumn<long>(
                name: "InstructorId",
                table: "Courses",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "课程主讲师ID");

            migrationBuilder.AlterColumn<int>(
                name: "FavoriteCount",
                table: "Courses",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "课程收藏次数");

            migrationBuilder.AlterColumn<int>(
                name: "EstimatedHours",
                table: "Courses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "课程预计学习时长（小时）");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndTime",
                table: "Courses",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "课程结束时间");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Courses",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true,
                oldComment: "课程描述");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedTime",
                table: "Courses",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "删除时间");

            migrationBuilder.AlterColumn<int>(
                name: "CurrentStudents",
                table: "Courses",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "课程当前学员数量");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "Courses",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldComment: "创建时间");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "创建人");

            migrationBuilder.AlterColumn<string>(
                name: "Cover",
                table: "Courses",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true,
                oldComment: "课程封面图片URL");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Courses",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldComment: "课程编码 - 唯一标识");

            migrationBuilder.AlterColumn<long>(
                name: "CategoryId",
                table: "Courses",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "课程分类ID");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Courses",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "CourseResourceMaps",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "最后修改时间");

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "CourseResourceMaps",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "最后修改人");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "CourseResourceMaps",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldComment: "创建时间");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "CourseResourceMaps",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "创建人");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "CourseResourceMaps",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "CourseCategories",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "排序值");

            migrationBuilder.AlterColumn<bool>(
                name: "ShowInNav",
                table: "CourseCategories",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否显示在导航中");

            migrationBuilder.AlterColumn<string>(
                name: "Remark",
                table: "CourseCategories",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true,
                oldComment: "分类备注");

            migrationBuilder.AlterColumn<string>(
                name: "Path",
                table: "CourseCategories",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldComment: "分类路径");

            migrationBuilder.AlterColumn<long>(
                name: "ParentId",
                table: "CourseCategories",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "父分类ID");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "CourseCategories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldComment: "分类名称");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "CourseCategories",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "最后修改时间");

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "CourseCategories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "最后修改人");

            migrationBuilder.AlterColumn<int>(
                name: "Level",
                table: "CourseCategories",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "分类层级");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "CourseCategories",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否已删除");

            migrationBuilder.AlterColumn<string>(
                name: "Icon",
                table: "CourseCategories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "分类图标");

            migrationBuilder.AlterColumn<string>(
                name: "ExtendedProperties",
                table: "CourseCategories",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "扩展属性");

            migrationBuilder.AlterColumn<bool>(
                name: "Enable",
                table: "CourseCategories",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否启用（已过时）");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "CourseCategories",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "分类描述");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedTime",
                table: "CourseCategories",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "删除时间");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "CourseCategories",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldComment: "创建时间");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "CourseCategories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "创建人");

            migrationBuilder.AlterColumn<string>(
                name: "Cover",
                table: "CourseCategories",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true,
                oldComment: "分类封面图片");

            migrationBuilder.AlterColumn<int>(
                name: "CourseCount",
                table: "CourseCategories",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "分类下的课程数量");

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "CourseCategories",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "分类颜色");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "CourseCategories",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "分类编码");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "CourseCategories",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "Contents",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "最后修改时间");

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "Contents",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "最后修改人");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "Contents",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldComment: "创建时间");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Contents",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "创建人");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Contents",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "Chapters",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "排序值");

            migrationBuilder.AlterColumn<string>(
                name: "Path",
                table: "Chapters",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldComment: "分类路径");

            migrationBuilder.AlterColumn<long>(
                name: "ParentId",
                table: "Chapters",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "父分类ID");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Chapters",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldComment: "分类名称");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedTime",
                table: "Chapters",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "最后修改时间");

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "Chapters",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "最后修改人");

            migrationBuilder.AlterColumn<int>(
                name: "Level",
                table: "Chapters",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "分类层级");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "Chapters",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否已删除");

            migrationBuilder.AlterColumn<string>(
                name: "Icon",
                table: "Chapters",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "分类图标");

            migrationBuilder.AlterColumn<string>(
                name: "ExtendedProperties",
                table: "Chapters",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "扩展属性");

            migrationBuilder.AlterColumn<bool>(
                name: "Enable",
                table: "Chapters",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否启用（已过时）");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Chapters",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "分类描述");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedTime",
                table: "Chapters",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldComment: "删除时间");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedTime",
                table: "Chapters",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldComment: "创建时间");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Chapters",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "创建人");

            migrationBuilder.AlterColumn<string>(
                name: "Cover",
                table: "Chapters",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true,
                oldComment: "分类封面图片");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Chapters",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "分类编码");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Chapters",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键ID")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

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
        }
    }
}
