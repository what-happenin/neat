using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "app");

            migrationBuilder.EnsureSchema(
                name: "article");

            migrationBuilder.EnsureSchema(
                name: "testing");

            migrationBuilder.EnsureSchema(
                name: "system");

            migrationBuilder.EnsureSchema(
                name: "member");

            migrationBuilder.EnsureSchema(
                name: "learning");

            migrationBuilder.EnsureSchema(
                name: "order");

            migrationBuilder.CreateTable(
                name: "Advert",
                schema: "app",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "站点ID"),
                    CallIndex = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "调用标识"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "广告位名称"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Advert", static x => x.Id);
                },
                comment: "广告位");

            migrationBuilder.CreateTable(
                name: "Area",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: false, comment: "父级ID"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标题"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Area", static x => x.Id);
                },
                comment: "全国省市区");

            migrationBuilder.CreateTable(
                name: "Category",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "所属站点ID"),
                    ChannelId = table.Column<int>(type: "int", nullable: false, comment: "所属频道ID"),
                    ParentId = table.Column<int>(type: "int", nullable: false, comment: "所属父类ID"),
                    CallIndex = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "调用标识"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标题"),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "图片地址"),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "外部链接"),
                    Content = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true, comment: "内容介绍"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    SeoTitle = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "SEO标题"),
                    SeoKeyword = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "SEO关健字"),
                    SeoDescription = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "SEO描述"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态(0正常1禁用)"),
                    AddBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Category", static x => x.Id);
                },
                comment: "文章类别");

            migrationBuilder.CreateTable(
                name: "Chapter",
                schema: "learning",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Chapter", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Chapter_Chapter_ParentId",
                        column: static x => x.ParentId,
                        principalSchema: "learning",
                        principalTable: "Chapter",
                        principalColumn: "Id");
                },
                comment: "分类实体基类");

            migrationBuilder.CreateTable(
                name: "Config",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "配置类型"),
                    JsonData = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "Json格式数据")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Config", static x => x.Id);
                },
                comment: "系统配置");

            migrationBuilder.CreateTable(
                name: "CourseCategory",
                schema: "learning",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_CourseCategory", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseCategory_CourseCategory_ParentId",
                        column: static x => x.ParentId,
                        principalSchema: "learning",
                        principalTable: "CourseCategory",
                        principalColumn: "Id");
                },
                comment: "课程分类表");

            migrationBuilder.CreateTable(
                name: "Feedback",
                schema: "app",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "所属站点ID"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "留言内容"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "留言时间"),
                    ReplyContent = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "回复内容"),
                    ReplyBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "回复人"),
                    ReplyTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "回复时间"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态(0未审核1正常)")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Feedback", static x => x.Id);
                },
                comment: "留言反馈");

            migrationBuilder.CreateTable(
                name: "FileAsset",
                schema: "system",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_FileAsset", static x => x.Id);
                },
                comment: "通用文件资产");

            migrationBuilder.CreateTable(
                name: "Group",
                schema: "member",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "组名称"),
                    Grade = table.Column<int>(type: "int", nullable: false, comment: "等级排序"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "升级所需预存款"),
                    Exp = table.Column<int>(type: "int", nullable: false, comment: "升级所需经验值"),
                    IsUpgrade = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否参与升级"),
                    IsDefault = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否默认"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态(0正常1不启用)"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Group", static x => x.Id);
                },
                comment: "会员组表");

            migrationBuilder.CreateTable(
                name: "Job",
                schema: "system",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Job", static x => x.Id);
                },
                comment: "通用任务表");

            migrationBuilder.CreateTable(
                name: "JobItem",
                schema: "system",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_JobItem", static x => x.Id);
                },
                comment: "通用任务明细表");

            migrationBuilder.CreateTable(
                name: "Label",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标签标题"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态(0正常1禁用)"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Label", static x => x.Id);
                },
                comment: "文章标签");

            migrationBuilder.CreateTable(
                name: "Links",
                schema: "app",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "站点ID"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "网站标题"),
                    TelPhone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "联系电话"),
                    SiteUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "网址"),
                    LogoUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "网站LOGO"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    IsRecom = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否推荐(0不推荐1推荐)"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态(0未审核1正常)"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Links", static x => x.Id);
                },
                comment: "友情链接");

            migrationBuilder.CreateTable(
                name: "ManagerLog",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "用户名"),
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_ManagerLog", static x => x.Id);
                },
                comment: "管理日志");

            migrationBuilder.CreateTable(
                name: "ManagerMenu",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: false, comment: "父导航ID"),
                    ChannelId = table.Column<int>(type: "int", nullable: false, comment: "所属频道ID"),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "导航标识"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标题"),
                    SubTitle = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "副标题"),
                    IconUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "图标地址"),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "链接地址"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态"),
                    IsSystem = table.Column<byte>(type: "tinyint", nullable: false, comment: "系统默认"),
                    Remark = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "备注说明"),
                    Controller = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "控制器名称"),
                    Resource = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_ManagerMenu", static x => x.Id);
                },
                comment: "导航菜单");

            migrationBuilder.CreateTable(
                name: "ManagerMenuModel",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: false, comment: "父节点ID"),
                    NavType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "导航类型"),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "导航标识"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标题"),
                    SubTitle = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "副标题"),
                    IconUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "图标地址"),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "链接地址"),
                    Controller = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "控制器名称"),
                    Resource = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "资源权限"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_ManagerMenuModel", static x => x.Id);
                },
                comment: "导航菜单生成模型");

            migrationBuilder.CreateTable(
                name: "Menu",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: false, comment: "所属父级"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "菜单标题"),
                    SubTitle = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "副标题"),
                    IconUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "图标地址"),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "链接地址"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态"),
                    Remark = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "备注说明"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Menu", static x => x.Id);
                },
                comment: "站点菜单");

            migrationBuilder.CreateTable(
                name: "NotifyTemplate",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<byte>(type: "tinyint", nullable: false, comment: "模板类型"),
                    CallIndex = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "调用名称"),
                    Title = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "标题"),
                    TemplateId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "模板标识"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "内容"),
                    IsSystem = table.Column<byte>(type: "tinyint", nullable: false, comment: "系统默认"),
                    UpdateTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "更新时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_NotifyTemplate", static x => x.Id);
                },
                comment: "系统通知模板");

            migrationBuilder.CreateTable(
                name: "Payment",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "支付名称"),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "显示图片"),
                    Remark = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "备注说明"),
                    Type = table.Column<byte>(type: "tinyint", nullable: false, comment: "收款类型"),
                    PayUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "支付接口页面"),
                    NotifyUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "支付通知页面"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Payment", static x => x.Id);
                },
                comment: "支付方式");

            migrationBuilder.CreateTable(
                name: "Question",
                schema: "testing",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Question", static x => x.Id);
                },
                comment: "题目表");

            migrationBuilder.CreateTable(
                name: "QuestionBank",
                schema: "testing",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_QuestionBank", static x => x.Id);
                },
                comment: "题库表");

            migrationBuilder.CreateTable(
                name: "QuestionCategory",
                schema: "testing",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionBankId = table.Column<long>(type: "bigint", nullable: false, comment: "所属题库ID"),
                    CourseId = table.Column<long>(type: "bigint", nullable: true, comment: "所属课程ID"),
                    QuestionCount = table.Column<int>(type: "int", nullable: false, comment: "题目数量"),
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_QuestionCategory", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionCategory_QuestionCategory_ParentId",
                        column: static x => x.ParentId,
                        principalSchema: "testing",
                        principalTable: "QuestionCategory",
                        principalColumn: "Id");
                },
                comment: "题目分类");

            migrationBuilder.CreateTable(
                name: "Resource",
                schema: "learning",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Resource", static x => x.Id);
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "Role",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleType = table.Column<byte>(type: "tinyint", nullable: false, comment: "角色类型"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "备注名"),
                    IsSystem = table.Column<byte>(type: "tinyint", nullable: false, comment: "系统默认"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Role", static x => x.Id);
                },
                comment: "应用角色");

            migrationBuilder.CreateTable(
                name: "School",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "学校名称"),
                    ShortName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "学校简称"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "学校编码"),
                    Type = table.Column<byte>(type: "tinyint", nullable: false, comment: "学校类型"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "学校状态"),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "学校地址"),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "联系电话"),
                    Website = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "学校网站"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "学校描述"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    ExpiredTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "授权到期时间"),
                    MaxUsers = table.Column<int>(type: "int", nullable: false, comment: "最大用户数量"),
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_School", static x => x.Id);
                },
                comment: "学校信息");

            migrationBuilder.CreateTable(
                name: "Site",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "站点英文名"),
                    DirPath = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "模板目录名"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "标题"),
                    Logo = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "网站LOGO"),
                    Company = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "单位名称"),
                    Address = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "单位地址"),
                    Tel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "联系电话"),
                    Fax = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "传真号码"),
                    Email = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "电子邮箱"),
                    Crod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "备案号"),
                    Copyright = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "版权信息"),
                    SeoTitle = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "SEO标题"),
                    SeoKeyword = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "SEO关健字"),
                    SeoDescription = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "SEO描述"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    IsDefault = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否默认站"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Site", static x => x.Id);
                },
                comment: "站点列表");

            migrationBuilder.CreateTable(
                name: "User",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "账户状态"),
                    RefreshToken = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "刷新Token"),
                    LastLoginIp = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "最后登录IP"),
                    LastLoginTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后登录时间"),
                    LastUserAgent = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "最后登录用户代理"),
                    LoginCount = table.Column<int>(type: "int", nullable: false, comment: "登录次数"),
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_User", static x => x.Id);
                },
                comment: "应用用户");

            migrationBuilder.CreateTable(
                name: "WorkTemplate",
                schema: "learning",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_WorkTemplate", static x => x.Id);
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "AdvertBanner",
                schema: "app",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdvertId = table.Column<int>(type: "int", nullable: false, comment: "所属广告位ID"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "广告名称"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "广告内容"),
                    FilePath = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "上传文件"),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "链接地址"),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "开始时间"),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "结束时间"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态(0关闭1开启)"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_AdvertBanner", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdvertBanner_Advert_AdvertId",
                        column: static x => x.AdvertId,
                        principalSchema: "app",
                        principalTable: "Advert",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "广告内容");

            migrationBuilder.CreateTable(
                name: "Content",
                schema: "learning",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SnowId = table.Column<long>(type: "bigint", nullable: false, comment: "业务唯一ID (Snowflake)"),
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Content", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Content_Chapter_ChapterId",
                        column: static x => x.ChapterId,
                        principalSchema: "learning",
                        principalTable: "Chapter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "可审计实体基类");

            migrationBuilder.CreateTable(
                name: "Course",
                schema: "learning",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Course", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Course_CourseCategory_CourseCategoryId",
                        column: static x => x.CourseCategoryId,
                        principalSchema: "learning",
                        principalTable: "CourseCategory",
                        principalColumn: "Id");
                },
                comment: "课程表");

            migrationBuilder.CreateTable(
                name: "Paper",
                schema: "testing",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Paper", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Paper_QuestionBank_QuestionBankId",
                        column: static x => x.QuestionBankId,
                        principalSchema: "testing",
                        principalTable: "QuestionBank",
                        principalColumn: "Id");
                },
                comment: "试卷表");

            migrationBuilder.CreateTable(
                name: "RoleClaim",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_RoleClaim", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleClaim_Role_RoleId",
                        column: static x => x.RoleId,
                        principalSchema: "system",
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClassInfo",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "班级名称"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "班级编码"),
                    Type = table.Column<byte>(type: "tinyint", nullable: false, comment: "班级类型"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "班级状态"),
                    SchoolId = table.Column<long>(type: "bigint", nullable: false, comment: "所属学校ID"),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "班级描述"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    IsLiveStreamRestricted = table.Column<bool>(type: "bit", nullable: false, comment: "限制直播功能"),
                    IsShowCorrectAnswer = table.Column<bool>(type: "bit", nullable: false, comment: "显示正确答案"),
                    IsTrainingAIEnabled = table.Column<bool>(type: "bit", nullable: false, comment: "启用实训AI"),
                    ExpiredTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "授权到期时间"),
                    AuthorizedCourseGroupIds = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true, comment: "授权课程组ID列表"),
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
                name: "Channel",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "所属站点ID"),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "频道名称"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "频道标题"),
                    IsComment = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否开启评论"),
                    IsAlbum = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否开启相册"),
                    IsAttach = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否开启附件"),
                    IsContribute = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否允许投稿"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Channel", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Channel_Site_SiteId",
                        column: static x => x.SiteId,
                        principalSchema: "system",
                        principalTable: "Site",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "站点频道");

            migrationBuilder.CreateTable(
                name: "SiteDomain",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "所属站点ID"),
                    Domain = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "站点域名"),
                    Remark = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "备注说明")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_SiteDomain", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteDomain_Site_SiteId",
                        column: static x => x.SiteId,
                        principalSchema: "system",
                        principalTable: "Site",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "站点域名");

            migrationBuilder.CreateTable(
                name: "SiteOAuth",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "所属站点ID"),
                    Provider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "平台标识"),
                    Type = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "接口类型"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标题"),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "显示图标"),
                    ClientId = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "AppId"),
                    ClientSecret = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "AppKey"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_SiteOAuth", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteOAuth_Site_SiteId",
                        column: static x => x.SiteId,
                        principalSchema: "system",
                        principalTable: "Site",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "第三方开放平台");

            migrationBuilder.CreateTable(
                name: "SitePayment",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "所属站点ID"),
                    PaymentId = table.Column<int>(type: "int", nullable: false, comment: "支付方式ID"),
                    Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "接口类型"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标题"),
                    Key1 = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true, comment: "通讯密钥1"),
                    Key2 = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true, comment: "通讯密钥2"),
                    Key3 = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true, comment: "通讯密钥3"),
                    Key4 = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true, comment: "通讯密钥4"),
                    Key5 = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true, comment: "通讯密钥5"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_SitePayment", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_SitePayment_Payment_PaymentId",
                        column: static x => x.PaymentId,
                        principalSchema: "system",
                        principalTable: "Payment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SitePayment_Site_SiteId",
                        column: static x => x.SiteId,
                        principalSchema: "system",
                        principalTable: "Site",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "站点支付方式");

            migrationBuilder.CreateTable(
                name: "AttachRecord",
                schema: "member",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "所属用户ID"),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "用户名"),
                    AttachId = table.Column<long>(type: "bigint", nullable: false, comment: "所属附件ID"),
                    FileName = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "文件名称"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_AttachRecord", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttachRecord_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "会员附件记录表");

            migrationBuilder.CreateTable(
                name: "BalanceRecord",
                schema: "member",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "所属用户ID"),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "用户名"),
                    CurrAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "当前金额"),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "增减金额"),
                    Description = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "备注说明"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_BalanceRecord", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_BalanceRecord_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "会员余额记录表");

            migrationBuilder.CreateTable(
                name: "Manager",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "所属用户ID"),
                    Avatar = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "头像"),
                    RealName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "姓名"),
                    IsAudit = table.Column<byte>(type: "tinyint", nullable: false, comment: "启用发布审核"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    IsSuperAdmin = table.Column<bool>(type: "bit", nullable: false, comment: "是否超级管理员"),
                    ManagerCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, comment: "管理员编码"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Manager", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Manager_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "管理员信息");

            migrationBuilder.CreateTable(
                name: "Member",
                schema: "member",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "所属站点ID"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "所属用户ID"),
                    ReferrerId = table.Column<int>(type: "int", nullable: false, comment: "推荐用户ID"),
                    GroupId = table.Column<int>(type: "int", nullable: false, comment: "所属会员组ID"),
                    Avatar = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "会员头像"),
                    RealName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "姓名"),
                    Sex = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "性别"),
                    Birthday = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "生日"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "余额"),
                    Point = table.Column<int>(type: "int", nullable: false, comment: "积分"),
                    Exp = table.Column<int>(type: "int", nullable: false, comment: "经验值"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态(0正常1待审2黑名单)"),
                    RegIp = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "注册IP"),
                    RegTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "注册时间"),
                    IsReseller = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否分销商"),
                    OrderAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "消费总金额"),
                    CommAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "佣金总金额"),
                    ExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "到期时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Member", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Member_Group_GroupId",
                        column: static x => x.GroupId,
                        principalSchema: "member",
                        principalTable: "Group",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Member_Site_SiteId",
                        column: static x => x.SiteId,
                        principalSchema: "system",
                        principalTable: "Site",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Member_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "会员主表");

            migrationBuilder.CreateTable(
                name: "Message",
                schema: "member",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "接收用户ID"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标题"),
                    Content = table.Column<string>(type: "text", nullable: true, comment: "内容"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    IsRead = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否已读"),
                    ReadTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "读取时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Message", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Message_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "站内消息表");

            migrationBuilder.CreateTable(
                name: "PointRecord",
                schema: "member",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "所属用户ID"),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "用户名"),
                    CurrPoint = table.Column<int>(type: "int", nullable: false, comment: "当前积分"),
                    Value = table.Column<int>(type: "int", nullable: false, comment: "增减积分"),
                    Description = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "备注说明"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_PointRecord", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_PointRecord_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "会员积分记录表");

            migrationBuilder.CreateTable(
                name: "Recharge",
                schema: "member",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "所属用户ID"),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "用户名"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "充值金额"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "充值状态(0待办1完成2取消)"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Recharge", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recharge_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "会员充值表");

            migrationBuilder.CreateTable(
                name: "UserClaim",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_UserClaim", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserClaim_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserLogin",
                schema: "system",
                columns: static table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_UserLogin", static x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_UserLogin_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRole",
                schema: "system",
                columns: static table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_UserRole", static x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRole_Role_RoleId",
                        column: static x => x.RoleId,
                        principalSchema: "system",
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRole_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserToken",
                schema: "system",
                columns: static table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_UserToken", static x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_UserToken_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseResourceMap",
                schema: "learning",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_CourseResourceMap", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseResourceMap_Course_CourseId",
                        column: static x => x.CourseId,
                        principalSchema: "learning",
                        principalTable: "Course",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseResourceMap_Resource_ResourceId",
                        column: static x => x.ResourceId,
                        principalSchema: "learning",
                        principalTable: "Resource",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "可审计实体基类");

            migrationBuilder.CreateTable(
                name: "Work",
                schema: "learning",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Work", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Work_Chapter_ChapterId",
                        column: static x => x.ChapterId,
                        principalSchema: "learning",
                        principalTable: "Chapter",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Work_Course_CourseId",
                        column: static x => x.CourseId,
                        principalSchema: "learning",
                        principalTable: "Course",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Work_WorkTemplate_TemplateId",
                        column: static x => x.TemplateId,
                        principalSchema: "learning",
                        principalTable: "WorkTemplate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "PaperQuestion",
                schema: "testing",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_PaperQuestion", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaperQuestion_Paper_TestPaperId",
                        column: static x => x.TestPaperId,
                        principalSchema: "testing",
                        principalTable: "Paper",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaperQuestion_Question_QuestionId",
                        column: static x => x.QuestionId,
                        principalSchema: "testing",
                        principalTable: "Question",
                        principalColumn: "Id");
                },
                comment: "试卷题目表");

            migrationBuilder.CreateTable(
                name: "PaperSection",
                schema: "testing",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_PaperSection", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaperSection_Paper_TestPaperId",
                        column: static x => x.TestPaperId,
                        principalSchema: "testing",
                        principalTable: "Paper",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "试卷大题表");

            migrationBuilder.CreateTable(
                name: "Quiz",
                schema: "testing",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Quiz", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quiz_Course_CourseId",
                        column: static x => x.CourseId,
                        principalSchema: "learning",
                        principalTable: "Course",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Quiz_Paper_TestPaperId",
                        column: static x => x.TestPaperId,
                        principalSchema: "testing",
                        principalTable: "Paper",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Quiz_Paper_TestPaperId1",
                        column: static x => x.TestPaperId1,
                        principalSchema: "testing",
                        principalTable: "Paper",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "测验(包括:考试/作业/练习/比赛等所有类型的测验)");

            migrationBuilder.CreateTable(
                name: "ManagerClass",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ManagerId = table.Column<long>(type: "bigint", nullable: false, comment: "管理员ID"),
                    ClassId = table.Column<long>(type: "bigint", nullable: false, comment: "班级ID"),
                    RoleId = table.Column<long>(type: "bigint", nullable: false, comment: "角色ID"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    AssignedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "分配时间"),
                    EffectiveTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "生效时间"),
                    ExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "失效时间"),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "备注"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<int>(type: "int", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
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

            migrationBuilder.CreateTable(
                name: "Article",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "所属站点ID"),
                    ChannelId = table.Column<int>(type: "int", nullable: false, comment: "所属频道ID"),
                    CallIndex = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "调用标识"),
                    Title = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "标题"),
                    Source = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "来源"),
                    Author = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "作者"),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "外部链接"),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "图片地址"),
                    VideoUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "视频地址"),
                    SeoTitle = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "SEO标题"),
                    SeoKeyword = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "SEO关健字"),
                    SeoDescription = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "SEO描述"),
                    Zhaiyao = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "内容摘要"),
                    Content = table.Column<string>(type: "text", nullable: true, comment: "内容"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    Click = table.Column<int>(type: "int", nullable: false, comment: "浏览总数"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态(0正常1待审2已删)"),
                    IsComment = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否评论(0禁止1允许)"),
                    CommentCount = table.Column<int>(type: "int", nullable: false, comment: "评论总数"),
                    LikeCount = table.Column<int>(type: "int", nullable: false, comment: "点赞总数"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    UpdateBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "更新人"),
                    UpdateTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "更新时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Article", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Article_Channel_ChannelId",
                        column: static x => x.ChannelId,
                        principalSchema: "system",
                        principalTable: "Channel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "文章主表");

            migrationBuilder.CreateTable(
                name: "Contribute",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "所属站点ID"),
                    ChannelId = table.Column<int>(type: "int", nullable: false, comment: "所属频道ID"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "投稿用户ID"),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "用户名"),
                    Title = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "文章标题"),
                    Source = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "文章来源"),
                    Author = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "文章作者"),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "图片地址"),
                    FieldMeta = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "扩展字段集合"),
                    AlbumMeta = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "相册扩展字段值"),
                    AttachMeta = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "附件扩展字段值"),
                    Zhaiyao = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "内容摘要"),
                    Content = table.Column<string>(type: "text", nullable: true, comment: "文章内容"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态(0待审1通过2返回)"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    UpdateBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "更新人"),
                    UpdateTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "更新时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Contribute", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contribute_Channel_ChannelId",
                        column: static x => x.ChannelId,
                        principalSchema: "system",
                        principalTable: "Channel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "文章投稿");

            migrationBuilder.CreateTable(
                name: "SiteChannelField",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChannelId = table.Column<int>(type: "int", nullable: false, comment: "所属频道ID"),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "字段名"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标题"),
                    ControlType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "控件类型"),
                    ItemOption = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "选项列表"),
                    DefaultValue = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "默认值"),
                    IsPassword = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否密码框"),
                    IsRequired = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否必填"),
                    EditorType = table.Column<byte>(type: "tinyint", nullable: false, comment: "编辑器"),
                    ValidTipMsg = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "验证提示信息"),
                    ValidErrorMsg = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "验证失败提示信息"),
                    ValidPattern = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "验证正则表达式"),
                    SortId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_SiteChannelField", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteChannelField_Channel_ChannelId",
                        column: static x => x.ChannelId,
                        principalSchema: "system",
                        principalTable: "Channel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "频道扩展字段");

            migrationBuilder.CreateTable(
                name: "SiteOAuthLogin",
                schema: "system",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OAuthId = table.Column<int>(type: "int", nullable: false, comment: "所属平台ID"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "所属用户ID"),
                    Provider = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "平台标识"),
                    OpenId = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "OpenId"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_SiteOAuthLogin", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteOAuthLogin_SiteOAuth_OAuthId",
                        column: static x => x.OAuthId,
                        principalSchema: "system",
                        principalTable: "SiteOAuth",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SiteOAuthLogin_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "开放平台授权");

            migrationBuilder.CreateTable(
                name: "OrderPayments",
                schema: "order",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_OrderPayments", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderPayments_Recharge_RechargeId",
                        column: static x => x.RechargeId,
                        principalSchema: "member",
                        principalTable: "Recharge",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OrderPayments_SitePayment_PaymentId",
                        column: static x => x.PaymentId,
                        principalSchema: "system",
                        principalTable: "SitePayment",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OrderPayments_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "订单收款单");

            migrationBuilder.CreateTable(
                name: "WorkSubmit",
                schema: "learning",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_WorkSubmit", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkSubmit_Work_WorkId",
                        column: static x => x.WorkId,
                        principalSchema: "learning",
                        principalTable: "Work",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "PaperStrategy",
                schema: "testing",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_PaperStrategy", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaperStrategy_PaperSection_SectionId",
                        column: static x => x.SectionId,
                        principalSchema: "testing",
                        principalTable: "PaperSection",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaperStrategy_Paper_TestPaperId",
                        column: static x => x.TestPaperId,
                        principalSchema: "testing",
                        principalTable: "Paper",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PaperStrategy_QuestionCategory_QuestionCategoryId",
                        column: static x => x.QuestionCategoryId,
                        principalSchema: "testing",
                        principalTable: "QuestionCategory",
                        principalColumn: "Id");
                },
                comment: "组卷策略表");

            migrationBuilder.CreateTable(
                name: "AnswerSheet",
                schema: "testing",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_AnswerSheet", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnswerSheet_Member_MemberId",
                        column: static x => x.MemberId,
                        principalSchema: "member",
                        principalTable: "Member",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AnswerSheet_Quiz_QuizId",
                        column: static x => x.QuizId,
                        principalSchema: "testing",
                        principalTable: "Quiz",
                        principalColumn: "Id");
                },
                comment: "可审计实体基类");

            migrationBuilder.CreateTable(
                name: "Album",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false, comment: "所属文章ID"),
                    ThumbPath = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "缩略图"),
                    OriginalPath = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "原图"),
                    Remark = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "图片描述"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Album", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Album_Article_ArticleId",
                        column: static x => x.ArticleId,
                        principalSchema: "article",
                        principalTable: "Article",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "文章相册");

            migrationBuilder.CreateTable(
                name: "Attach",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false, comment: "所属文章ID"),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "文件名"),
                    FilePath = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "文件路径"),
                    FileSize = table.Column<int>(type: "int", nullable: false, comment: "文件大小"),
                    FileExt = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "扩展名"),
                    Point = table.Column<int>(type: "int", nullable: false, comment: "下载所需积分"),
                    DownCount = table.Column<int>(type: "int", nullable: false, comment: "下载次数"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Attach", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attach_Article_ArticleId",
                        column: static x => x.ArticleId,
                        principalSchema: "article",
                        principalTable: "Article",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "文章附件");

            migrationBuilder.CreateTable(
                name: "CategoryRelation",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false, comment: "所属文章ID"),
                    CategoryId = table.Column<int>(type: "int", nullable: false, comment: "所属分类ID")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_CategoryRelation", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoryRelation_Article_ArticleId",
                        column: static x => x.ArticleId,
                        principalSchema: "article",
                        principalTable: "Article",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CategoryRelation_Category_CategoryId",
                        column: static x => x.CategoryId,
                        principalSchema: "article",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "文章类别关联");

            migrationBuilder.CreateTable(
                name: "Comment",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "所属站点ID"),
                    ChannelId = table.Column<int>(type: "int", nullable: false, comment: "所属频道ID"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false, comment: "所属文章ID"),
                    RootId = table.Column<int>(type: "int", nullable: false, comment: "首层主键ID"),
                    ParentId = table.Column<int>(type: "int", nullable: false, comment: "所属父类ID"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "评论用户ID"),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "用户名"),
                    UserIp = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "用户IP"),
                    AtUserId = table.Column<int>(type: "int", nullable: false, comment: "被评论人ID"),
                    AtUserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "被评论人用户名"),
                    Content = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "评论内容"),
                    LikeCount = table.Column<int>(type: "int", nullable: false, comment: "点赞数量"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态(0正常1隐藏)"),
                    IsDelete = table.Column<byte>(type: "tinyint", nullable: false, comment: "是否已删除(0否1是)"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Comment", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comment_Article_ArticleId",
                        column: static x => x.ArticleId,
                        principalSchema: "article",
                        principalTable: "Article",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comment_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "文章评论");

            migrationBuilder.CreateTable(
                name: "FieldValue",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false, comment: "所属文章ID"),
                    FieldId = table.Column<int>(type: "int", nullable: false, comment: "所属字段ID"),
                    FieldName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "字段名"),
                    FieldValue = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "字段值")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_FieldValue", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_FieldValue_Article_ArticleId",
                        column: static x => x.ArticleId,
                        principalSchema: "article",
                        principalTable: "Article",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "文章扩展字段值");

            migrationBuilder.CreateTable(
                name: "Group",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false, comment: "所属文章ID"),
                    GroupId = table.Column<int>(type: "int", nullable: false, comment: "所属会员组ID")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Group", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Group_Article_ArticleId",
                        column: static x => x.ArticleId,
                        principalSchema: "article",
                        principalTable: "Article",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Group_Group_GroupId",
                        column: static x => x.GroupId,
                        principalSchema: "member",
                        principalTable: "Group",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "文章会员组权限");

            migrationBuilder.CreateTable(
                name: "LabelRelation",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false, comment: "所属文章ID"),
                    LabelId = table.Column<int>(type: "int", nullable: false, comment: "所属标签ID")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_LabelRelation", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabelRelation_Article_ArticleId",
                        column: static x => x.ArticleId,
                        principalSchema: "article",
                        principalTable: "Article",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LabelRelation_Label_LabelId",
                        column: static x => x.LabelId,
                        principalSchema: "article",
                        principalTable: "Label",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "文章标签关联");

            migrationBuilder.CreateTable(
                name: "Like",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<long>(type: "bigint", nullable: false, comment: "所属文章ID"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "所属用户ID"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "点赞时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_Like", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_Like_Article_ArticleId",
                        column: static x => x.ArticleId,
                        principalSchema: "article",
                        principalTable: "Article",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Like_User_UserId",
                        column: static x => x.UserId,
                        principalSchema: "system",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "文章点赞");

            migrationBuilder.CreateTable(
                name: "WorkReview",
                schema: "learning",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_WorkReview", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkReview_WorkSubmit_SubmissionId",
                        column: static x => x.SubmissionId,
                        principalSchema: "learning",
                        principalTable: "WorkSubmit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "AnswerSheetItem",
                schema: "testing",
                columns: static table => new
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
                constraints: static table =>
                {
                    table.PrimaryKey("PK_AnswerSheetItem", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnswerSheetItem_AnswerSheet_AnswerSheetId",
                        column: static x => x.AnswerSheetId,
                        principalSchema: "testing",
                        principalTable: "AnswerSheet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AnswerSheetItem_PaperQuestion_TestPaperQuestionId",
                        column: static x => x.TestPaperQuestionId,
                        principalSchema: "testing",
                        principalTable: "PaperQuestion",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AnswerSheetItem_PaperQuestion_TestPaperQuestionId1",
                        column: static x => x.TestPaperQuestionId1,
                        principalSchema: "testing",
                        principalTable: "PaperQuestion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AnswerSheetItem_Paper_TestPaperId",
                        column: static x => x.TestPaperId,
                        principalSchema: "testing",
                        principalTable: "Paper",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AnswerSheetItem_Question_QuestionId",
                        column: static x => x.QuestionId,
                        principalSchema: "testing",
                        principalTable: "Question",
                        principalColumn: "Id");
                },
                comment: "完整审计实体基类");

            migrationBuilder.CreateTable(
                name: "CommentLike",
                schema: "article",
                columns: static table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CommentId = table.Column<int>(type: "int", nullable: false, comment: "所属评论ID"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "所属用户ID"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "点赞时间")
                },
                constraints: static table =>
                {
                    table.PrimaryKey("PK_CommentLike", static x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommentLike_Comment_CommentId",
                        column: static x => x.CommentId,
                        principalSchema: "article",
                        principalTable: "Comment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "评论点赞");

            migrationBuilder.CreateIndex(
                name: "IX_Advert_SiteId",
                schema: "app",
                table: "Advert",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_AdvertBanner_AdvertId",
                schema: "app",
                table: "AdvertBanner",
                column: "AdvertId");

            migrationBuilder.CreateIndex(
                name: "IX_Album_ArticleId",
                schema: "article",
                table: "Album",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_Album_SortId",
                schema: "article",
                table: "Album",
                column: "SortId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheet_MemberId",
                schema: "testing",
                table: "AnswerSheet",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheet_QuizId",
                schema: "testing",
                table: "AnswerSheet",
                column: "QuizId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheet_TestPaperId",
                schema: "testing",
                table: "AnswerSheet",
                column: "TestPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "testing",
                table: "AnswerSheet",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "testing",
                table: "AnswerSheet",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "testing",
                table: "AnswerSheet",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheetItem_AnswerSheetId",
                schema: "testing",
                table: "AnswerSheetItem",
                column: "AnswerSheetId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheetItem_QuestionId",
                schema: "testing",
                table: "AnswerSheetItem",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheetItem_TestPaperId",
                schema: "testing",
                table: "AnswerSheetItem",
                column: "TestPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheetItem_TestPaperQuestionId",
                schema: "testing",
                table: "AnswerSheetItem",
                column: "TestPaperQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_AnswerSheetItem_TestPaperQuestionId1",
                schema: "testing",
                table: "AnswerSheetItem",
                column: "TestPaperQuestionId1");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "testing",
                table: "AnswerSheetItem",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "testing",
                table: "AnswerSheetItem",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "testing",
                table: "AnswerSheetItem",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "testing",
                table: "AnswerSheetItem",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Area_ParentId",
                schema: "system",
                table: "Area",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Area_SortId",
                schema: "system",
                table: "Area",
                column: "SortId");

            migrationBuilder.CreateIndex(
                name: "IX_Article_CallIndex",
                schema: "article",
                table: "Article",
                column: "CallIndex");

            migrationBuilder.CreateIndex(
                name: "IX_Article_ChannelId",
                schema: "article",
                table: "Article",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_Article_Click",
                schema: "article",
                table: "Article",
                column: "Click");

            migrationBuilder.CreateIndex(
                name: "IX_Article_IsComment",
                schema: "article",
                table: "Article",
                column: "IsComment");

            migrationBuilder.CreateIndex(
                name: "IX_Article_SiteId",
                schema: "article",
                table: "Article",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Article_SortId",
                schema: "article",
                table: "Article",
                column: "SortId");

            migrationBuilder.CreateIndex(
                name: "IX_Article_Status",
                schema: "article",
                table: "Article",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Attach_ArticleId",
                schema: "article",
                table: "Attach",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_Attach_DownCount",
                schema: "article",
                table: "Attach",
                column: "DownCount");

            migrationBuilder.CreateIndex(
                name: "IX_Attach_SortId",
                schema: "article",
                table: "Attach",
                column: "SortId");

            migrationBuilder.CreateIndex(
                name: "IX_AttachRecord_AttachId",
                schema: "member",
                table: "AttachRecord",
                column: "AttachId");

            migrationBuilder.CreateIndex(
                name: "IX_AttachRecord_UserId",
                schema: "member",
                table: "AttachRecord",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BalanceRecord_AddTime",
                schema: "member",
                table: "BalanceRecord",
                column: "AddTime");

            migrationBuilder.CreateIndex(
                name: "IX_BalanceRecord_UserId",
                schema: "member",
                table: "BalanceRecord",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Category_CallIndex",
                schema: "article",
                table: "Category",
                column: "CallIndex");

            migrationBuilder.CreateIndex(
                name: "IX_Category_ChannelId",
                schema: "article",
                table: "Category",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_Category_ParentId",
                schema: "article",
                table: "Category",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Category_SiteId",
                schema: "article",
                table: "Category",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Category_SortId",
                schema: "article",
                table: "Category",
                column: "SortId");

            migrationBuilder.CreateIndex(
                name: "IX_Category_Status",
                schema: "article",
                table: "Category",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryRelation_ArticleId",
                schema: "article",
                table: "CategoryRelation",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryRelation_CategoryId",
                schema: "article",
                table: "CategoryRelation",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Channel_Name",
                schema: "system",
                table: "Channel",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Channel_SiteId",
                schema: "system",
                table: "Channel",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Channel_SortId",
                schema: "system",
                table: "Channel",
                column: "SortId");

            migrationBuilder.CreateIndex(
                name: "IX_Channel_Status",
                schema: "system",
                table: "Channel",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Chapter_ParentId",
                schema: "learning",
                table: "Chapter",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "learning",
                table: "Chapter",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "learning",
                table: "Chapter",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "learning",
                table: "Chapter",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "learning",
                table: "Chapter",
                column: "OrgId");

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
                name: "IX_Comment_ArticleId",
                schema: "article",
                table: "Comment",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_ChannelId",
                schema: "article",
                table: "Comment",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_IsDelete",
                schema: "article",
                table: "Comment",
                column: "IsDelete");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_ParentId",
                schema: "article",
                table: "Comment",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_SiteId",
                schema: "article",
                table: "Comment",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Status",
                schema: "article",
                table: "Comment",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_UserId",
                schema: "article",
                table: "Comment",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CommentLike_CommentId",
                schema: "article",
                table: "CommentLike",
                column: "CommentId");

            migrationBuilder.CreateIndex(
                name: "IX_CommentLike_UserId",
                schema: "article",
                table: "CommentLike",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Config_Type",
                schema: "system",
                table: "Config",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_Content_ChapterId",
                schema: "learning",
                table: "Content",
                column: "ChapterId");

            migrationBuilder.CreateIndex(
                name: "IX_Content_SnowId",
                schema: "learning",
                table: "Content",
                column: "SnowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "learning",
                table: "Content",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "learning",
                table: "Content",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "learning",
                table: "Content",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Contribute_ChannelId",
                schema: "article",
                table: "Contribute",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_Contribute_SiteId",
                schema: "article",
                table: "Contribute",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Contribute_Status",
                schema: "article",
                table: "Contribute",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Contribute_UserId",
                schema: "article",
                table: "Contribute",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Course_CategoryId",
                schema: "learning",
                table: "Course",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Course_Code_Unique",
                schema: "learning",
                table: "Course",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Course_CourseCategoryId",
                schema: "learning",
                table: "Course",
                column: "CourseCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Course_Status_IsActive",
                schema: "learning",
                table: "Course",
                columns: new[] { "Status", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "learning",
                table: "Course",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "learning",
                table: "Course",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "learning",
                table: "Course",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "learning",
                table: "Course",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseCategory_IsActive_SortOrder",
                schema: "learning",
                table: "CourseCategory",
                columns: new[] { "IsActive", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_CourseCategory_ParentId",
                schema: "learning",
                table: "CourseCategory",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "learning",
                table: "CourseCategory",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "learning",
                table: "CourseCategory",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "learning",
                table: "CourseCategory",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "learning",
                table: "CourseCategory",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseResourceMap_CourseId",
                schema: "learning",
                table: "CourseResourceMap",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseResourceMap_ResourceId",
                schema: "learning",
                table: "CourseResourceMap",
                column: "ResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "learning",
                table: "CourseResourceMap",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "learning",
                table: "CourseResourceMap",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "learning",
                table: "CourseResourceMap",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Feedback_SiteId",
                schema: "app",
                table: "Feedback",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_FieldValue_ArticleId",
                schema: "article",
                table: "FieldValue",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_FieldValue_FieldId",
                schema: "article",
                table: "FieldValue",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "system",
                table: "FileAsset",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "FileAsset",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_FileAsset_OwnerUserId",
                schema: "system",
                table: "FileAsset",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FileAsset_Sha256",
                schema: "system",
                table: "FileAsset",
                column: "Sha256");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "system",
                table: "FileAsset",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "FileAsset",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Group_ArticleId",
                schema: "article",
                table: "Group",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_Group_GroupId",
                schema: "article",
                table: "Group",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Group_IsDefault",
                schema: "member",
                table: "Group",
                column: "IsDefault");

            migrationBuilder.CreateIndex(
                name: "IX_Group_Status",
                schema: "member",
                table: "Group",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "system",
                table: "Job",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "Job",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "system",
                table: "Job",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Job_JobCategory",
                schema: "system",
                table: "Job",
                column: "JobCategory");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "Job",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "system",
                table: "JobItem",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "JobItem",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "system",
                table: "JobItem",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_JobItem_JobId",
                schema: "system",
                table: "JobItem",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "JobItem",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Label_SortId",
                schema: "article",
                table: "Label",
                column: "SortId");

            migrationBuilder.CreateIndex(
                name: "IX_Label_Status",
                schema: "article",
                table: "Label",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_LabelRelation_ArticleId",
                schema: "article",
                table: "LabelRelation",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_LabelRelation_LabelId",
                schema: "article",
                table: "LabelRelation",
                column: "LabelId");

            migrationBuilder.CreateIndex(
                name: "IX_Like_ArticleId",
                schema: "article",
                table: "Like",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_Like_UserId",
                schema: "article",
                table: "Like",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "system",
                table: "Manager",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "Manager",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "system",
                table: "Manager",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Manager_IsAudit",
                schema: "system",
                table: "Manager",
                column: "IsAudit");

            migrationBuilder.CreateIndex(
                name: "IX_Manager_IsSuperAdmin",
                schema: "system",
                table: "Manager",
                column: "IsSuperAdmin");

            migrationBuilder.CreateIndex(
                name: "IX_Manager_UserId",
                schema: "system",
                table: "Manager",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "Manager",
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
                table: "ManagerLog",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "system",
                table: "ManagerLog",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLog_ActionName",
                schema: "system",
                table: "ManagerLog",
                column: "ActionName");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLog_ControllerName",
                schema: "system",
                table: "ManagerLog",
                column: "ControllerName");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLog_CreatedTime",
                schema: "system",
                table: "ManagerLog",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLog_Method",
                schema: "system",
                table: "ManagerLog",
                column: "Method");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "system",
                table: "ManagerLog",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_ChannelId",
                schema: "system",
                table: "ManagerMenu",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_Name",
                schema: "system",
                table: "ManagerMenu",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_ParentId",
                schema: "system",
                table: "ManagerMenu",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_Status",
                schema: "system",
                table: "ManagerMenu",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenuModel_NavType",
                schema: "system",
                table: "ManagerMenuModel",
                column: "NavType");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenuModel_ParentId",
                schema: "system",
                table: "ManagerMenuModel",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Member_GroupId",
                schema: "member",
                table: "Member",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Member_ReferrerId",
                schema: "member",
                table: "Member",
                column: "ReferrerId");

            migrationBuilder.CreateIndex(
                name: "IX_Member_SiteId",
                schema: "member",
                table: "Member",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Member_UserId",
                schema: "member",
                table: "Member",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Menu_ParentId",
                schema: "system",
                table: "Menu",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Menu_SortId",
                schema: "system",
                table: "Menu",
                column: "SortId");

            migrationBuilder.CreateIndex(
                name: "IX_Menu_Status",
                schema: "system",
                table: "Menu",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Message_AddTime",
                schema: "member",
                table: "Message",
                column: "AddTime");

            migrationBuilder.CreateIndex(
                name: "IX_Message_IsRead",
                schema: "member",
                table: "Message",
                column: "IsRead");

            migrationBuilder.CreateIndex(
                name: "IX_Message_UserId",
                schema: "member",
                table: "Message",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_NotifyTemplate_CallIndex",
                schema: "system",
                table: "NotifyTemplate",
                column: "CallIndex");

            migrationBuilder.CreateIndex(
                name: "IX_NotifyTemplate_IsSystem",
                schema: "system",
                table: "NotifyTemplate",
                column: "IsSystem");

            migrationBuilder.CreateIndex(
                name: "IX_NotifyTemplate_Type",
                schema: "system",
                table: "NotifyTemplate",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_OrderPayments_PaymentId",
                schema: "order",
                table: "OrderPayments",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderPayments_RechargeId",
                schema: "order",
                table: "OrderPayments",
                column: "RechargeId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderPayments_UserId",
                schema: "order",
                table: "OrderPayments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "testing",
                table: "Paper",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "testing",
                table: "Paper",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "testing",
                table: "Paper",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Paper_Code",
                schema: "testing",
                table: "Paper",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Paper_QuestionBankId",
                schema: "testing",
                table: "Paper",
                column: "QuestionBankId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "testing",
                table: "PaperQuestion",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "testing",
                table: "PaperQuestion",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "testing",
                table: "PaperQuestion",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_PaperQuestion_QuestionCategoryId",
                schema: "testing",
                table: "PaperQuestion",
                column: "QuestionCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PaperQuestion_QuestionId",
                schema: "testing",
                table: "PaperQuestion",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_PaperQuestion_SectionId",
                schema: "testing",
                table: "PaperQuestion",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_PaperQuestion_TestPaperId",
                schema: "testing",
                table: "PaperQuestion",
                column: "TestPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "testing",
                table: "PaperSection",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "testing",
                table: "PaperSection",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "testing",
                table: "PaperSection",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "testing",
                table: "PaperSection",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_PaperSection_TestPaperId",
                schema: "testing",
                table: "PaperSection",
                column: "TestPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "testing",
                table: "PaperStrategy",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "testing",
                table: "PaperStrategy",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "testing",
                table: "PaperStrategy",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_PaperStrategy_QuestionCategoryId",
                schema: "testing",
                table: "PaperStrategy",
                column: "QuestionCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PaperStrategy_SectionId",
                schema: "testing",
                table: "PaperStrategy",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_PaperStrategy_TestPaperId",
                schema: "testing",
                table: "PaperStrategy",
                column: "TestPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_SortId",
                schema: "system",
                table: "Payment",
                column: "SortId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_Status",
                schema: "system",
                table: "Payment",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_Type",
                schema: "system",
                table: "Payment",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_PointRecord_AddTime",
                schema: "member",
                table: "PointRecord",
                column: "AddTime");

            migrationBuilder.CreateIndex(
                name: "IX_PointRecord_UserId",
                schema: "member",
                table: "PointRecord",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "testing",
                table: "Question",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "testing",
                table: "Question",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "testing",
                table: "Question",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "testing",
                table: "Question",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Question_CategoryId",
                schema: "testing",
                table: "Question",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Question_CourseId",
                schema: "testing",
                table: "Question",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Question_QuestionBankId",
                schema: "testing",
                table: "Question",
                column: "QuestionBankId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "testing",
                table: "QuestionBank",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "testing",
                table: "QuestionBank",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "testing",
                table: "QuestionBank",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionBank_CourseId",
                schema: "testing",
                table: "QuestionBank",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "testing",
                table: "QuestionCategory",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "testing",
                table: "QuestionCategory",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "testing",
                table: "QuestionCategory",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "testing",
                table: "QuestionCategory",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionCategory_CourseId",
                schema: "testing",
                table: "QuestionCategory",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionCategory_ParentId",
                schema: "testing",
                table: "QuestionCategory",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionCategory_QuestionBankId",
                schema: "testing",
                table: "QuestionCategory",
                column: "QuestionBankId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "testing",
                table: "Quiz",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "testing",
                table: "Quiz",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "testing",
                table: "Quiz",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Quiz_Code",
                schema: "testing",
                table: "Quiz",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Quiz_CourseId",
                schema: "testing",
                table: "Quiz",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Quiz_TestPaperId",
                schema: "testing",
                table: "Quiz",
                column: "TestPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_Quiz_TestPaperId1",
                schema: "testing",
                table: "Quiz",
                column: "TestPaperId1");

            migrationBuilder.CreateIndex(
                name: "IX_Recharge_AddTime",
                schema: "member",
                table: "Recharge",
                column: "AddTime");

            migrationBuilder.CreateIndex(
                name: "IX_Recharge_Status",
                schema: "member",
                table: "Recharge",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Recharge_UserId",
                schema: "member",
                table: "Recharge",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "learning",
                table: "Resource",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "learning",
                table: "Resource",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "learning",
                table: "Resource",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "learning",
                table: "Resource",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Role_IsSystem",
                schema: "system",
                table: "Role",
                column: "IsSystem");

            migrationBuilder.CreateIndex(
                name: "IX_Role_RoleType",
                schema: "system",
                table: "Role",
                column: "RoleType");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "system",
                table: "Role",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RoleClaim_RoleId",
                schema: "system",
                table: "RoleClaim",
                column: "RoleId");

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

            migrationBuilder.CreateIndex(
                name: "IX_Site_IsDefault",
                schema: "system",
                table: "Site",
                column: "IsDefault");

            migrationBuilder.CreateIndex(
                name: "IX_Site_Name",
                schema: "system",
                table: "Site",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Site_Status",
                schema: "system",
                table: "Site",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SiteChannelField_ChannelId",
                schema: "system",
                table: "SiteChannelField",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteChannelField_Name",
                schema: "system",
                table: "SiteChannelField",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_SiteDomain_Domain",
                schema: "system",
                table: "SiteDomain",
                column: "Domain");

            migrationBuilder.CreateIndex(
                name: "IX_SiteDomain_SiteId",
                schema: "system",
                table: "SiteDomain",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuth_Provider",
                schema: "system",
                table: "SiteOAuth",
                column: "Provider");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuth_SiteId",
                schema: "system",
                table: "SiteOAuth",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuth_Status",
                schema: "system",
                table: "SiteOAuth",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuth_Type",
                schema: "system",
                table: "SiteOAuth",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuthLogin_OAuthId",
                schema: "system",
                table: "SiteOAuthLogin",
                column: "OAuthId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuthLogin_OpenId",
                schema: "system",
                table: "SiteOAuthLogin",
                column: "OpenId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuthLogin_UserId",
                schema: "system",
                table: "SiteOAuthLogin",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SitePayment_PaymentId",
                schema: "system",
                table: "SitePayment",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_SitePayment_SiteId",
                schema: "system",
                table: "SitePayment",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_SitePayment_Type",
                schema: "system",
                table: "SitePayment",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "system",
                table: "User",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_User_LoginCount",
                schema: "system",
                table: "User",
                column: "LoginCount");

            migrationBuilder.CreateIndex(
                name: "IX_User_Status",
                schema: "system",
                table: "User",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "system",
                table: "User",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserClaim_UserId",
                schema: "system",
                table: "UserClaim",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogin_UserId",
                schema: "system",
                table: "UserLogin",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_RoleId",
                schema: "system",
                table: "UserRole",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "learning",
                table: "Work",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "learning",
                table: "Work",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "learning",
                table: "Work",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "learning",
                table: "Work",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Work_ChapterId",
                schema: "learning",
                table: "Work",
                column: "ChapterId");

            migrationBuilder.CreateIndex(
                name: "IX_Work_CourseId",
                schema: "learning",
                table: "Work",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Work_TemplateId",
                schema: "learning",
                table: "Work",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "learning",
                table: "WorkReview",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "learning",
                table: "WorkReview",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "learning",
                table: "WorkReview",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "learning",
                table: "WorkReview",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkReview_SubmissionId",
                schema: "learning",
                table: "WorkReview",
                column: "SubmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "learning",
                table: "WorkSubmit",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "learning",
                table: "WorkSubmit",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "learning",
                table: "WorkSubmit",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "learning",
                table: "WorkSubmit",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkSubmit_WorkId",
                schema: "learning",
                table: "WorkSubmit",
                column: "WorkId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                schema: "learning",
                table: "WorkTemplate",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                schema: "learning",
                table: "WorkTemplate",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                schema: "learning",
                table: "WorkTemplate",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                schema: "learning",
                table: "WorkTemplate",
                column: "OrgId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdvertBanner",
                schema: "app");

            migrationBuilder.DropTable(
                name: "Album",
                schema: "article");

            migrationBuilder.DropTable(
                name: "AnswerSheetItem",
                schema: "testing");

            migrationBuilder.DropTable(
                name: "Area",
                schema: "system");

            migrationBuilder.DropTable(
                name: "Attach",
                schema: "article");

            migrationBuilder.DropTable(
                name: "AttachRecord",
                schema: "member");

            migrationBuilder.DropTable(
                name: "BalanceRecord",
                schema: "member");

            migrationBuilder.DropTable(
                name: "CategoryRelation",
                schema: "article");

            migrationBuilder.DropTable(
                name: "CommentLike",
                schema: "article");

            migrationBuilder.DropTable(
                name: "Config",
                schema: "system");

            migrationBuilder.DropTable(
                name: "Content",
                schema: "learning");

            migrationBuilder.DropTable(
                name: "Contribute",
                schema: "article");

            migrationBuilder.DropTable(
                name: "CourseResourceMap",
                schema: "learning");

            migrationBuilder.DropTable(
                name: "Feedback",
                schema: "app");

            migrationBuilder.DropTable(
                name: "FieldValue",
                schema: "article");

            migrationBuilder.DropTable(
                name: "FileAsset",
                schema: "system");

            migrationBuilder.DropTable(
                name: "Group",
                schema: "article");

            migrationBuilder.DropTable(
                name: "Job",
                schema: "system");

            migrationBuilder.DropTable(
                name: "JobItem",
                schema: "system");

            migrationBuilder.DropTable(
                name: "LabelRelation",
                schema: "article");

            migrationBuilder.DropTable(
                name: "Like",
                schema: "article");

            migrationBuilder.DropTable(
                name: "Links",
                schema: "app");

            migrationBuilder.DropTable(
                name: "Manager",
                schema: "system");

            migrationBuilder.DropTable(
                name: "ManagerClass",
                schema: "system");

            migrationBuilder.DropTable(
                name: "ManagerLog",
                schema: "system");

            migrationBuilder.DropTable(
                name: "ManagerMenu",
                schema: "system");

            migrationBuilder.DropTable(
                name: "ManagerMenuModel",
                schema: "system");

            migrationBuilder.DropTable(
                name: "Menu",
                schema: "system");

            migrationBuilder.DropTable(
                name: "Message",
                schema: "member");

            migrationBuilder.DropTable(
                name: "NotifyTemplate",
                schema: "system");

            migrationBuilder.DropTable(
                name: "OrderPayments",
                schema: "order");

            migrationBuilder.DropTable(
                name: "PaperStrategy",
                schema: "testing");

            migrationBuilder.DropTable(
                name: "PointRecord",
                schema: "member");

            migrationBuilder.DropTable(
                name: "RoleClaim",
                schema: "system");

            migrationBuilder.DropTable(
                name: "SiteChannelField",
                schema: "system");

            migrationBuilder.DropTable(
                name: "SiteDomain",
                schema: "system");

            migrationBuilder.DropTable(
                name: "SiteOAuthLogin",
                schema: "system");

            migrationBuilder.DropTable(
                name: "UserClaim",
                schema: "system");

            migrationBuilder.DropTable(
                name: "UserLogin",
                schema: "system");

            migrationBuilder.DropTable(
                name: "UserRole",
                schema: "system");

            migrationBuilder.DropTable(
                name: "UserToken",
                schema: "system");

            migrationBuilder.DropTable(
                name: "WorkReview",
                schema: "learning");

            migrationBuilder.DropTable(
                name: "Advert",
                schema: "app");

            migrationBuilder.DropTable(
                name: "AnswerSheet",
                schema: "testing");

            migrationBuilder.DropTable(
                name: "PaperQuestion",
                schema: "testing");

            migrationBuilder.DropTable(
                name: "Category",
                schema: "article");

            migrationBuilder.DropTable(
                name: "Comment",
                schema: "article");

            migrationBuilder.DropTable(
                name: "Resource",
                schema: "learning");

            migrationBuilder.DropTable(
                name: "Label",
                schema: "article");

            migrationBuilder.DropTable(
                name: "ClassInfo",
                schema: "system");

            migrationBuilder.DropTable(
                name: "Recharge",
                schema: "member");

            migrationBuilder.DropTable(
                name: "SitePayment",
                schema: "system");

            migrationBuilder.DropTable(
                name: "PaperSection",
                schema: "testing");

            migrationBuilder.DropTable(
                name: "QuestionCategory",
                schema: "testing");

            migrationBuilder.DropTable(
                name: "SiteOAuth",
                schema: "system");

            migrationBuilder.DropTable(
                name: "Role",
                schema: "system");

            migrationBuilder.DropTable(
                name: "WorkSubmit",
                schema: "learning");

            migrationBuilder.DropTable(
                name: "Member",
                schema: "member");

            migrationBuilder.DropTable(
                name: "Quiz",
                schema: "testing");

            migrationBuilder.DropTable(
                name: "Question",
                schema: "testing");

            migrationBuilder.DropTable(
                name: "Article",
                schema: "article");

            migrationBuilder.DropTable(
                name: "School",
                schema: "system");

            migrationBuilder.DropTable(
                name: "Payment",
                schema: "system");

            migrationBuilder.DropTable(
                name: "Work",
                schema: "learning");

            migrationBuilder.DropTable(
                name: "Group",
                schema: "member");

            migrationBuilder.DropTable(
                name: "User",
                schema: "system");

            migrationBuilder.DropTable(
                name: "Paper",
                schema: "testing");

            migrationBuilder.DropTable(
                name: "Channel",
                schema: "system");

            migrationBuilder.DropTable(
                name: "Chapter",
                schema: "learning");

            migrationBuilder.DropTable(
                name: "Course",
                schema: "learning");

            migrationBuilder.DropTable(
                name: "WorkTemplate",
                schema: "learning");

            migrationBuilder.DropTable(
                name: "QuestionBank",
                schema: "testing");

            migrationBuilder.DropTable(
                name: "Site",
                schema: "system");

            migrationBuilder.DropTable(
                name: "CourseCategory",
                schema: "learning");
        }
    }
}
