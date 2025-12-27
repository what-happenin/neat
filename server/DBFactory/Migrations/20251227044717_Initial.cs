using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBFactory.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Adverts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    CallIndex = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Adverts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Areas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Areas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ArticleCategorys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    ChannelId = table.Column<int>(type: "int", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    CallIndex = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Content = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    SeoTitle = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    SeoKeyword = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SeoDescription = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AddBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleCategorys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ArticleLabels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleLabels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Chapters",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<long>(type: "bigint", nullable: false),
                    IsDirectory = table.Column<bool>(type: "bit", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    EstimatedMinutes = table.Column<int>(type: "int", nullable: false),
                    DifficultyLevel = table.Column<int>(type: "int", nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "分类名称"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "分类编码"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "分类描述"),
                    ParentId = table.Column<long>(type: "bigint", nullable: true, comment: "父分类ID"),
                    Level = table.Column<int>(type: "int", nullable: false, comment: "分类层级"),
                    Path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "分类路径"),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "分类图标"),
                    Cover = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "分类封面图片"),
                    Enable = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用（已过时）"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序值"),
                    ExtendedProperties = table.Column<string>(type: "text", nullable: true, comment: "扩展属性")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chapters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Chapters_Chapters_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Chapters",
                        principalColumn: "Id");
                },
                comment: "分类实体基类");

            migrationBuilder.CreateTable(
                name: "CourseCategories",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "分类颜色"),
                    ShowInNav = table.Column<bool>(type: "bit", nullable: false, comment: "是否显示在导航中"),
                    CourseCount = table.Column<int>(type: "int", nullable: false, comment: "分类下的课程数量"),
                    Remark = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "分类备注"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "分类名称"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "分类编码"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "分类描述"),
                    ParentId = table.Column<long>(type: "bigint", nullable: true, comment: "父分类ID"),
                    Level = table.Column<int>(type: "int", nullable: false, comment: "分类层级"),
                    Path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "分类路径"),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "分类图标"),
                    Cover = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "分类封面图片"),
                    Enable = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用（已过时）"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序值"),
                    ExtendedProperties = table.Column<string>(type: "text", nullable: true, comment: "扩展属性")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseCategories_CourseCategories_ParentId",
                        column: x => x.ParentId,
                        principalTable: "CourseCategories",
                        principalColumn: "Id");
                },
                comment: "课程分类表");

            migrationBuilder.CreateTable(
                name: "Feedbacks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReplyContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReplyBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ReplyTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Feedbacks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FileAssets",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerUserId = table.Column<int>(type: "int", nullable: false, comment: "所有者用户ID（冗余以便查询）"),
                    StorageProvider = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false, comment: "存储提供者(Local/Oss等)"),
                    Path = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false, comment: "文件路径（相对/绝对）"),
                    Sha256 = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "文件哈希（SHA256）"),
                    Size = table.Column<long>(type: "bigint", nullable: false, comment: "字节大小"),
                    ContentType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "内容类型"),
                    MetaJson = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "扩展元数据（JSON）"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileAssets", x => x.Id);
                },
                comment: "通用文件资产");

            migrationBuilder.CreateTable(
                name: "JobItems",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobId = table.Column<long>(type: "bigint", nullable: false, comment: "所属任务ID"),
                    Status = table.Column<int>(type: "int", nullable: false, comment: "明细状态（Pending:待处理；Running:进行中；Succeeded:成功；Failed:失败；Skipped:跳过；Canceled:已取消）"),
                    PayloadJson = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "原始负载（JSON，如文件/段落信息）"),
                    ResultJson = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "处理结果（JSON）"),
                    IssuesJson = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "问题列表（JSON）"),
                    FinishedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "完成时间"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobItems", x => x.Id);
                },
                comment: "通用任务明细表");

            migrationBuilder.CreateTable(
                name: "Jobs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobCategory = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false, comment: "任务类别（如：QO）"),
                    Status = table.Column<int>(type: "int", nullable: false, comment: "任务状态（Pending:待处理；Running:进行中；Succeeded:全部成功；Failed:全部失败；PartiallySucceeded:部分成功；Canceled:已取消）"),
                    Total = table.Column<int>(type: "int", nullable: false, comment: "总项数"),
                    Succeeded = table.Column<int>(type: "int", nullable: false, comment: "成功项数"),
                    Failed = table.Column<int>(type: "int", nullable: false, comment: "失败项数"),
                    Progress = table.Column<int>(type: "int", nullable: false, comment: "进度百分比 0-100"),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "开始时间"),
                    FinishedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "完成时间"),
                    MetaJson = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "任务元数据（JSON）"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jobs", x => x.Id);
                },
                comment: "通用任务表");

            migrationBuilder.CreateTable(
                name: "Links",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    TelPhone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    SiteUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    LogoUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    IsRecom = table.Column<byte>(type: "tinyint", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Links", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ManagerLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ControllerName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "控制器名称"),
                    ActionName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "Action名称"),
                    Method = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "请求方法(GET/POST/PUT/DELETE)"),
                    Path = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "请求路径"),
                    Query = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "请求URL参数"),
                    StatusCode = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "响应状态码"),
                    IP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "客户端IP"),
                    Duration = table.Column<long>(type: "bigint", nullable: false, comment: "耗时(毫秒)"),
                    BrowserInfo = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "浏览器信息"),
                    OsInfo = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "操作系统信息"),
                    RequestHeaders = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "请求头信息"),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "请求体(JSON)"),
                    ResponseBody = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "响应体(JSON)"),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "异常信息"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManagerLogs", x => x.Id);
                },
                comment: "可审计实体基类");

            migrationBuilder.CreateTable(
                name: "ManagerMenuModels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    NavType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    SubTitle = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IconUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Controller = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Resource = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManagerMenuModels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ManagerMenus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    ChannelId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    SubTitle = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IconUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    IsSystem = table.Column<byte>(type: "tinyint", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Controller = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Resource = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManagerMenus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemberGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Grade = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Exp = table.Column<int>(type: "int", nullable: false),
                    IsUpgrade = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDefault = table.Column<byte>(type: "tinyint", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotifyTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    CallIndex = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    TemplateId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSystem = table.Column<byte>(type: "tinyint", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifyTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    PayUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    NotifyUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuestionBanks",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "题库名称"),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "题库描述"),
                    CourseId = table.Column<long>(type: "bigint", nullable: true, comment: "所属课程ID"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    Cover = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "题库封面图片"),
                    Tags = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "题库标签"),
                    QuestionCount = table.Column<int>(type: "int", nullable: false, comment: "题目总数"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionBanks", x => x.Id);
                },
                comment: "可审计实体基类");

            migrationBuilder.CreateTable(
                name: "QuestionCategories",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionBankId = table.Column<long>(type: "bigint", nullable: false),
                    CourseId = table.Column<long>(type: "bigint", nullable: true),
                    QuestionCount = table.Column<int>(type: "int", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "分类名称"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "分类编码"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "分类描述"),
                    ParentId = table.Column<long>(type: "bigint", nullable: true, comment: "父分类ID"),
                    Level = table.Column<int>(type: "int", nullable: false, comment: "分类层级"),
                    Path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "分类路径"),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "分类图标"),
                    Cover = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "分类封面图片"),
                    Enable = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用（已过时）"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序值"),
                    ExtendedProperties = table.Column<string>(type: "text", nullable: true, comment: "扩展属性")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionCategories_QuestionCategories_ParentId",
                        column: x => x.ParentId,
                        principalTable: "QuestionCategories",
                        principalColumn: "Id");
                },
                comment: "分类实体基类");

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<int>(type: "int", nullable: false, comment: "题目类型"),
                    Title = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "题目标题"),
                    Content = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false, comment: "题目内容"),
                    Options = table.Column<string>(type: "text", nullable: true, comment: "选项内容（JSON）"),
                    Answer = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "正确答案"),
                    Explanation = table.Column<string>(type: "text", nullable: true, comment: "答案解析"),
                    Difficulty = table.Column<int>(type: "int", nullable: true, comment: "题目难度"),
                    Score = table.Column<decimal>(type: "decimal(5,2)", nullable: true, comment: "题目分值"),
                    QuestionBankId = table.Column<long>(type: "bigint", nullable: false, comment: "所属题库ID"),
                    CategoryId = table.Column<long>(type: "bigint", nullable: false, comment: "题目分类ID"),
                    CourseId = table.Column<long>(type: "bigint", nullable: true, comment: "所属课程ID"),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false, comment: "是否显示"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    Tags = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "题目标签"),
                    UsageCount = table.Column<int>(type: "int", nullable: false, comment: "使用次数"),
                    CorrectRate = table.Column<decimal>(type: "decimal(5,4)", nullable: false, comment: "正确率"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                },
                comment: "题目表");

            migrationBuilder.CreateTable(
                name: "Resources",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResourceType = table.Column<int>(type: "int", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    PageView = table.Column<int>(type: "int", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resources", x => x.Id);
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleType = table.Column<byte>(type: "tinyint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    IsSystem = table.Column<byte>(type: "tinyint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Schools",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ExpiredTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MaxUsers = table.Column<int>(type: "int", nullable: false),
                    CurrentUsers = table.Column<int>(type: "int", nullable: false),
                    RequirePostAudit = table.Column<bool>(type: "bit", nullable: false),
                    ShowLiveStream = table.Column<bool>(type: "bit", nullable: false),
                    AuthorizedCourseIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnableMultiLanguage = table.Column<bool>(type: "bit", nullable: false),
                    CanAccessRealTimeData = table.Column<bool>(type: "bit", nullable: false),
                    Edition = table.Column<byte>(type: "tinyint", nullable: false),
                    Language = table.Column<byte>(type: "tinyint", nullable: false),
                    CourseNavTemplate = table.Column<byte>(type: "tinyint", nullable: false),
                    IsTrainingAIEnabled = table.Column<bool>(type: "bit", nullable: false),
                    Logo = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Cover = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EstablishedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StudentCount = table.Column<int>(type: "int", nullable: true),
                    TeacherCount = table.Column<int>(type: "int", nullable: true),
                    ExtendedConfig = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schools", x => x.Id);
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "SiteMenus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    SubTitle = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    IconUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteMenus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    DirPath = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Logo = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Company = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Tel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Crod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Copyright = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SeoTitle = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SeoKeyword = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SeoDescription = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    IsDefault = table.Column<byte>(type: "tinyint", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sites", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SysConfigs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    JsonData = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SysConfigs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    RefreshToken = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    LastLoginIp = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LastLoginTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUserAgent = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    LoginCount = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkTemplates",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FormConfig = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FormFields = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ScoringRules = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TemplateType = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsSystemTemplate = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkTemplates", x => x.Id);
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "AdvertBanners",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdvertId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdvertBanners", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdvertBanners_Adverts_AdvertId",
                        column: x => x.AdvertId,
                        principalTable: "Adverts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Contents",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChapterId = table.Column<long>(type: "bigint", nullable: false),
                    CourseId = table.Column<long>(type: "bigint", nullable: true),
                    ContentType = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ContentData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Attachment = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    Video = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    ResourceUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsOptional = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    EstimatedMinutes = table.Column<int>(type: "int", nullable: false),
                    DifficultyLevel = table.Column<int>(type: "int", nullable: true),
                    CompletionCriteria = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PassScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ScorePoints = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContentId = table.Column<long>(type: "bigint", nullable: true),
                    TaskType = table.Column<int>(type: "int", nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contents_Chapters_ChapterId",
                        column: x => x.ChapterId,
                        principalTable: "Chapters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "可审计实体基类");

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "课程名称"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "课程编码 - 唯一标识"),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "课程描述"),
                    Summary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "课程简介"),
                    Cover = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "课程封面图片URL"),
                    Tags = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "课程标签（JSON格式）"),
                    Type = table.Column<int>(type: "int", nullable: false, comment: "课程类型 1=公开 2=私有"),
                    Level = table.Column<int>(type: "int", nullable: true, comment: "课程难度级别 1=初级 2=中级 3=高级 4=专家级"),
                    Status = table.Column<int>(type: "int", nullable: false, comment: "课程状态 0=草稿 1=已发布 2=已归档 3=已暂停"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "课程是否启用"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "课程排序"),
                    IsRecommended = table.Column<bool>(type: "bit", nullable: false, comment: "课程是否推荐"),
                    IsHot = table.Column<bool>(type: "bit", nullable: false, comment: "课程是否热门"),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "课程价格"),
                    OriginalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "课程原价"),
                    IsFree = table.Column<bool>(type: "bit", nullable: false, comment: "课程是否免费"),
                    MaxStudents = table.Column<int>(type: "int", nullable: true, comment: "课程最大学员数量"),
                    CurrentStudents = table.Column<int>(type: "int", nullable: false, comment: "课程当前学员数量"),
                    EstimatedHours = table.Column<int>(type: "int", nullable: true, comment: "课程预计学习时长（小时）"),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "课程开始时间"),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "课程结束时间"),
                    RegistrationDeadline = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "课程报名截止时间"),
                    Rating = table.Column<decimal>(type: "decimal(3,2)", nullable: true, comment: "课程评分"),
                    ReviewCount = table.Column<int>(type: "int", nullable: false, comment: "课程评价数量"),
                    ViewCount = table.Column<int>(type: "int", nullable: false, comment: "课程浏览次数"),
                    FavoriteCount = table.Column<int>(type: "int", nullable: false, comment: "课程收藏次数"),
                    InstructorId = table.Column<long>(type: "bigint", nullable: true, comment: "课程主讲师ID"),
                    CategoryId = table.Column<long>(type: "bigint", nullable: true, comment: "课程分类ID"),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: true, comment: "课程所属机构ID"),
                    CourseCategoryId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_CourseCategories_CourseCategoryId",
                        column: x => x.CourseCategoryId,
                        principalTable: "CourseCategories",
                        principalColumn: "Id");
                },
                comment: "课程表");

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
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）")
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
                name: "RoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleClaims_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClassInfos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    SchoolId = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsLiveStreamRestricted = table.Column<bool>(type: "bit", nullable: false),
                    IsShowCorrectAnswer = table.Column<bool>(type: "bit", nullable: false),
                    IsTrainingAIEnabled = table.Column<bool>(type: "bit", nullable: false),
                    ExpiredTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AuthorizedCourseGroupIds = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    MaxStudents = table.Column<int>(type: "int", nullable: true),
                    CurrentStudents = table.Column<int>(type: "int", nullable: false),
                    TeacherName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ExtendedConfig = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassInfos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassInfos_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "SiteChannels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsComment = table.Column<byte>(type: "tinyint", nullable: false),
                    IsAlbum = table.Column<byte>(type: "tinyint", nullable: false),
                    IsAttach = table.Column<byte>(type: "tinyint", nullable: false),
                    IsContribute = table.Column<byte>(type: "tinyint", nullable: false),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteChannels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteChannels_Sites_SiteId",
                        column: x => x.SiteId,
                        principalTable: "Sites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SiteDomains",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    Domain = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteDomains", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteDomains_Sites_SiteId",
                        column: x => x.SiteId,
                        principalTable: "Sites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SiteOAuths",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    ClientId = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    ClientSecret = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteOAuths", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteOAuths_Sites_SiteId",
                        column: x => x.SiteId,
                        principalTable: "Sites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SitePayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    PaymentId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Key1 = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    Key2 = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    Key3 = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    Key4 = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    Key5 = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SitePayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SitePayments_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SitePayments_Sites_SiteId",
                        column: x => x.SiteId,
                        principalTable: "Sites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Managers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Avatar = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    RealName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    IsAudit = table.Column<byte>(type: "tinyint", nullable: false),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSuperAdmin = table.Column<bool>(type: "bit", nullable: false),
                    ManagerCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Managers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Managers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "MemberAttachRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    AttachId = table.Column<long>(type: "bigint", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberAttachRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberAttachRecords_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MemberBalanceRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    CurrAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberBalanceRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberBalanceRecords_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MemberMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Content = table.Column<string>(type: "text", nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<byte>(type: "tinyint", nullable: false),
                    ReadTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberMessages_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MemberPointRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    CurrPoint = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberPointRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberPointRecords_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MemberRecharges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberRecharges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberRecharges_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ReferrerId = table.Column<int>(type: "int", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    Avatar = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    RealName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Sex = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Birthday = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Point = table.Column<int>(type: "int", nullable: false),
                    Exp = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    RegIp = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RegTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsReseller = table.Column<byte>(type: "tinyint", nullable: false),
                    OrderAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CommAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Members_MemberGroups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "MemberGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Members_Sites_SiteId",
                        column: x => x.SiteId,
                        principalTable: "Sites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Members_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserClaims_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_UserLogins_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_UserTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseResourceMaps",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<long>(type: "bigint", nullable: false),
                    ResourceId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseResourceMaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseResourceMaps_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseResourceMaps_Resources_ResourceId",
                        column: x => x.ResourceId,
                        principalTable: "Resources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "可审计实体基类");

            migrationBuilder.CreateTable(
                name: "Works",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<long>(type: "bigint", nullable: false),
                    ChapterId = table.Column<long>(type: "bigint", nullable: true),
                    TemplateId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Requirements = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkType = table.Column<int>(type: "int", nullable: false),
                    TotalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PassScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AllowLateSubmission = table.Column<bool>(type: "bit", nullable: false),
                    LateEndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LatePenaltyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxSubmissions = table.Column<int>(type: "int", nullable: false),
                    AutoGrading = table.Column<bool>(type: "bit", nullable: false),
                    PublishGrades = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DifficultyLevel = table.Column<int>(type: "int", nullable: false),
                    EstimatedMinutes = table.Column<int>(type: "int", nullable: false),
                    Attachments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Works", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Works_Chapters_ChapterId",
                        column: x => x.ChapterId,
                        principalTable: "Chapters",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Works_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Works_WorkTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "WorkTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "完整审计实体基类");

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
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）")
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
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）")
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
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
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
                name: "ManagerClasses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ManagerId = table.Column<long>(type: "bigint", nullable: false),
                    ClassId = table.Column<long>(type: "bigint", nullable: false),
                    RoleId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AssignedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EffectiveTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManagerClasses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManagerClasses_ClassInfos_ClassId",
                        column: x => x.ClassId,
                        principalTable: "ClassInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "ArticleContributes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    ChannelId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Source = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Author = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    FieldMeta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AlbumMeta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttachMeta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Zhaiyao = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Content = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleContributes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticleContributes_SiteChannels_ChannelId",
                        column: x => x.ChannelId,
                        principalTable: "SiteChannels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Articles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    ChannelId = table.Column<int>(type: "int", nullable: false),
                    CallIndex = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    Source = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Author = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    VideoUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SeoTitle = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    SeoKeyword = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SeoDescription = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Zhaiyao = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Content = table.Column<string>(type: "text", nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    Click = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    IsComment = table.Column<byte>(type: "tinyint", nullable: false),
                    CommentCount = table.Column<int>(type: "int", nullable: false),
                    LikeCount = table.Column<int>(type: "int", nullable: false),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Articles_SiteChannels_ChannelId",
                        column: x => x.ChannelId,
                        principalTable: "SiteChannels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SiteChannelFields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChannelId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ControlType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ItemOption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DefaultValue = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    IsPassword = table.Column<byte>(type: "tinyint", nullable: false),
                    IsRequired = table.Column<byte>(type: "tinyint", nullable: false),
                    EditorType = table.Column<byte>(type: "tinyint", nullable: false),
                    ValidTipMsg = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ValidErrorMsg = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ValidPattern = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteChannelFields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteChannelFields_SiteChannels_ChannelId",
                        column: x => x.ChannelId,
                        principalTable: "SiteChannels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SiteOAuthLogins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OAuthId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    OpenId = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteOAuthLogins", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteOAuthLogins_SiteOAuths_OAuthId",
                        column: x => x.OAuthId,
                        principalTable: "SiteOAuths",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SiteOAuthLogins_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderPayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RechargeId = table.Column<int>(type: "int", nullable: true),
                    TradeNo = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    PaymentId = table.Column<int>(type: "int", nullable: true),
                    TradeType = table.Column<byte>(type: "tinyint", nullable: false),
                    PaymentType = table.Column<byte>(type: "tinyint", nullable: true),
                    PaymentTitle = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    PaymentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompleteTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderPayments_MemberRecharges_RechargeId",
                        column: x => x.RechargeId,
                        principalTable: "MemberRecharges",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OrderPayments_SitePayments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "SitePayments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OrderPayments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkSubmits",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkId = table.Column<long>(type: "bigint", nullable: false),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    SubmissionCount = table.Column<int>(type: "int", nullable: false),
                    SubmissionData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Attachments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubmissionTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsLateSubmission = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsPassed = table.Column<bool>(type: "bit", nullable: true),
                    StudentNote = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SubmissionIp = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TimeSpent = table.Column<int>(type: "int", nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkSubmits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkSubmits_Works_WorkId",
                        column: x => x.WorkId,
                        principalTable: "Works",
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
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnswerSheets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnswerSheets_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AnswerSheets_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quizzes",
                        principalColumn: "Id");
                },
                comment: "可审计实体基类");

            migrationBuilder.CreateTable(
                name: "TestPaperStrategies",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "策略名称"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "策略描述"),
                    StrategyType = table.Column<int>(type: "int", nullable: false, comment: "策略类型 1=按题型组卷,2=按难度组卷,3=按分类比例,4=混合策略"),
                    DrawStrategy = table.Column<int>(type: "int", nullable: false, comment: "抽题策略 1=随机抽取,2=按难度比例抽取,3=按分类比例抽取,4=优先抽取高质量题目"),
                    QuestionType = table.Column<int>(type: "int", nullable: true, comment: "题型"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序序号"),
                    TestPaperId = table.Column<long>(type: "bigint", nullable: false, comment: "关联试卷Id"),
                    SectionId = table.Column<long>(type: "bigint", nullable: true, comment: "关联大题Id"),
                    QuestionCategoryId = table.Column<long>(type: "bigint", nullable: true, comment: "关联题目分类Id"),
                    UnlimitedDifficultyCount = table.Column<int>(type: "int", nullable: false, comment: "不限难度数量"),
                    EasyCount = table.Column<int>(type: "int", nullable: false, comment: "简单题数量"),
                    MediumCount = table.Column<int>(type: "int", nullable: false, comment: "中等题数量"),
                    HardCount = table.Column<int>(type: "int", nullable: false, comment: "困难题数量"),
                    ScorePerQuestion = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "每题分数"),
                    TotalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "总分数"),
                    ScoreByDifficulty = table.Column<bool>(type: "bit", nullable: false, comment: "按难度分配分数"),
                    EasyScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "简单题分数"),
                    MediumScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "中等题分数"),
                    HardScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "困难题分数"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）")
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
                name: "ArticleAlbums",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false),
                    ThumbPath = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    OriginalPath = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleAlbums", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticleAlbums_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArticleAttachs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    FileSize = table.Column<int>(type: "int", nullable: false),
                    FileExt = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Point = table.Column<int>(type: "int", nullable: false),
                    DownCount = table.Column<int>(type: "int", nullable: false),
                    SortId = table.Column<int>(type: "int", nullable: false),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleAttachs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticleAttachs_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArticleCategoryRelations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleCategoryRelations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticleCategoryRelations_ArticleCategorys_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ArticleCategorys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArticleCategoryRelations_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArticleComments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    ChannelId = table.Column<int>(type: "int", nullable: false),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false),
                    RootId = table.Column<int>(type: "int", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UserIp = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    AtUserId = table.Column<int>(type: "int", nullable: false),
                    AtUserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Content = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    LikeCount = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<byte>(type: "tinyint", nullable: false),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticleComments_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArticleComments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArticleFieldValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false),
                    FieldId = table.Column<int>(type: "int", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    FieldValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleFieldValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticleFieldValues_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArticleGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticleGroups_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArticleGroups_MemberGroups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "MemberGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArticleLabelRelations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false),
                    LabelId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleLabelRelations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticleLabelRelations_ArticleLabels_LabelId",
                        column: x => x.LabelId,
                        principalTable: "ArticleLabels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArticleLabelRelations_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArticleLikes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleLikes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticleLikes_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArticleLikes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkReviews",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubmissionId = table.Column<long>(type: "bigint", nullable: false),
                    TeacherId = table.Column<long>(type: "bigint", nullable: false),
                    ScoreDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsPassed = table.Column<bool>(type: "bit", nullable: false),
                    ReviewTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsFinalReview = table.Column<bool>(type: "bit", nullable: false),
                    ReviewRound = table.Column<int>(type: "int", nullable: false),
                    ReviewMinutes = table.Column<int>(type: "int", nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkReviews_WorkSubmits_SubmissionId",
                        column: x => x.SubmissionId,
                        principalTable: "WorkSubmits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "完整审计实体基类");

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
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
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

            migrationBuilder.CreateTable(
                name: "ArticleCommentLikes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CommentId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleCommentLikes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticleCommentLikes_ArticleComments_CommentId",
                        column: x => x.CommentId,
                        principalTable: "ArticleComments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdvertBanners_AdvertId",
                table: "AdvertBanners",
                column: "AdvertId");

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
                name: "IX_CreateId",
                table: "AnswerSheetItems",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "AnswerSheetItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "AnswerSheetItems",
                column: "OrgId");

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
                name: "IX_CreateId",
                table: "AnswerSheets",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "AnswerSheets",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleAlbums_ArticleId",
                table: "ArticleAlbums",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleAttachs_ArticleId",
                table: "ArticleAttachs",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleCategoryRelations_ArticleId",
                table: "ArticleCategoryRelations",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleCategoryRelations_CategoryId",
                table: "ArticleCategoryRelations",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleCommentLikes_CommentId",
                table: "ArticleCommentLikes",
                column: "CommentId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleComments_ArticleId",
                table: "ArticleComments",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleComments_UserId",
                table: "ArticleComments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleContributes_ChannelId",
                table: "ArticleContributes",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleFieldValues_ArticleId",
                table: "ArticleFieldValues",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleGroups_ArticleId",
                table: "ArticleGroups",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleGroups_GroupId",
                table: "ArticleGroups",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleLabelRelations_ArticleId",
                table: "ArticleLabelRelations",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleLabelRelations_LabelId",
                table: "ArticleLabelRelations",
                column: "LabelId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleLikes_ArticleId",
                table: "ArticleLikes",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleLikes_UserId",
                table: "ArticleLikes",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_ChannelId",
                table: "Articles",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_Chapters_ParentId",
                table: "Chapters",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Chapters",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Chapters",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Chapters",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Chapters",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassInfos_SchoolId",
                table: "ClassInfos",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "ClassInfos",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "ClassInfos",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "ClassInfos",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "ClassInfos",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Contents_ChapterId",
                table: "Contents",
                column: "ChapterId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Contents",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Contents",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Contents",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseCategory_IsActive_SortOrder",
                table: "CourseCategories",
                columns: new[] { "IsActive", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_CourseCategory_ParentId",
                table: "CourseCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "CourseCategories",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "CourseCategories",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "CourseCategories",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "CourseCategories",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseResourceMaps_CourseId",
                table: "CourseResourceMaps",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseResourceMaps_ResourceId",
                table: "CourseResourceMaps",
                column: "ResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "CourseResourceMaps",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "CourseResourceMaps",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "CourseResourceMaps",
                column: "OrgId");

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
                name: "IX_Courses_CourseCategoryId",
                table: "Courses",
                column: "CourseCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Courses",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Courses",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Courses",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Courses",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "FileAssets",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "FileAssets",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_FileAsset_OwnerUserId",
                table: "FileAssets",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FileAsset_Sha256",
                table: "FileAssets",
                column: "Sha256");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "FileAssets",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "FileAssets",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "JobItems",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "JobItems",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "JobItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_JobItem_JobId",
                table: "JobItems",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "JobItems",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Jobs",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Jobs",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Jobs",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Job_JobCategory",
                table: "Jobs",
                column: "JobCategory");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Jobs",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "ManagerClasses",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "ManagerClasses",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "ManagerClasses",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerClasses_ClassId",
                table: "ManagerClasses",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "ManagerClasses",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "ManagerLogs",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "ManagerLogs",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLogs_ActionName",
                table: "ManagerLogs",
                column: "ActionName");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLogs_ControllerName",
                table: "ManagerLogs",
                column: "ControllerName");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLogs_CreatedTime",
                table: "ManagerLogs",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLogs_Method",
                table: "ManagerLogs",
                column: "Method");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "ManagerLogs",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Managers",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Managers",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Managers",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Managers_UserId",
                table: "Managers",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Managers",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberAttachRecords_UserId",
                table: "MemberAttachRecords",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberBalanceRecords_UserId",
                table: "MemberBalanceRecords",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberMessages_UserId",
                table: "MemberMessages",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberPointRecords_UserId",
                table: "MemberPointRecords",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberRecharges_UserId",
                table: "MemberRecharges",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_GroupId",
                table: "Members",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_SiteId",
                table: "Members",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_UserId",
                table: "Members",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderPayments_PaymentId",
                table: "OrderPayments",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderPayments_RechargeId",
                table: "OrderPayments",
                column: "RechargeId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderPayments_UserId",
                table: "OrderPayments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "QuestionBanks",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "QuestionBanks",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "QuestionBanks",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionBanks_CourseId",
                table: "QuestionBanks",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "QuestionCategories",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "QuestionCategories",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "QuestionCategories",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "QuestionCategories",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionCategories_CourseId",
                table: "QuestionCategories",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionCategories_ParentId",
                table: "QuestionCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionCategories_QuestionBankId",
                table: "QuestionCategories",
                column: "QuestionBankId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Questions",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Questions",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Questions",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Questions",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_CategoryId",
                table: "Questions",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_CourseId",
                table: "Questions",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Quizzes",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Quizzes",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Quizzes",
                column: "OrgId");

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
                table: "Resources",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Resources",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Resources",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Resources",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleClaims_RoleId",
                table: "RoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "Roles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Schools",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Schools",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Schools",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Schools",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteChannelFields_ChannelId",
                table: "SiteChannelFields",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteChannels_SiteId",
                table: "SiteChannels",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteDomains_SiteId",
                table: "SiteDomains",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuthLogins_OAuthId",
                table: "SiteOAuthLogins",
                column: "OAuthId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuthLogins_UserId",
                table: "SiteOAuthLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuths_SiteId",
                table: "SiteOAuths",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_SitePayments_PaymentId",
                table: "SitePayments",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_SitePayments_SiteId",
                table: "SitePayments",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "TestPaperQuestions",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "TestPaperQuestions",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "TestPaperQuestions",
                column: "OrgId");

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
                name: "IX_CreateId",
                table: "TestPapers",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "TestPapers",
                column: "OrgId");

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
                name: "IX_CreateId",
                table: "TestPaperSection",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "TestPaperSection",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "TestPaperSection",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_TestPaperSection_TestPaperId",
                table: "TestPaperSection",
                column: "TestPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "TestPaperStrategies",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "TestPaperStrategies",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "TestPaperStrategies",
                column: "OrgId");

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

            migrationBuilder.CreateIndex(
                name: "IX_UserClaims_UserId",
                table: "UserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogins_UserId",
                table: "UserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "Users",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Users",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "WorkReviews",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "WorkReviews",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "WorkReviews",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "WorkReviews",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkReviews_SubmissionId",
                table: "WorkReviews",
                column: "SubmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Works",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Works",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Works",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Works",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Works_ChapterId",
                table: "Works",
                column: "ChapterId");

            migrationBuilder.CreateIndex(
                name: "IX_Works_CourseId",
                table: "Works",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Works_TemplateId",
                table: "Works",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "WorkSubmits",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "WorkSubmits",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "WorkSubmits",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "WorkSubmits",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkSubmits_WorkId",
                table: "WorkSubmits",
                column: "WorkId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "WorkTemplates",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "WorkTemplates",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "WorkTemplates",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "WorkTemplates",
                column: "OrgId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdvertBanners");

            migrationBuilder.DropTable(
                name: "AnswerSheetItems");

            migrationBuilder.DropTable(
                name: "Areas");

            migrationBuilder.DropTable(
                name: "ArticleAlbums");

            migrationBuilder.DropTable(
                name: "ArticleAttachs");

            migrationBuilder.DropTable(
                name: "ArticleCategoryRelations");

            migrationBuilder.DropTable(
                name: "ArticleCommentLikes");

            migrationBuilder.DropTable(
                name: "ArticleContributes");

            migrationBuilder.DropTable(
                name: "ArticleFieldValues");

            migrationBuilder.DropTable(
                name: "ArticleGroups");

            migrationBuilder.DropTable(
                name: "ArticleLabelRelations");

            migrationBuilder.DropTable(
                name: "ArticleLikes");

            migrationBuilder.DropTable(
                name: "Contents");

            migrationBuilder.DropTable(
                name: "CourseResourceMaps");

            migrationBuilder.DropTable(
                name: "Feedbacks");

            migrationBuilder.DropTable(
                name: "FileAssets");

            migrationBuilder.DropTable(
                name: "JobItems");

            migrationBuilder.DropTable(
                name: "Jobs");

            migrationBuilder.DropTable(
                name: "Links");

            migrationBuilder.DropTable(
                name: "ManagerClasses");

            migrationBuilder.DropTable(
                name: "ManagerLogs");

            migrationBuilder.DropTable(
                name: "ManagerMenuModels");

            migrationBuilder.DropTable(
                name: "ManagerMenus");

            migrationBuilder.DropTable(
                name: "Managers");

            migrationBuilder.DropTable(
                name: "MemberAttachRecords");

            migrationBuilder.DropTable(
                name: "MemberBalanceRecords");

            migrationBuilder.DropTable(
                name: "MemberMessages");

            migrationBuilder.DropTable(
                name: "MemberPointRecords");

            migrationBuilder.DropTable(
                name: "NotifyTemplates");

            migrationBuilder.DropTable(
                name: "OrderPayments");

            migrationBuilder.DropTable(
                name: "RoleClaims");

            migrationBuilder.DropTable(
                name: "SiteChannelFields");

            migrationBuilder.DropTable(
                name: "SiteDomains");

            migrationBuilder.DropTable(
                name: "SiteMenus");

            migrationBuilder.DropTable(
                name: "SiteOAuthLogins");

            migrationBuilder.DropTable(
                name: "SysConfigs");

            migrationBuilder.DropTable(
                name: "TestPaperStrategies");

            migrationBuilder.DropTable(
                name: "UserClaims");

            migrationBuilder.DropTable(
                name: "UserLogins");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "UserTokens");

            migrationBuilder.DropTable(
                name: "WorkReviews");

            migrationBuilder.DropTable(
                name: "Adverts");

            migrationBuilder.DropTable(
                name: "AnswerSheets");

            migrationBuilder.DropTable(
                name: "TestPaperQuestions");

            migrationBuilder.DropTable(
                name: "ArticleCategorys");

            migrationBuilder.DropTable(
                name: "ArticleComments");

            migrationBuilder.DropTable(
                name: "ArticleLabels");

            migrationBuilder.DropTable(
                name: "Resources");

            migrationBuilder.DropTable(
                name: "ClassInfos");

            migrationBuilder.DropTable(
                name: "MemberRecharges");

            migrationBuilder.DropTable(
                name: "SitePayments");

            migrationBuilder.DropTable(
                name: "SiteOAuths");

            migrationBuilder.DropTable(
                name: "QuestionCategories");

            migrationBuilder.DropTable(
                name: "TestPaperSection");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "WorkSubmits");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "Quizzes");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Articles");

            migrationBuilder.DropTable(
                name: "Schools");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Works");

            migrationBuilder.DropTable(
                name: "MemberGroups");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "TestPapers");

            migrationBuilder.DropTable(
                name: "SiteChannels");

            migrationBuilder.DropTable(
                name: "Chapters");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "WorkTemplates");

            migrationBuilder.DropTable(
                name: "QuestionBanks");

            migrationBuilder.DropTable(
                name: "Sites");

            migrationBuilder.DropTable(
                name: "CourseCategories");
        }
    }
}
