using Common.Emums;
using Common.Helpers;
using Common.Extensions;
using Model.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Model.Models.Learning;
using Model.Models.Testing;

namespace DBFactory.Database
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int,
        ApplicationUserClaim, ApplicationUserRole, ApplicationUserLogin, ApplicationRoleClaim, ApplicationUserToken>
    {
        private readonly DBType _dbType;
        private readonly string _connectionString = string.Empty;

        /// <summary>
        /// 默认连接写数据库
        /// </summary>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            _dbType = Appsettings.GetValue(["ConnectionStrings", "DBType"]).ToEnum<DBType>();//数据库类型
            _connectionString = Appsettings.GetValue(["ConnectionStrings", "WriteConnection"]);//连接字符串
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
        public DbSet<SysConfig>? sysconfig { get; private set; }
        public DbSet<Sites>? sites { get; private set; }
        public DbSet<SiteDomains>? site_domains { get; private set; }
        public DbSet<SiteChannels>? site_channels { get; private set; }
        public DbSet<SiteChannelFields>? site_channel_fields { get; private set; }
        public DbSet<SitePayments>? site_payments { get; private set; }
        public DbSet<SiteMenus>? site_menus { get; private set; }
        public DbSet<SiteOAuths>? site_oauths { get; private set; }
        public DbSet<SiteOAuthLogins>? site_oauth_logins { get; private set; }
        public DbSet<Areas>? areas { get; private set; }
        public DbSet<Payments>? payments { get; private set; }
        public DbSet<NotifyTemplates>? notify_templates { get; private set; }

        //管理员
        public DbSet<Managers>? managers { get; private set; }
        public DbSet<ManagerLogs>? manager_logs { get; private set; }
        public DbSet<ManagerMenus>? manager_menus { get; private set; }
        public DbSet<ManagerMenuModels>? manager_menu_models { get; private set; }
        
        //文章
        public DbSet<Articles>? articles { get; private set; }
        public DbSet<ArticleGroups>? article_groups { get; private set; }
        public DbSet<ArticleCategorys>? article_categorys { get; private set; }
        public DbSet<ArticleCategoryRelations>? article_category_relations { get; private set; }
        public DbSet<ArticleLabels>? article_labels { get; private set; }
        public DbSet<ArticleLabelRelations>? article_label_relations { get; private set; }
        public DbSet<ArticleAlbums>? article_albums { get; private set; }
        public DbSet<ArticleAttachs>? article_attachs { get; private set; }
        public DbSet<ArticleLikes>? article_likes { get; private set; }
        public DbSet<ArticleContributes>? article_contributes { get; private set; }
        public DbSet<ArticleFieldValues>? article_field_values { get; private set; }
        public DbSet<ArticleComments>? article_comments { get; private set; }
        public DbSet<ArticleCommentLikes>? article_comment_likes { get; private set; }
        
        //会员
        public DbSet<Members>? members { get; private set; }
        public DbSet<MemberGroups>? member_groups { get; private set; }
        public DbSet<MemberRecharges>? member_recharges { get; private set; }
        public DbSet<MemberAttachRecords>? member_attach_records { get; private set; }
        public DbSet<MemberPointRecords>? member_point_records { get; private set; }
        public DbSet<MemberBalanceRecords>? member_balance_records { get; private set; }
        public DbSet<MemberMessages>? member_messages { get; private set; }

        //订单
        public DbSet<OrderPayments>? order_payments { get; private set; }

        //应用
        public DbSet<Adverts>? app_adverts { get; private set; }
        public DbSet<AdvertBanners>? app_advert_banners { get; private set; }
        public DbSet<Feedbacks>? app_feedbacks { get; private set; }
        public DbSet<Links>? app_links { get; private set; }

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
        /// 模型构建器
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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
            modelBuilder.Entity<ApplicationUser>().ToTable("users");
            modelBuilder.Entity<ApplicationRole>().ToTable("roles");
            modelBuilder.Entity<ApplicationUserLogin>().ToTable("user_logins");
            modelBuilder.Entity<ApplicationUserClaim>().ToTable("user_claims");
            modelBuilder.Entity<ApplicationUserRole>().ToTable("user_roles");
            modelBuilder.Entity<ApplicationRoleClaim>().ToTable("role_claims");
            modelBuilder.Entity<ApplicationUserToken>().ToTable("user_tokens");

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
    }
}
