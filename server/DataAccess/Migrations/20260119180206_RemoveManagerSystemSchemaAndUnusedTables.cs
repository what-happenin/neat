using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemoveManagerSystemSchemaAndUnusedTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ManagerClass",
                schema: "system");

            migrationBuilder.DropTable(
                name: "ClassInfo",
                schema: "system");

            migrationBuilder.DropTable(
                name: "School",
                schema: "system");

            migrationBuilder.DropIndex(
                name: "IX_ManagerMenu_ParentId",
                schema: "system",
                table: "ManagerMenu");

            migrationBuilder.RenameTable(
                name: "ManagerMenuModel",
                schema: "system",
                newName: "ManagerMenuModel");

            migrationBuilder.RenameTable(
                name: "ManagerMenu",
                schema: "system",
                newName: "ManagerMenu");

            migrationBuilder.RenameTable(
                name: "ManagerLog",
                schema: "system",
                newName: "ManagerLog");

            migrationBuilder.RenameTable(
                name: "Manager",
                schema: "system",
                newName: "Manager");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "ManagerMenuModel",
                newName: "ManagerMenuModel",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "ManagerMenu",
                newName: "ManagerMenu",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "ManagerLog",
                newName: "ManagerLog",
                newSchema: "system");

            migrationBuilder.RenameTable(
                name: "Manager",
                newName: "Manager",
                newSchema: "system");

            migrationBuilder.CreateTable(
                name: "School",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "学校地址"),
                    AuthorizedCourseIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CanAccessRealTimeData = table.Column<bool>(type: "bit", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "学校编码"),
                    CourseNavTemplate = table.Column<byte>(type: "tinyint", nullable: false),
                    Cover = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CurrentUsers = table.Column<int>(type: "int", nullable: false),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "学校描述"),
                    Edition = table.Column<byte>(type: "tinyint", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EnableMultiLanguage = table.Column<bool>(type: "bit", nullable: false),
                    EstablishedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiredTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "授权到期时间"),
                    ExtendedConfig = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    IsTrainingAIEnabled = table.Column<bool>(type: "bit", nullable: false),
                    Language = table.Column<byte>(type: "tinyint", nullable: false),
                    Logo = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    MaxUsers = table.Column<int>(type: "int", nullable: false, comment: "最大用户数量"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "学校名称"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "联系电话"),
                    RequirePostAudit = table.Column<bool>(type: "bit", nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "学校简称"),
                    ShowLiveStream = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "学校状态"),
                    StudentCount = table.Column<int>(type: "int", nullable: true),
                    TeacherCount = table.Column<int>(type: "int", nullable: true),
                    Type = table.Column<byte>(type: "tinyint", nullable: false, comment: "学校类型"),
                    Website = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "学校网站")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_School", static x => x.Id);
                },
                comment: "学校信息");

            migrationBuilder.CreateTable(
                name: "ClassInfo",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolId = table.Column<long>(type: "bigint", nullable: false, comment: "所属学校ID"),
                    AuthorizedCourseGroupIds = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true, comment: "授权课程组ID列表"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "班级编码"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CurrentStudents = table.Column<int>(type: "int", nullable: false),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间"),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "班级描述"),
                    ExpiredTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "授权到期时间"),
                    ExtendedConfig = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    IsLiveStreamRestricted = table.Column<bool>(type: "bit", nullable: false, comment: "限制直播功能"),
                    IsShowCorrectAnswer = table.Column<bool>(type: "bit", nullable: false, comment: "显示正确答案"),
                    IsTrainingAIEnabled = table.Column<bool>(type: "bit", nullable: false, comment: "启用实训AI"),
                    MaxStudents = table.Column<int>(type: "int", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "班级名称"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "班级状态"),
                    TeacherName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Type = table.Column<byte>(type: "tinyint", nullable: false, comment: "班级类型")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_ClassInfo", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassInfo_School_SchoolId",
                        column: static x => x.SchoolId,
                        principalSchema: "system",
                        principalTable: "School",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "班级信息");

            migrationBuilder.CreateTable(
                name: "ManagerClass",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<long>(type: "bigint", nullable: false, comment: "班级ID"),
                    AssignedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "分配时间"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间"),
                    EffectiveTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "生效时间"),
                    ExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "失效时间"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    ManagerId = table.Column<long>(type: "bigint", nullable: false, comment: "管理员ID"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "备注"),
                    RoleId = table.Column<long>(type: "bigint", nullable: false, comment: "角色ID")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_ManagerClass", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManagerClass_ClassInfo_ClassId",
                        column: static x => x.ClassId,
                        principalSchema: "system",
                        principalTable: "ClassInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "管理员班级关联");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_ParentId",
                schema: "system",
                table: "ManagerMenu",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassInfo_Code",
                schema: "system",
                table: "ClassInfo",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_ClassInfo_IsActive",
                schema: "system",
                table: "ClassInfo",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ClassInfo_SchoolId",
                schema: "system",
                table: "ClassInfo",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassInfo_Status",
                schema: "system",
                table: "ClassInfo",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "system",
                table: "ClassInfo",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "ClassInfo",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "system",
                table: "ClassInfo",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "ClassInfo",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "system",
                table: "ManagerClass",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "ManagerClass",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "system",
                table: "ManagerClass",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerClass_ClassId",
                schema: "system",
                table: "ManagerClass",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerClass_ManagerId",
                schema: "system",
                table: "ManagerClass",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerClass_RoleId",
                schema: "system",
                table: "ManagerClass",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "ManagerClass",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "system",
                table: "School",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "School",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "system",
                table: "School",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "School",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_School_Code",
                schema: "system",
                table: "School",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_School_IsActive",
                schema: "system",
                table: "School",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_School_Status",
                schema: "system",
                table: "School",
                column: "Status");
        }
    }
}
