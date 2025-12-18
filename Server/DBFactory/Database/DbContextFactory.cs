using Common.Emums;
using Common.Helpers;
using Microsoft.AspNetCore.Http;

namespace DBFactory.Database
{
    public class DbContextFactory : IDbContextFactory
    {
        private AppDbContext? content;
        private readonly DbContextOption? options;
        private readonly IHttpContextAccessor? _httpContextAccessor;

        private static int _iSeed = 0;
        private static bool _isSet = true;
        private static readonly object _ObjectisSet_Look = new();

        /// <summary>
        /// 构造函数（支持可选的 HttpContextAccessor 注入）
        /// </summary>
        /// <param name="httpContextAccessor">HTTP 上下文访问器（可选，用于数据权限）</param>
        public DbContextFactory(IHttpContextAccessor? httpContextAccessor = null)
        {
            _httpContextAccessor = httpContextAccessor;

            //读取配置文件数据库连接字符串
            options = Appsettings.ToObject<DbContextOption>(new string[] { "ConnectionStrings" });
            //保证第一次初始化时对其赋值
            if (_isSet)
            {
                lock (_ObjectisSet_Look)
                {
                    if (_isSet)
                    {
                        _iSeed = options?.ReadConnectionList?.Count ?? 0;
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
                    content = new AppDbContext(options?.DBType, options?.WriteConnection);
                    break;
                //读数据
                case WriteRoRead.Read:
                    content = new AppDbContext(options?.DBType, QueryStrategy());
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
            // 如果没有 HttpContextAccessor 或当前没有 HttpContext，则跳过
            if (_httpContextAccessor?.HttpContext == null)
            {
                return;
            }

            var httpContext = _httpContextAccessor.HttpContext;

            // 从 HttpContext.Items 读取用户上下文信息
            if (httpContext.Items.TryGetValue("CurrentUserId", out var userIdObj) && userIdObj is int userId)
            {
                dbContext.CurrentUserId = userId;
            }

            if (httpContext.Items.TryGetValue("IsSuperAdmin", out var isSuperAdminObj) && isSuperAdminObj is bool isSuperAdmin)
            {
                dbContext.IsSuperAdmin = isSuperAdmin;
            }

            // 预留：未来扩展组织信息
            // if (httpContext.Items.TryGetValue("CurrentOrgId", out var orgIdObj) && orgIdObj is int orgId)
            // {
            //     dbContext.CurrentOrgId = orgId;
            // }
            // if (httpContext.Items.TryGetValue("ScopeMode", out var scopeModeObj) && scopeModeObj is DataScopeMode scopeMode)
            // {
            //     dbContext.ScopeMode = scopeMode;
            // }
        }

        #region 私有辅助函数
        /// <summary>
        /// 选择策略
        /// </summary>
        private string QueryStrategy()
        {
            switch (options?.Strategy)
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
            int i = new Random().Next(0, options?.ReadConnectionList?.Count ?? 0);
            return options?.ReadConnectionList?[i] ?? String.Empty;
        }

        /// <summary>
        /// 轮循策略
        /// </summary>
        /// <returns></returns>
        private string Polling()
        {
            int count = options?.ReadConnectionList?.Count ?? 0;
            int i = _iSeed++ % count;
            return options?.ReadConnectionList?[i] ?? String.Empty;
        }
        #endregion
    }
}
