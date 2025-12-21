using Common.Emums;
using Common.Helpers;
using Common.Extensions;
using Microsoft.Extensions.Options;
using Model.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Model.Models.Learning;
using Model.Models.Testing;
using Model.Abstractions.Entities;
using Model.Models.System;
using System.Reflection;

namespace DBFactory.Database
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int,
        ApplicationUserClaim, ApplicationUserRole, ApplicationUserLogin, ApplicationRoleClaim, ApplicationUserToken>
    {
        private readonly DBType _dbType;
        private readonly string _connectionString = string.Empty;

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
        public int? CurrentOrgId { get; set; }

        /// <summary>
        /// 是否集中绕过全局查询过滤器（用于后台作业等无请求态场景）
        /// </summary>
        public bool BypassQueryFilters { get; set; }

        /// <summary>
        /// 数据范围模式（预留字段）
        /// </summary>
        /// <remarks>
        /// 预留：未来扩展不同级别的数据范围控制
        /// V1 版本固定为 OnlySelf（仅自己的数据）
        /// </remarks>
        public DataScopeMode ScopeMode { get; set; } = DataScopeMode.OnlySelf;

        #endregion

        /// <summary>
        /// 默认连接写数据库
        /// </summary>
        public AppDbContext(DbContextOptions<AppDbContext> options, IOptions<DbContextOption> dbOptions) : base(options)
        {
            var config = dbOptions.Value;
            _dbType = config.DBType;
            _connectionString = config.WriteConnection;
        }

        /// <summary>
        /// 指定读写分离模式连接
        /// </summary>
        public AppDbContext(DBType? dbType, string? connectionString)
        {
            _dbType = dbType ?? DBType.SqlServer; //数据库类型
            _connectionString = connectionString ?? String.Empty; //连接字符串
        }

        #region 实体到表的映射===========================
        //系统
        public DbSet<SysConfig>? SysConfigs { get; private set; }
        public DbSet<Sites>? Sites { get; private set; }
        public DbSet<SiteDomains>? SiteDomains { get; private set; }
        public DbSet<SiteChannels>? SiteChannels { get; private set; }
        public DbSet<SiteChannelFields>? SiteChannelFields { get; private set; }
        public DbSet<SitePayments>? SitePayments { get; private set; }
        public DbSet<SiteMenus>? SiteMenus { get; private set; }
        public DbSet<SiteOAuths>? SiteOAuths { get; private set; }
        public DbSet<SiteOAuthLogins>? SiteOAuthLogins { get; private set; }
        public DbSet<Areas>? Areas { get; private set; }
        public DbSet<Payments>? Payments { get; private set; }
        public DbSet<NotifyTemplates>? NotifyTemplates { get; private set; }

        //管理员
        public DbSet<Managers>? Managers { get; private set; }
        public DbSet<ManagerLogs>? ManagerLogs { get; private set; }
        public DbSet<ManagerMenus>? ManagerMenus { get; private set; }
        public DbSet<ManagerMenuModels>? ManagerMenuModels { get; private set; }
        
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
        
        //会员
        public DbSet<Members>? Members { get; private set; }
        public DbSet<MemberGroups>? MemberGroups { get; private set; }
        public DbSet<MemberRecharges>? MemberRecharges { get; private set; }
        public DbSet<MemberAttachRecords>? MemberAttachRecords { get; private set; }
        public DbSet<MemberPointRecords>? MemberPointRecords { get; private set; }
        public DbSet<MemberBalanceRecords>? MemberBalanceRecords { get; private set; }
        public DbSet<MemberMessages>? MemberMessages { get; private set; }

        //订单
        public DbSet<OrderPayments>? OrderPayments { get; private set; }

        //应用
        public DbSet<Adverts>? Adverts { get; private set; }
        public DbSet<AdvertBanners>? AdvertBanners { get; private set; }
        public DbSet<Feedbacks>? Feedbacks { get; private set; }
        public DbSet<Links>? Links { get; private set; }

        // 教学模块
        public DbSet<Course>? Courses { get; private set; }
        public DbSet<CourseCategory>? CourseCategories { get; private set; }
        public DbSet<Chapter>? Chapters { get; private set; }
        public DbSet<Content>? Contents { get; private set; }
        public DbSet<Resource>? Resources { get; private set; }
        public DbSet<CourseResourceMap>? CourseResourceMaps { get; private set; }

        // 测评模块（驼峰命名）
        public DbSet<QuestionBank>? QuestionBanks { get; private set; }
        public DbSet<QuestionCategory>? QuestionCategories { get; private set; }
        public DbSet<Question>? Questions { get; private set; }
        public DbSet<TestPaper>? TestPapers { get; private set; }
        public DbSet<TestPaperQuestion>? TestPaperQuestions { get; private set; }
        public DbSet<TestPaperStrategy>? TestPaperStrategies { get; private set; }
        public DbSet<Quiz>? Quizzes { get; private set; }
        public DbSet<AnswerSheet>? AnswerSheets { get; private set; }
        public DbSet<AnswerSheetItem>? AnswerSheetItems { get; private set; }

        // 系统通用任务与文件资产
        public DbSet<Job>? Jobs { get; private set; }
        public DbSet<JobItem>? JobItems { get; private set; }
        public DbSet<FileAsset>? FileAssets { get; private set; }
        
        #endregion

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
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
                    optionsBuilder.UseSqlServer(_connectionString, o => o.UseCompatibilityLevel(120));
                    break;
            }
        }

        /// <summary>
        /// 全局保存前统一处理审计与数据归属
        /// </summary>
        private void ApplyAuditAndOwnership()
        {
            var now = DateTime.Now;
            var entries = ChangeTracker.Entries().Where(e =>
                e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                var entity = entry.Entity;

                // 1) 统一审计字段（IAuditableEntity）
                if (entity is IAuditableEntity aud)
                {
                    if (entry.State == EntityState.Added)
                    {
                        // 创建时间/人（若为空则填充）
                        if (aud.CreatedTime == default)
                            aud.CreatedTime = now;
                        // 尽力填充 CreatedBy（如无法获得用户名，可用 uid:xx 兜底或保持 null）
                        if (string.IsNullOrWhiteSpace(aud.CreatedBy))
                            aud.CreatedBy = !string.IsNullOrWhiteSpace(CurrentUserName) ? CurrentUserName : (CurrentUserId > 0 ? $"uid:{CurrentUserId}" : aud.CreatedBy);

                        // 新增时也同步设置修改时间
                        aud.ModifiedTime = now;
                        if (string.IsNullOrWhiteSpace(aud.ModifiedBy))
                            aud.ModifiedBy = !string.IsNullOrWhiteSpace(CurrentUserName) ? CurrentUserName : (CurrentUserId > 0 ? $"uid:{CurrentUserId}" : aud.ModifiedBy);
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        aud.ModifiedTime = now;
                        if (CurrentUserId > 0)
                            aud.ModifiedBy = $"uid:{CurrentUserId}";
                    }
                }

                // 2) 数据范围归属（IDataScoped）
                if (entity is IDataScoped scoped && entry.State == EntityState.Added)
                {
                    // 当 CreateId 尚未正确赋值时，自动按当前上下文用户填充
                    if (scoped.CreateId <= 0 && CurrentUserId > 0)
                        scoped.CreateId = CurrentUserId;
                    // 未来可在此填充 OrgId：if (scoped.OrgId == null) scoped.OrgId = CurrentOrgId;
                }
            }
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplyAuditAndOwnership();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            ApplyAuditAndOwnership();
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

            //用户导航属性与外链关系
            modelBuilder.Entity<ApplicationUser>(b =>
            {
                b.HasMany(e => e.Claims).WithOne(e => e.User).HasForeignKey(uc => uc.UserId).IsRequired();
                b.HasMany(e => e.Logins).WithOne(e => e.User).HasForeignKey(ul => ul.UserId).IsRequired();
                b.HasMany(e => e.Tokens).WithOne(e => e.User).HasForeignKey(ut => ut.UserId).IsRequired();
                b.HasMany(e => e.UserRoles).WithOne(e => e.User).HasForeignKey(ur => ur.UserId).IsRequired();
            });
            modelBuilder.Entity<ApplicationRole>(b =>
            {
                b.HasMany(e => e.UserRoles).WithOne(e => e.Role).HasForeignKey(ur => ur.RoleId).IsRequired();
                b.HasMany(e => e.RoleClaims).WithOne(e => e.Role).HasForeignKey(rc => rc.RoleId).IsRequired();
            });

            //配置实体类型映射到的表名
            modelBuilder.Entity<ApplicationUser>().ToTable("Users");
            modelBuilder.Entity<ApplicationRole>().ToTable("Roles");
            modelBuilder.Entity<ApplicationUserLogin>().ToTable("UserLogins");
            modelBuilder.Entity<ApplicationUserClaim>().ToTable("UserClaims");
            modelBuilder.Entity<ApplicationUserRole>().ToTable("UserRoles");
            modelBuilder.Entity<ApplicationRoleClaim>().ToTable("RoleClaims");
            modelBuilder.Entity<ApplicationUserToken>().ToTable("UserTokens");

            // 测评模块表名与索引（保留导航属性，但禁用数据库级联）
            modelBuilder.Entity<QuestionBank>(e =>
            {
                e.ToTable("QuestionBanks");
                e.HasIndex(x => x.CourseId);
               
            });
            modelBuilder.Entity<QuestionCategory>(e =>
            {
                e.ToTable("QuestionCategories");
                e.HasIndex(x => x.QuestionBankId);
                e.HasIndex(x => x.ParentId);
                e.HasIndex(x => x.CourseId);
            });
            modelBuilder.Entity<Question>(e =>
            {
                e.ToTable("Questions");
                e.HasIndex(x => x.CategoryId);
                e.HasIndex(x => x.CourseId);
            });

            // 测评模块其他实体与关系配置（避免 SQL Server 多重级联路径）
            modelBuilder.Entity<TestPaper>(e =>
            {
                e.ToTable("TestPapers");
                e.HasIndex(x => x.QuestionBankId);
                e.HasIndex(x => x.Code);
            });

            modelBuilder.Entity<TestPaperQuestion>(e =>
            {
                e.ToTable("TestPaperQuestions");
                e.HasIndex(x => x.TestPaperId);
                e.HasIndex(x => x.SectionId);
                e.HasIndex(x => x.QuestionId);
                e.HasIndex(x => x.QuestionCategoryId);

                // TestPaperQuestion -> TestPaper（可级联删除大题目）
                e.HasOne<TestPaper>()
                 .WithMany()
                 .HasForeignKey(x => x.TestPaperId)
                 .OnDelete(DeleteBehavior.NoAction);

                // TestPaperQuestion -> Question（不级联，避免多级联路径）
                e.HasOne<Question>()
                 .WithMany()
                 .HasForeignKey(x => x.QuestionId)
                 .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<Quiz>(e =>
            {
                e.ToTable("Quizzes");
                e.HasIndex(x => x.TestPaperId);
                e.HasIndex(x => x.CourseId);

                // Quiz -> TestPaper（不级联，避免从 TestPaper 触发多路径级联）
                e.HasOne<TestPaper>()
                 .WithMany(tp => tp.Quizzes)
                 .HasForeignKey(x => x.TestPaperId)
                 .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<AnswerSheet>(e =>
            {
                e.ToTable("AnswerSheets");
                e.HasIndex(x => x.TestPaperId);
                e.HasIndex(x => x.QuizId);
                e.HasIndex(x => x.MemberId);

                // AnswerSheet -> Quiz（不级联）
                e.HasOne<Quiz>(x => x.Quiz)
                 .WithMany()
                 .HasForeignKey(x => x.QuizId)
                 .OnDelete(DeleteBehavior.NoAction);

                // AnswerSheet -> Members（不级联）
                e.HasOne<Members>(x => x.Member)
                 .WithMany()
                 .HasForeignKey(x => x.MemberId)
                 .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<AnswerSheetItem>(e =>
            {
                e.ToTable("AnswerSheetItems");
                e.HasIndex(x => x.AnswerSheetId);
                e.HasIndex(x => x.TestPaperId);
                e.HasIndex(x => x.TestPaperQuestionId);
                e.HasIndex(x => x.QuestionId);

                // AnswerSheetItem -> AnswerSheet（允许父删子随删）
                e.HasOne<AnswerSheet>(x => x.AnswerSheet)
                 .WithMany()
                 .HasForeignKey(x => x.AnswerSheetId)
                 .OnDelete(DeleteBehavior.NoAction);

                // 以下关系均不级联，避免从 TestPaper 产生多条路径到 AnswerSheetItem
                e.HasOne<TestPaper>()
                 .WithMany()
                 .HasForeignKey(x => x.TestPaperId)
                 .OnDelete(DeleteBehavior.NoAction);

                e.HasOne<TestPaperQuestion>()
                 .WithMany()
                 .HasForeignKey(x => x.TestPaperQuestionId)
                 .OnDelete(DeleteBehavior.NoAction);

                e.HasOne<Question>()
                 .WithMany()
                 .HasForeignKey(x => x.QuestionId)
                 .OnDelete(DeleteBehavior.NoAction);
            });

            //添加种子数据
            IList<ApplicationRole>? roleList = JsonHelper.ToJson<IList<ApplicationRole>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/roles.json")));
            if (roleList != null)
            {
                modelBuilder.Entity<ApplicationRole>().HasData(roleList);
            }
            
            IList<ApplicationUser>? userList = JsonHelper.ToJson<IList<ApplicationUser>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/users.json")));
            if(userList != null)
            {
                modelBuilder.Entity<ApplicationUser>().HasData(userList);
            }
            
            IList<ApplicationUserRole>? userRoleList = JsonHelper.ToJson<IList<ApplicationUserRole>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/user_roles.json")));
            if(userRoleList != null)
            {
                modelBuilder.Entity<ApplicationUserRole>().HasData(userRoleList);
            }
            
            IList<Managers>? managerList = JsonHelper.ToJson<IList<Managers>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/managers.json")));
            if (managerList != null)
            {
                modelBuilder.Entity<Managers>().HasData(managerList);
            }
            
            IList<SysConfig>? configList = JsonHelper.ToJson<IList<SysConfig>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/sysconfig.json")));
            if (configList != null)
            {
                modelBuilder.Entity<SysConfig>().HasData(configList);
            }
            
            IList<Sites>? siteList = JsonHelper.ToJson<IList<Sites>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/sites.json")));
            if (siteList != null)
            {
                modelBuilder.Entity<Sites>().HasData(siteList);
            }

            IList<SiteChannels>? channelList = JsonHelper.ToJson<IList<SiteChannels>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/site_channels.json")));
            if (channelList != null)
            {
                modelBuilder.Entity<SiteChannels>().HasData(channelList);
            }

            IList<SiteMenus>? menulList = JsonHelper.ToJson<IList<SiteMenus>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/site_menus.json")));
            if (menulList != null)
            {
                modelBuilder.Entity<SiteMenus>().HasData(menulList);
            }

            IList<ManagerMenuModels>? modelList = JsonHelper.ToJson<IList<ManagerMenuModels>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/manager_menu_models.json")));
            if (modelList != null)
            {
                modelBuilder.Entity<ManagerMenuModels>().HasData(modelList);
            }
            
            IList<ManagerMenus>? menuList = JsonHelper.ToJson<IList<ManagerMenus>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/manager_menus.json")));
            if (menuList != null)
            {
                modelBuilder.Entity<ManagerMenus>().HasData(menuList);
            }
            
            IList<Payments>? payList = JsonHelper.ToJson<IList<Payments>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/payments.json")));
            if (payList != null)
            {
                modelBuilder.Entity<Payments>().HasData(payList);
            }

            IList<NotifyTemplates>? notifyList = JsonHelper.ToJson<IList<NotifyTemplates>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/notify_templates.json")));
            if (notifyList != null)
            {
                modelBuilder.Entity<NotifyTemplates>().HasData(notifyList);
            }

            IList<MemberGroups>? groupList = JsonHelper.ToJson<IList<MemberGroups>>(File.ReadAllText(FileHelper.GetCurrPath(@"/DataSeed/member_groups.json")));
            if (groupList != null)
            {
                modelBuilder.Entity<MemberGroups>().HasData(groupList);
            }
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
                        .GetMethod(nameof(SetDataScopeFilter), BindingFlags.NonPublic | BindingFlags.Instance)!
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
        /// <remarks>
        /// V1：仅使用 CreateId 做过滤；IsSuperAdmin=true 时不过滤
        /// 未来：可根据 ScopeMode/CurrentOrgId 扩展组织范围（不影响现有调用）
        /// 
        /// 过滤逻辑：
        /// 1. 超级管理员（IsSuperAdmin = true）：不应用任何过滤，可访问所有数据
        /// 2. 普通用户：只能访问 CreateId = CurrentUserId 的数据
        /// 
        /// 预留扩展（暂不启用）：
        /// - 组织范围：ScopeMode == DataScopeMode.Org && e.OrgId == CurrentOrgId
        /// - 组织及子组织：ScopeMode == DataScopeMode.OrgAndSub && OrgHelper.IsInOrgTree(e.OrgId, CurrentOrgId)
        /// </remarks>
        private void SetDataScopeFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : class, IDataScoped
        {
            modelBuilder.Entity<TEntity>().HasQueryFilter(e =>
                BypassQueryFilters
                || IsSuperAdmin
                || e.CreateId == CurrentUserId
                // 预留扩展（暂不启用）：
                // || (ScopeMode == DataScopeMode.Org && e.OrgId != null && e.OrgId == CurrentOrgId)
                // || (ScopeMode == DataScopeMode.OrgAndSub && OrgHelper.IsInOrgTree(e.OrgId, CurrentOrgId))
            );
        }

        #endregion
    }
}
