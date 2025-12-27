using Common.Enums;
using Common.Helpers;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
using Common.Infrastructure.Security.DataScope;
using DBFactory.Interceptors;

namespace DBFactory.Database
{
    public class DbContextFactory : IDbContextFactory
    {
        private AppDbContext? content;
        private readonly IOptions<DbContextOption> _dbOptions;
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
        /// <param name="httpContextAccessor">HTTP 上下文访问器（请求态注入数据权限）</param>
        /// <param name="dataScopeAccessor">Ambient 数据权限访问器（后台作业/控制台等无 HttpContext 时回退）</param>
        /// <param name="auditInterceptor">审计拦截器</param>
        public DbContextFactory(
            IOptions<DbContextOption> dbOptions,
            IHttpContextAccessor? httpContextAccessor, 
            IDataScopeContextAccessor? dataScopeAccessor,
            AuditInterceptor? auditInterceptor = null)
        {
            _dbOptions = dbOptions;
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
                    content = new AppDbContext(Options?.DBType, QueryStrategy(), _auditInterceptor);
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
        /// 为 DbContext 注入数据权限上下文
        /// </summary>
        /// <param name="dbContext">数据库上下文</param>
        /// <remarks>
        /// 从 HttpContext.Items 读取由 DataScopeMiddleware 设置的用户上下文信息
        /// 并注入到 DbContext 的数据权限属性中，使全局查询过滤器生效
        /// </remarks>
        private void InjectDataScopeContext(AppDbContext dbContext)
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
                // 预留：未来扩展组织/范围
                // if (httpContext.Items.TryGetValue("CurrentOrgId", out var orgIdObj) && orgIdObj is int orgId)
                //     dbContext.CurrentOrgId = orgId;
                // if (httpContext.Items.TryGetValue("ScopeMode", out var scopeModeObj) && scopeModeObj is DataScopeMode scopeMode)
                //     dbContext.ScopeMode = scopeMode;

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
                return;
            }

            // 双缺省：既无 HttpContext 也无 Ambient，保持最小权限（不绕过）
            dbContext.BypassQueryFilters = false;
        }

        #region 私有辅助函数
        /// <summary>
        /// 选择策略
        /// </summary>
        private string QueryStrategy()
        {
            switch (Options?.Strategy)
            {
                case DBStrategy.Polling:
                    //轮循策略
                    return Polling();
                case DBStrategy.Random:
                    //随机策略
                    return Random();
                default:
                    throw new Exception("分库查询策略不存在");
            }
        }

        /// <summary>
        /// 随机策略
        /// </summary>
        private string Random()
        {
            int i = new Random().Next(0, Options?.ReadConnectionList?.Count ?? 0);
            return Options?.ReadConnectionList?[i] ?? String.Empty;
        }

        /// <summary>
        /// 轮循策略
        /// </summary>
        /// <returns></returns>
        private string Polling()
        {
            int count = Options?.ReadConnectionList?.Count ?? 0;
            int i = _iSeed++ % count;
            return Options?.ReadConnectionList?[i] ?? String.Empty;
        }
        #endregion
    }
}
