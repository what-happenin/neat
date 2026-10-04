using System;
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
            migrationBuilder.CreateTable(
                name: "Announcement",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "标题"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false, comment: "内容"),
                    Scope = table.Column<int>(type: "int", nullable: false, comment: "发布范围"),
                    ScopeValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "范围值"),
                    Status = table.Column<int>(type: "int", nullable: false, comment: "状态"),
                    PubTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "发布时间"),
                    ExpireTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "过期时间"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Announcement", x => x.Id);
                },
                comment: "系统公告表");

            migrationBuilder.CreateTable(
                name: "AnnouncementRead",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnnouncementId = table.Column<long>(type: "bigint", nullable: false, comment: "公告ID"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "用户ID"),
                    ReadTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "阅读时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnouncementRead", x => x.Id);
                },
                comment: "公告已读记录表");

            migrationBuilder.CreateTable(
                name: "Area",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "分类名称"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "分类编码"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "分类描述"),
                    ParentId = table.Column<int>(type: "int", nullable: true, comment: "父分类ID"),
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
                    table.PrimaryKey("PK_Area", x => x.Id);
                },
                comment: "全国省市区");

            migrationBuilder.CreateTable(
                name: "Config",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "配置类型"),
                    JsonData = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "Json格式数据")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Config", x => x.Id);
                },
                comment: "系统配置");

            migrationBuilder.CreateTable(
                name: "FileAsset",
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
                    OriginalName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "原始文件名"),
                    FileExtension = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true, comment: "文件扩展名"),
                    MetaJson = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "扩展元数据（JSON）"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileAsset", x => x.Id);
                },
                comment: "通用文件资产");

            migrationBuilder.CreateTable(
                name: "Job",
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
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Job", x => x.Id);
                },
                comment: "通用任务表");

            migrationBuilder.CreateTable(
                name: "JobItem",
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
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobItem", x => x.Id);
                },
                comment: "通用任务明细表");

            migrationBuilder.CreateTable(
                name: "ManagerLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LogType = table.Column<int>(type: "int", nullable: false, comment: "日志类型"),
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
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManagerLog", x => x.Id);
                },
                comment: "审计日志");

            migrationBuilder.CreateTable(
                name: "ManagerMenu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChannelId = table.Column<int>(type: "int", nullable: false, comment: "所属频道ID"),
                    SubTitle = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "副标题"),
                    LinkUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "链接地址"),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false, comment: "系统默认"),
                    Permission = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "权限标识"),
                    RouterPath = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "路由路径"),
                    Component = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "组件路径"),
                    Redirect = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "重定向路径"),
                    IsKeepAlive = table.Column<bool>(type: "bit", nullable: false, comment: "是否缓存"),
                    IsAffix = table.Column<bool>(type: "bit", nullable: false, comment: "是否固定"),
                    Badge = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "徽标"),
                    IsHidden = table.Column<bool>(type: "bit", nullable: false, comment: "是否隐藏"),
                    Controller = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "控制器"),
                    Resource = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "资源(权限操作列表)"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "分类名称"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "分类编码"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "分类描述"),
                    ParentId = table.Column<int>(type: "int", nullable: true, comment: "父分类ID"),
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
                    table.PrimaryKey("PK_ManagerMenu", x => x.Id);
                },
                comment: "导航菜单");

            migrationBuilder.CreateTable(
                name: "NotifyTemplate",
                columns: table => new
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
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifyTemplate", x => x.Id);
                },
                comment: "系统通知模板");

            migrationBuilder.CreateTable(
                name: "OAuthProvider",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Provider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "平台标识"),
                    Type = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "接口类型"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标题"),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "显示图标"),
                    ClientId = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "AppId"),
                    ClientSecret = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "AppKey"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序值"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "启用状态"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OAuthProvider", x => x.Id);
                },
                comment: "第三方开放平台配置");

            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleType = table.Column<byte>(type: "tinyint", nullable: false, comment: "角色类型"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "角色名"),
                    IsSystem = table.Column<byte>(type: "tinyint", nullable: false, comment: "系统默认"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DataScope = table.Column<int>(type: "int", nullable: false, comment: "数据范围"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.Id);
                },
                comment: "应用角色");

            migrationBuilder.CreateTable(
                name: "SysApp",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "应用名称"),
                    AppKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "应用Key"),
                    AppSecret = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "应用密钥（加密或哈希存储）"),
                    Permissions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "权限范围Scopes，JSON或空格分隔"),
                    OwnerUserId = table.Column<int>(type: "int", nullable: true, comment: "拥有者用户ID"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    RateLimitPerMinute = table.Column<int>(type: "int", nullable: true, comment: "每分钟限流次数，null表示使用全局默认值"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "排序"),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "备注"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SysApp", x => x.Id);
                },
                comment: "三方应用配置");

            migrationBuilder.CreateTable(
                name: "SysOrg",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<int>(type: "int", nullable: false, comment: "组织类型"),
                    Leader = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "负责人姓名"),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "联系电话"),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "详细地址"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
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
                    table.PrimaryKey("PK_SysOrg", x => x.Id);
                },
                comment: "组织架构表");

            migrationBuilder.CreateTable(
                name: "SysUserOrg",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "用户ID"),
                    OrgId = table.Column<long>(type: "bigint", nullable: false, comment: "组织ID")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SysUserOrg", x => new { x.UserId, x.OrgId });
                },
                comment: "用户与组织关联表");

            migrationBuilder.CreateTable(
                name: "UserMessage",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "接收人ID"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "标题"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false, comment: "内容"),
                    Type = table.Column<int>(type: "int", nullable: false, comment: "类型"),
                    Priority = table.Column<int>(type: "int", nullable: false, comment: "优先级"),
                    IsRead = table.Column<bool>(type: "bit", nullable: false, comment: "是否已读"),
                    ReadTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "阅读时间"),
                    BizType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "业务类型"),
                    BizId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "业务ID"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserMessage", x => x.Id);
                },
                comment: "站内信表");

            migrationBuilder.CreateTable(
                name: "RoleClaim",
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
                    table.PrimaryKey("PK_RoleClaim", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleClaim_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RolePermission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false, comment: "角色ID"),
                    EntityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "实体名称"),
                    DataScope = table.Column<byte>(type: "tinyint", nullable: false, comment: "数据范围"),
                    CustomCondition = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "自定义条件"),
                    Operations = table.Column<byte>(type: "tinyint", nullable: false, comment: "操作权限"),
                    FieldPermissions = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "字段权限"),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, comment: "是否启用"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermission_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "角色数据权限配置");

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "账户状态"),
                    RefreshToken = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "刷新Token"),
                    RefreshTokenExpiredTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "刷新Token过期时间"),
                    LastLoginIp = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "最后登录IP"),
                    LastLoginTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后登录时间"),
                    LastUserAgent = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "最后登录用户代理"),
                    LoginCount = table.Column<int>(type: "int", nullable: false, comment: "登录次数"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "主归属组织ID"),
                    DataScope = table.Column<int>(type: "int", nullable: false, comment: "数据范围"),
                    ForceChangePassword = table.Column<bool>(type: "bit", nullable: false, comment: "强制修改密码"),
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
                    table.PrimaryKey("PK_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_SysOrg_OrgId",
                        column: x => x.OrgId,
                        principalTable: "SysOrg",
                        principalColumn: "Id");
                },
                comment: "应用用户");

            migrationBuilder.CreateTable(
                name: "Manager",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false, comment: "所属用户ID"),
                    Avatar = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "头像"),
                    RealName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "姓名"),
                    IsAudit = table.Column<byte>(type: "tinyint", nullable: false, comment: "启用发布审核"),
                    IsSuperAdmin = table.Column<bool>(type: "bit", nullable: false, comment: "是否超级管理员"),
                    ManagerCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, comment: "管理员编码"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "是否已删除"),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "删除时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manager", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Manager_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "管理员信息");

            migrationBuilder.CreateTable(
                name: "OAuthLoginRecord",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "主键ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OAuthId = table.Column<int>(type: "int", nullable: false, comment: "所属平台ID"),
                    UserId = table.Column<int>(type: "int", nullable: true, comment: "所属用户ID"),
                    Provider = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "平台标识"),
                    OpenId = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "OpenId"),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "创建人"),
                    CreateId = table.Column<int>(type: "int", nullable: false, comment: "创建人ID（数据拥有者）"),
                    ModifiedTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后修改时间"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true, comment: "最后修改人"),
                    OrgId = table.Column<long>(type: "bigint", nullable: true, comment: "组织ID（预留）")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OAuthLoginRecord", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OAuthLoginRecord_OAuthProvider_OAuthId",
                        column: x => x.OAuthId,
                        principalTable: "OAuthProvider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OAuthLoginRecord_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                },
                comment: "开放平台授权记录");

            migrationBuilder.CreateTable(
                name: "UserClaim",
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
                    table.PrimaryKey("PK_UserClaim", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserClaim_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserLogin",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogin", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_UserLogin_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRole",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRole", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRole_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRole_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserToken",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserToken", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_UserToken_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Announcement",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Announcement",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Announcement",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Announcement",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_AnnouncementRead_AnnouncementId_UserId",
                table: "AnnouncementRead",
                columns: new[] { "AnnouncementId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Area_ParentId",
                table: "Area",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Area_SortOrder",
                table: "Area",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Area",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Area",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Area",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Area",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Config_Type",
                table: "Config",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "FileAsset",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "FileAsset",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_FileAsset_OwnerUserId",
                table: "FileAsset",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FileAsset_Sha256",
                table: "FileAsset",
                column: "Sha256");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "FileAsset",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "FileAsset",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Job",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Job",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Job",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Job_JobCategory",
                table: "Job",
                column: "JobCategory");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Job",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "JobItem",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "JobItem",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "JobItem",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_JobItem_JobId",
                table: "JobItem",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "JobItem",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "Manager",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "Manager",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "Manager",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Manager_IsAudit",
                table: "Manager",
                column: "IsAudit");

            migrationBuilder.CreateIndex(
                name: "IX_Manager_IsSuperAdmin",
                table: "Manager",
                column: "IsSuperAdmin");

            migrationBuilder.CreateIndex(
                name: "IX_Manager_UserId",
                table: "Manager",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "Manager",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "ManagerLog",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "ManagerLog",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLog_ActionName",
                table: "ManagerLog",
                column: "ActionName");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLog_ControllerName",
                table: "ManagerLog",
                column: "ControllerName");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLog_CreatedTime",
                table: "ManagerLog",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLog_LogType",
                table: "ManagerLog",
                column: "LogType");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerLog_Method",
                table: "ManagerLog",
                column: "Method");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "ManagerLog",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "ManagerMenu",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "ManagerMenu",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "ManagerMenu",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_ChannelId",
                table: "ManagerMenu",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_Code",
                table: "ManagerMenu",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_IsActive",
                table: "ManagerMenu",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ManagerMenu_Name",
                table: "ManagerMenu",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "ManagerMenu",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_NotifyTemplate_CallIndex",
                table: "NotifyTemplate",
                column: "CallIndex");

            migrationBuilder.CreateIndex(
                name: "IX_NotifyTemplate_IsSystem",
                table: "NotifyTemplate",
                column: "IsSystem");

            migrationBuilder.CreateIndex(
                name: "IX_NotifyTemplate_Type",
                table: "NotifyTemplate",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "OAuthLoginRecord",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "OAuthLoginRecord",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthLoginRecord_OAuthId",
                table: "OAuthLoginRecord",
                column: "OAuthId");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthLoginRecord_OpenId",
                table: "OAuthLoginRecord",
                column: "OpenId");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthLoginRecord_UserId",
                table: "OAuthLoginRecord",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "OAuthLoginRecord",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "OAuthProvider",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "OAuthProvider",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthProvider_Provider",
                table: "OAuthProvider",
                column: "Provider");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthProvider_Status",
                table: "OAuthProvider",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthProvider_Type",
                table: "OAuthProvider",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "OAuthProvider",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_Role_IsSystem",
                table: "Role",
                column: "IsSystem");

            migrationBuilder.CreateIndex(
                name: "IX_Role_RoleType",
                table: "Role",
                column: "RoleType");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "Role",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RoleClaim_RoleId",
                table: "RoleClaim",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "RolePermission",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "RolePermission",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "RolePermission",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermission_EntityName",
                table: "RolePermission",
                column: "EntityName");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermission_RoleId",
                table: "RolePermission",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "SysApp",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "SysApp",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "SysApp",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_SysApp_AppKey",
                table: "SysApp",
                column: "AppKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SysApp_IsActive",
                table: "SysApp",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SysApp_SortOrder",
                table: "SysApp",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "SysOrg",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "SysOrg",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "SysOrg",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "SysOrg",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_SysOrg_Code",
                table: "SysOrg",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_SysOrg_Type",
                table: "SysOrg",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "User",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_User_LoginCount",
                table: "User",
                column: "LoginCount");

            migrationBuilder.CreateIndex(
                name: "IX_User_OrgId",
                table: "User",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_User_Status",
                table: "User",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "User",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserClaim_UserId",
                table: "UserClaim",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogin_UserId",
                table: "UserLogin",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatedTime",
                table: "UserMessage",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_CreateId",
                table: "UserMessage",
                column: "CreateId");

            migrationBuilder.CreateIndex(
                name: "IX_IsDeleted",
                table: "UserMessage",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_OrgId",
                table: "UserMessage",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_UserMessage_UserId",
                table: "UserMessage",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_RoleId",
                table: "UserRole",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Announcement");

            migrationBuilder.DropTable(
                name: "AnnouncementRead");

            migrationBuilder.DropTable(
                name: "Area");

            migrationBuilder.DropTable(
                name: "Config");

            migrationBuilder.DropTable(
                name: "FileAsset");

            migrationBuilder.DropTable(
                name: "Job");

            migrationBuilder.DropTable(
                name: "JobItem");

            migrationBuilder.DropTable(
                name: "Manager");

            migrationBuilder.DropTable(
                name: "ManagerLog");

            migrationBuilder.DropTable(
                name: "ManagerMenu");

            migrationBuilder.DropTable(
                name: "NotifyTemplate");

            migrationBuilder.DropTable(
                name: "OAuthLoginRecord");

            migrationBuilder.DropTable(
                name: "RoleClaim");

            migrationBuilder.DropTable(
                name: "RolePermission");

            migrationBuilder.DropTable(
                name: "SysApp");

            migrationBuilder.DropTable(
                name: "SysUserOrg");

            migrationBuilder.DropTable(
                name: "UserClaim");

            migrationBuilder.DropTable(
                name: "UserLogin");

            migrationBuilder.DropTable(
                name: "UserMessage");

            migrationBuilder.DropTable(
                name: "UserRole");

            migrationBuilder.DropTable(
                name: "UserToken");

            migrationBuilder.DropTable(
                name: "OAuthProvider");

            migrationBuilder.DropTable(
                name: "Role");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "SysOrg");
        }
    }
}
