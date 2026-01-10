using Common.Enums;
using Common.Helpers;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
using Common.Infrastructure.Security.DataScope;
using DBFactory.Interceptors;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using DBFactory.Abstractions;

namespace DBFactory.Database
{
    public class DbContextFactory : IDbContextFactory
    {
        private AppDbContext? content;
        private readonly IOptions<DbContextOption> _dbOptions;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor? _httpContextAccessor;
        private readonly IDataScopeContextAccessor? _dataScopeAccessor; // 新增：Ambient 数据权限上下文访问器（无 HttpContext 时回退）
        private readonly AuditInterceptor? _auditInterceptor;
        
        private DbContextOption Options => _dbOptions.Value;

        private static int _iSeed = 0;
        private static bool _isSet = true;
        private static readonly object _ObjectisSet_Look = new();

        /// <summary>
        /// 构造函数：支持请求态(HttpContext)与非请求态(Ambient DataScope)两种注入来源
        /// </summary>
        /// <param name="dbOptions">数据库配置选项（自动绑定 appsettings）</param>
        /// <param name="configuration">配置根接口</param>
        /// <param name="httpContextAccessor">HTTP 上下文访问器（请求态注入数据权限）</param>
        /// <param name="dataScopeAccessor">Ambient 数据权限访问器（后台作业/控制台等无 HttpContext 时回退）</param>
        /// <param name="auditInterceptor">审计拦截器</param>
        public DbContextFactory(
            IOptions<DbContextOption> dbOptions,
            IConfiguration configuration,
            IHttpContextAccessor? httpContextAccessor, 
            IDataScopeContextAccessor? dataScopeAccessor,
            AuditInterceptor? auditInterceptor = null)
        {
            _dbOptions = dbOptions;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _dataScopeAccessor = dataScopeAccessor;
            _auditInterceptor = auditInterceptor;

            //保证第一次初始化时对其赋值
            if (_isSet)
            {
                lock (_ObjectisSet_Look)
                {
                    if (_isSet)
                    {
                        _iSeed = Options?.ReadConnectionList?.Count ?? 0;
                        _isSet = false;
                    }
                }
            }
        }

        public AppDbContext CreateContext(WriteRoRead writeRoRead)
        {
            switch (writeRoRead)
            {
                ///写数据
                case WriteRoRead.Write:
                    content = new AppDbContext(Options?.DBType, Options?.WriteConnection, _auditInterceptor);
                    break;
                //读数据
                case WriteRoRead.Read:
                    // 读库列表为空时自动降级为写库
                    if (Options?.ReadConnectionList == null || !Options.ReadConnectionList.Any())
                    {
                        content = new AppDbContext(Options?.DBType, Options?.WriteConnection, _auditInterceptor);
                    }
                    else
                    {
                        content = new AppDbContext(Options?.DBType, GetReadConnection(Options!.Strategy, Options.ReadConnectionList!), _auditInterceptor);
                    }
                    //如果是读则不踪，优化性能
                    content.ChangeTracker.QueryTrackingBehavior = Microsoft.EntityFrameworkCore.QueryTrackingBehavior.NoTracking;
                    break;
            }
            if (content == null)
            {
                throw new InvalidOperationException();
            }

            // 注入数据权限上下文（从 HttpContext.Items 读取）
            InjectDataScopeContext(content);

            return content;
        }

        /// <summary>
        /// 创建指定类型的 DbContext
        /// </summary>
        public TContext Create<TContext>(string? instanceName = null, WriteRoRead type = WriteRoRead.Read) where TContext : DbContext
        {
            // 1. 获取配置名称
            string? configName = instanceName;
            if (string.IsNullOrWhiteSpace(configName))
            {
                configName = typeof(TContext).Name.Replace("Context", "");
            }

            // 2. 读取配置
            var dbConfig = _configuration.GetSection($"ConnectionStrings:{configName}").Get<DbContextOption>();
            if (dbConfig == null)
            {
                // 尝试直接读取 ConnectionStrings 下的同名节点
                var simpleConnStr = _configuration.GetConnectionString(configName!);
                if (!string.IsNullOrWhiteSpace(simpleConnStr))
                {
                    dbConfig = new DbContextOption 
                    { 
                        DBType = DBType.SqlServer, 
                        WriteConnection = simpleConnStr,
                        ReadConnectionList = new List<string>()
                    };
                }
                else
                {
                    throw new InvalidOperationException($"Configuration 'ConnectionStrings:{configName}' not found.");
                }
            }

            // 3. 确定连接字符串
            string connStr;
            if (type == WriteRoRead.Write)
            {
                connStr = dbConfig.WriteConnection;
            }
            else
            {
                // 读写分离降级逻辑
                if (dbConfig.ReadConnectionList != null && dbConfig.ReadConnectionList.Any())
                {
                    connStr = GetReadConnection(dbConfig.Strategy, dbConfig.ReadConnectionList);
                }
                else
                {
                    // 降级：复用写库
                    connStr = dbConfig.WriteConnection;
                }
            }

            // 4. 实例化
            // 注意：这里假设所有 TContext 都有 (DBType, string) 类型的构造函数
            var context = (TContext)Activator.CreateInstance(typeof(TContext), dbConfig.DBType, connStr)!;

            // 注入数据权限上下文（如果支持）
            if (context is IDataPermissionContext dataScopeContext)
            {
                InjectDataScopeContext(dataScopeContext);
            }

            return context;
        }

        /// <summary>
        /// 为 DbContext 注入数据权限上下文
        /// </summary>
        /// <param name="dbContext">数据库上下文</param>
        /// <remarks>
        /// 从 HttpContext.Items 读取由 DataScopeMiddleware 设置的用户上下文信息
        /// 并注入到 DbContext 的数据权限属性中，使全局查询过滤器生效
        /// </remarks>
        private void InjectDataScopeContext(IDataPermissionContext dbContext)
        {
            // 优先：请求态（有 HttpContext）从 Items 注入
            if (_httpContextAccessor?.HttpContext != null)
            {
                var httpContext = _httpContextAccessor.HttpContext;

                if (httpContext.Items.TryGetValue("CurrentUserId", out var userIdObj) && userIdObj is int userId)
                {
                    dbContext.CurrentUserId = userId;
                }
                if (httpContext.Items.TryGetValue("IsSuperAdmin", out var isSuperAdminObj) && isSuperAdminObj is bool isSuperAdmin)
                {
                    dbContext.IsSuperAdmin = isSuperAdmin;
                }
                if (httpContext.Items.TryGetValue("CurrentUserName", out var userNameObj) && userNameObj is string userName)
                {
                    dbContext.CurrentUserName = userName;
                }
                if (httpContext.Items.TryGetValue("CurrentRoles", out var rolesObj) && rolesObj is List<string> roles)
                {
                    dbContext.CurrentRoles = roles;
                }
                if (httpContext.Items.TryGetValue("CurrentRoleClaims", out var roleClaimsObj) && roleClaimsObj is List<string> roleClaims)
                {
                    dbContext.CurrentRoleClaims = roleClaims;
                }
                
                // 注入组织和数据范围信息
                if (httpContext.Items.TryGetValue("CurrentOrgId", out var orgIdObj) && orgIdObj is long orgId)
                {
                    dbContext.CurrentOrgId = orgId;
                }
                if (httpContext.Items.TryGetValue("ScopeMode", out var scopeModeObj) && scopeModeObj is DataScopeMode scopeMode)
                {
                    dbContext.ScopeMode = scopeMode;
                }
                if (httpContext.Items.TryGetValue("AllowedOrgIds", out var allowedObj) && allowedObj is List<long> allowed)
                {
                    dbContext.AllowedOrgIds = allowed;
                }

                // 请求态默认不绕过全局过滤
                dbContext.BypassQueryFilters = false;
                return;
            }

            // 回退：无 HttpContext（如 Hangfire/控制台）使用 Ambient DataScope 注入
            var ambient = _dataScopeAccessor?.Current;
            if (ambient != null)
            {
                if (ambient.UserId.HasValue) dbContext.CurrentUserId = ambient.UserId.Value;
                dbContext.IsSuperAdmin = ambient.IsSuperAdmin;
                dbContext.CurrentOrgId = ambient.OrgId;
                dbContext.BypassQueryFilters = ambient.BypassQueryFilters;
                if (!string.IsNullOrWhiteSpace(ambient.UserName)) dbContext.CurrentUserName = ambient.UserName;
                if (ambient.Roles != null) dbContext.CurrentRoles = ambient.Roles;
                if (ambient.RoleClaims != null) dbContext.CurrentRoleClaims = ambient.RoleClaims;
                
                // 注入组织和数据范围信息 (Ambient)
                dbContext.ScopeMode = ambient.ScopeMode;
                if (ambient.AllowedOrgIds != null)
                {
                    dbContext.AllowedOrgIds = ambient.AllowedOrgIds;
                }
                return;
            }

            // 双缺省：既无 HttpContext 也无 Ambient，保持最小权限（不绕过）
            dbContext.BypassQueryFilters = false;
        }

        #region 私有辅助函数
        /// <summary>
        /// 选择策略
        /// </summary>
        private string GetReadConnection(DBStrategy strategy, List<string> connections)
        {
            switch (strategy)
            {
                case DBStrategy.Polling:
                    //轮循策略
                    return Polling(connections);
                case DBStrategy.Random:
                    //随机策略
                    return Random(connections);
                default:
                    return connections.FirstOrDefault() ?? string.Empty;
            }
        }

        /// <summary>
        /// 随机策略
        /// </summary>
        private string Random(List<string> connections)
        {
            int i = new Random().Next(0, connections.Count);
            return connections[i];
        }

        /// <summary>
        /// 轮循策略
        /// </summary>
        /// <returns></returns>
        private string Polling(List<string> connections)
        {
            int count = connections.Count;
            int i = _iSeed++ % count;
            return connections[i];
        }
        #endregion
    }
}
