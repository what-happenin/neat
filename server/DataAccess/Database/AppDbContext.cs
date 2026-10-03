using Core.Enums;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Notification;
using System.Reflection;
using DataAccess.Interceptors;
using Domain.Entities.DataOrg;
using DataAccess.Abstractions;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DataAccess.Database
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int,
        ApplicationUserClaim, ApplicationUserRole, ApplicationUserLogin, ApplicationRoleClaim, ApplicationUserToken>, IDataPermissionContext
    {
        private readonly DBType _dbType;
        private readonly string _connectionString = string.Empty;
        private readonly AuditInterceptor? _auditInterceptor;

        #region 数据权限上下文属性

        /// <summary>
        /// 当前登录用户ID（用于数据权限过滤）
        /// </summary>
        /// <remarks>
        /// 由请求作用域在进入查询前进行赋值
        /// </remarks>
        public int CurrentUserId { get; set; }

        /// <summary>
        /// 当前用户是否为超级管理员（用于数据权限过滤）
        /// </summary>
        /// <remarks>
        /// 超级管理员不应用数据范围过滤，可访问所有数据
        /// </remarks>
        public bool IsSuperAdmin { get; set; }

        /// <summary>
        /// 当前用户名（用于审计友好显示）
        /// </summary>
        public string? CurrentUserName { get; set; }

        /// <summary>
        /// 当前用户所拥有的角色名集合（请求/作业态注入，未来可用于细粒度过滤）
        /// </summary>
        public List<string>? CurrentRoles { get; set; } = new();

        /// <summary>
        /// 当前用户的角色Claims（可选，type:value 形式或其他约定，供扩展使用）
        /// </summary>
        public List<string>? CurrentRoleClaims { get; set; } = new();

        /// <summary>
        /// 当前用户组织ID（预留字段）
        /// </summary>
        /// <remarks>
        /// 预留：未来扩展组织级数据权限控制
        /// </remarks>
        public long? CurrentOrgId { get; set; }

        /// <summary>
        /// 允许访问的组织ID列表
        /// </summary>
        public List<long> AllowedOrgIds { get; set; } = new();

        /// <summary>
        /// 是否集中绕过全局查询过滤器（用于后台作业等无请求态场景）
        /// </summary>
        public bool BypassQueryFilters { get; set; }

        /// <summary>
        /// 数据范围模式（预留字段）
        /// </summary>
        /// <remarks>
        /// 预留：未来扩展不同级别的数据范围控制
        /// V1 版本固定为 Self（仅自己的数据）
        /// </remarks>
        public DataScopeMode ScopeMode { get; set; } = DataScopeMode.Self;

        #endregion

        /// <summary>
        /// 默认连接写数据库
        /// </summary>
        public AppDbContext(DbContextOptions<AppDbContext> options, IOptions<DbContextOption> dbOptions, AuditInterceptor auditInterceptor) : base(options)
        {
            var config = dbOptions.Value;
            _dbType = config.DBType;
            _connectionString = config.WriteConnection;
            _auditInterceptor = auditInterceptor;
        }

        /// <summary>
        /// 指定读写分离模式连接
        /// </summary>
        public AppDbContext(DBType? dbType, string? connectionString, AuditInterceptor? auditInterceptor = null)
        {
            _dbType = dbType ?? DBType.SqlServer; //数据库类型
            _connectionString = connectionString ?? string.Empty; //连接字符串
            _auditInterceptor = auditInterceptor;
        }

        #region 实体到表的映射===========================
        //系统
        public DbSet<SysConfig>? SysConfigs { get; private set; }
        #region (Site)
        public DbSet<Sites>? Sites { get; private set; }
        public DbSet<SiteDomains>? SiteDomains { get; private set; }
        public DbSet<SiteChannels>? SiteChannels { get; private set; }
        public DbSet<SiteChannelFields>? SiteChannelFields { get; private set; }
        public DbSet<SitePayments>? SitePayments { get; private set; }
        public DbSet<SiteMenus>? SiteMenus { get; private set; }
        #endregion
        public DbSet<OAuthProviders>? OAuthProviders { get; private set; }
        public DbSet<OAuthLoginRecords>? OAuthLoginRecords { get; private set; }
        public DbSet<Areas>? Areas { get; private set; }
        public DbSet<Payments>? Payments { get; private set; }
        public DbSet<SysUserOrg>? SysUserOrgs { get; private set; }
        public DbSet<RolePermission>? RolePermissions { get; private set; }
        public DbSet<NotifyTemplate>? NotifyTemplates { get; private set; }

        //管理员
        public DbSet<Managers>? Managers { get; private set; }
        public DbSet<ManagerLogs>? ManagerLogs { get; private set; }
        public DbSet<ManagerMenus>? ManagerMenus { get; private set; }


        #region (Article)
        //文章
        public DbSet<Articles>? Articles { get; private set; }
        public DbSet<ArticleGroups>? ArticleGroups { get; private set; }
        public DbSet<ArticleCategorys>? ArticleCategorys { get; private set; }
        public DbSet<ArticleCategoryRelations>? ArticleCategoryRelations { get; private set; }
        public DbSet<ArticleLabels>? ArticleLabels { get; private set; }
        public DbSet<ArticleLabelRelations>? ArticleLabelRelations { get; private set; }
        public DbSet<ArticleAlbums>? ArticleAlbums { get; private set; }
        public DbSet<ArticleAttachs>? ArticleAttachs { get; private set; }
        public DbSet<ArticleLikes>? ArticleLikes { get; private set; }
        public DbSet<ArticleContributes>? ArticleContributes { get; private set; }
        public DbSet<ArticleFieldValues>? ArticleFieldValues { get; private set; }
        public DbSet<ArticleComments>? ArticleComments { get; private set; }
        public DbSet<ArticleCommentLikes>? ArticleCommentLikes { get; private set; }
        #endregion

        #region (Member)
        //会员
        public DbSet<Members>? Members { get; private set; }
        public DbSet<MemberGroups>? MemberGroups { get; private set; }
        public DbSet<MemberRecharges>? MemberRecharges { get; private set; }
        public DbSet<MemberAttachRecords>? MemberAttachRecords { get; private set; }
        public DbSet<MemberPointRecords>? MemberPointRecords { get; private set; }
        public DbSet<MemberBalanceRecords>? MemberBalanceRecords { get; private set; }
        public DbSet<MemberMessages>? MemberMessages { get; private set; }
        #endregion

        #region (Order)
        //订单
        public DbSet<OrderPayments>? OrderPayments { get; private set; }
        #endregion

        #region (Apply)
        //应用
        public DbSet<Adverts>? Adverts { get; private set; }
        public DbSet<AdvertBanners>? AdvertBanners { get; private set; }
        public DbSet<Feedbacks>? Feedbacks { get; private set; }
        public DbSet<Links>? Links { get; private set; }
        #endregion

        #region 教学模块 (Learning)
        public DbSet<Course>? Courses { get; private set; }
        public DbSet<CourseCategory>? CourseCategories { get; private set; }
        public DbSet<Chapter>? Chapters { get; private set; }
        public DbSet<Content>? Contents { get; private set; }
        public DbSet<Resource>? Resources { get; private set; }
        public DbSet<CourseResourceMap>? CourseResourceMaps { get; private set; }
        #endregion

        #region 测评模块 (Testing)
        public DbSet<QuestionBank>? QuestionBanks { get; private set; }
        public DbSet<QuestionCategory>? QuestionCategories { get; private set; }
        public DbSet<Question>? Questions { get; private set; }
        public DbSet<TestPaper>? TestPapers { get; private set; }
        public DbSet<TestPaperQuestion>? TestPaperQuestions { get; private set; }
        public DbSet<TestPaperStrategy>? TestPaperStrategies { get; private set; }
        public DbSet<Quiz>? Quizzes { get; private set; }
        public DbSet<AnswerSheet>? AnswerSheets { get; private set; }
        public DbSet<AnswerSheetItem>? AnswerSheetItems { get; private set; }
        #endregion

        #region 基础模块 (System/Assets)
        // 系统通用任务与文件资产
        public DbSet<Job>? Jobs { get; private set; }
        public DbSet<JobItem>? JobItems { get; private set; }
        public DbSet<FileAsset>? FileAssets { get; private set; }
        public DbSet<SysApp>? SysApps { get; private set; }
        #endregion

        #region 数据组织 (DataOrg)
        public DbSet<RefineTemplateGroup>? RefineTemplateGroups { get; private set; }
        public DbSet<RefineTemplate>? RefineTemplates { get; private set; }
        #endregion

        #endregion

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // 忽略因 Identity 实体（如 UserClaim）与启用全局过滤的 ApplicationUser 之间存在必需关系而产生的警告
            // 由于 IdentityUserClaim<int> 的 UserId 是 int 类型（必需），而 ApplicationUser 启用了 IDataScoped 全局过滤，
            // EF Core 会警告若 User 被过滤，Claim 可能会状态不一致。此处明确忽略该警告。
            optionsBuilder.ConfigureWarnings(static w => w.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning));

            if (_auditInterceptor != null)
            {
                optionsBuilder.AddInterceptors(_auditInterceptor);
            }

            // 如果已经配置了数据库提供程序（例如在测试中使用 InMemory），则跳过默认配置
            if (optionsBuilder.IsConfigured)
            {
                return;
            }

            //默认只写了三种数据库，有需要自行加
            switch (_dbType)
            {
                case DBType.MySql:
                    optionsBuilder.UseMySql(_connectionString, ServerVersion.AutoDetect(_connectionString));
                    break;
                case DBType.Oracle:
                    optionsBuilder.UseOracle(_connectionString);
                    break;
                default:
                    //低于SQL Server 2016需要添加兼容配置，否则出错
                    optionsBuilder.UseSqlServer(_connectionString, static o => o.UseCompatibilityLevel(120));
                    // 禁止迁移创建外键：以工程法覆盖默认 SqlServer Migrations SQL 生成器
                    optionsBuilder.ReplaceService<IMigrationsSqlGenerator, MigrationsSqlGenerator>();
                    break;
            }
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        /// <summary>
        /// 模型构建器
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 配置数据权限全局查询过滤器
            ConfigureDataScopeFilters(modelBuilder);

            // Managers：在 Self 数据范围下，账号本人根据 UserId 也能看到自己的记录
            modelBuilder.Entity<Managers>().HasQueryFilter(e =>
                BypassQueryFilters
                || IsSuperAdmin
                || ScopeMode == DataScopeMode.All
                || (ScopeMode == DataScopeMode.Self && (e.CreateId == CurrentUserId || e.UserId == CurrentUserId))
                || (
                    (ScopeMode == DataScopeMode.OrgOnly || ScopeMode == DataScopeMode.OrgAndChild || ScopeMode == DataScopeMode.Custom)
                    && e.OrgId.HasValue
                    && AllowedOrgIds.Contains(e.OrgId.Value)
                   )
            );

            // 配置业务雪花ID全局查询过滤器
            GenSnowIdIndex(modelBuilder);

            // 自动加载所有模块配置 (Configurations/*.cs)
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        #region 数据权限过滤器配置

        /// <summary>
        /// 配置数据权限全局查询过滤器
        /// </summary>
        /// <param name="modelBuilder">模型构建器</param>
        /// <remarks>
        /// 针对实现了 IDataScoped 的所有实体，统一应用行级过滤
        /// V1 版本：仅使用 CreateId 做过滤；IsSuperAdmin=true 时不过滤
        /// 未来：可根据 ScopeMode/CurrentOrgId 扩展组织范围（不影响现有调用）
        /// </remarks>
        private void ConfigureDataScopeFilters(ModelBuilder modelBuilder)
        {
            // 遍历所有实现了 IDataScoped 接口的实体类型
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(IDataScoped).IsAssignableFrom(entityType.ClrType))
                {
                    // 使用反射调用泛型方法 SetDataScopeFilter
                    var method = typeof(AppDbContext)
                        .GetMethod(nameof(SetDataScopeFilter), BindingFlags.NonPublic | BindingFlags.Instance)
                        .MakeGenericMethod(entityType.ClrType);
                    method.Invoke(this, new object[] { modelBuilder });
                }
            }
        }

        /// <summary>
        /// 为指定实体设置数据范围过滤器
        /// </summary>
        /// <typeparam name="TEntity">实现 IDataScoped 的实体类型</typeparam>
        /// <param name="modelBuilder">模型构建器</param>
        private void SetDataScopeFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : class, IDataScoped
        {
            modelBuilder.Entity<TEntity>().HasQueryFilter(e =>
                BypassQueryFilters
                || IsSuperAdmin
                || ScopeMode == DataScopeMode.All
                || (ScopeMode == DataScopeMode.Self && e.CreateId == CurrentUserId)
                || (
                    (ScopeMode == DataScopeMode.OrgOnly || ScopeMode == DataScopeMode.OrgAndChild || ScopeMode == DataScopeMode.Custom)
                    && e.OrgId.HasValue
                    && AllowedOrgIds.Contains(e.OrgId.Value)
                   )
            );
        }

        #endregion

        #region 业务雪花ID配置

        /// <summary>
        /// 配置生成雪花Id数据库唯一索引
        /// </summary>
        /// <param name="modelBuilder">模型构建器</param>
        /// <remarks>
        /// </remarks>
        protected void GenSnowIdIndex(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(IBusinessSnowflakeId).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .HasIndex(nameof(IBusinessSnowflakeId.SnowId))
                        .IsUnique();
                }
            }
        }
        #endregion
    }
}
