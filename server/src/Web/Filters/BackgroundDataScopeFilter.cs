using Microsoft.AspNetCore.Identity;
using DataAccess.Database;
using Core.Enums;
using Core.Infrastructure.BackgroundJobs;
using Hangfire.Server;
using Hangfire.Common;
using Core.Infrastructure.Security.DataScope;
using Microsoft.EntityFrameworkCore;

namespace Web.Filters
{
    /// <summary>
    /// Hangfire 全局过滤器：根据作业特性与作业参数，设置后台执行期的数据权限上下文。
    /// 默认行为：不绕过（Bypass=false），并将 UserId 设置为 Job.CreateId，使行级过滤按发起人生效。
    /// 如装饰 [BackgroundDataScope(Bypass=true)]，则集中绕过行级过滤。
    /// </summary>
    /// <remarks>
    ///  把过滤也改成中间件好不好？”不适合。Hangfire 执行不经过 ASP.NET 中间件管线，中间件无法包裹后台作业；应当继续使用 Hangfire 的 IServerFilter（或 JobActivator）来注入后台上下文，这是合适且通用的方式。
    /// </remarks>
    public sealed class BackgroundDataScopeFilter : JobFilterAttribute, IServerFilter
    {
        private readonly IServiceProvider _serviceProvider;
        public BackgroundDataScopeFilter(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void OnPerforming(PerformingContext filterContext)
        {
            using var scope = _serviceProvider.CreateScope();
            var accessor = scope.ServiceProvider.GetRequiredService<IDataScopeContextAccessor>();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // 1) 解析是否声明了作业级特性 [BackgroundDataScope(Bypass=...)]
            var job = filterContext.BackgroundJob.Job;
            bool bypass = false; // 默认不绕过
            var methodAttr = job.Method.GetCustomAttributes(typeof(BackgroundDataScopeAttribute), true)
                                       .Cast<BackgroundDataScopeAttribute>()
                                       .FirstOrDefault();
            var typeAttr = job.Type.GetCustomAttributes(typeof(BackgroundDataScopeAttribute), true)
                                     .Cast<BackgroundDataScopeAttribute>()
                                     .FirstOrDefault();
            var attr = methodAttr ?? typeAttr;
            if (attr != null)
            {
                bypass = attr.Bypass;
            }

            // 2) 从作业参数中提取 jobId（约定：第一个参数为 long jobId），据此查询 Job.CreateId 作为执行期用户
            int? userId = null;
            long jobId = 0;
            if (job.Args != null && job.Args.Any())
            {
                var arg0 = job.Args[0];
                if (arg0 is long l)
                {
                    jobId = l;
                }
                else if (arg0 is int i)
                {
                    jobId = i;
                }
                else if (long.TryParse(arg0?.ToString(), out var parsed))
                {
                    jobId = parsed;
                }
            }

            // 为保证能读取到 Job（即使 Job 实体受行级过滤约束），
            // 先临时开启 Bypass 读取 CreateId，再用最终策略（bypass 或按用户）进入执行期作用域。
            if (jobId > 0)
            {
                using (accessor.Use(new DataScopeContext { BypassQueryFilters = true }))
                {
                    var originalBypass = dbContext.BypassQueryFilters;
                    try
                    {
                        dbContext.BypassQueryFilters = true;
                        var jobEntity = dbContext.Set<Domain.Entities.System.Job>().FirstOrDefault(x => x.Id == jobId);
                        if (jobEntity != null)
                        {
                            userId = jobEntity.CreateId;
                        }
                    }
                    finally
                    {
                        dbContext.BypassQueryFilters = originalBypass;
                    }
                }
            }

            // 3) 查询用户名/角色/角色Claims，并判断是否超管
            string? userName = null;
            List<string>? roles = null;
            List<string>? roleClaims = null;
            bool isSuperAdmin = false;
            long? orgId = null;
            DataScopeMode scopeMode = DataScopeMode.Self;
            List<long>? allowedOrgIds = null;

            if (userId.HasValue && userId.Value > 0)
            {
                try
                {
                    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

                    // 使用 DbContext 查询用户详细信息（包含 OrgId 和 DataScope）
                    ApplicationUser? userEntity = null;
                    var originalBypass = dbContext.BypassQueryFilters;
                    try
                    {
                        dbContext.BypassQueryFilters = true;
                        userEntity = dbContext.Set<ApplicationUser>().AsNoTracking().FirstOrDefault(u => u.Id == userId.Value);

                        if (userEntity != null)
                        {
                            userName = userEntity.UserName;
                            orgId = userEntity.OrgId;
                            scopeMode = userEntity.DataScope;

                            // 计算允许的组织ID
                            if (orgId.HasValue)
                            {
                                allowedOrgIds = new List<long>();
                                if (scopeMode == DataScopeMode.OrgOnly)
                                {
                                    allowedOrgIds.Add(orgId.Value);
                                }
                                else if (scopeMode == DataScopeMode.OrgAndChild)
                                {
                                    var org = dbContext.Set<Domain.Entities.Identity.Org>().AsNoTracking().FirstOrDefault(o => o.Id == orgId.Value);
                                    if (org != null && !string.IsNullOrEmpty(org.Path))
                                    {
                                        var childIds = dbContext.Set<Domain.Entities.Identity.Org>().AsNoTracking()
                                            .Where(o => o.Path.StartsWith(org.Path))
                                            .Select(o => o.Id)
                                            .ToList();
                                        allowedOrgIds.AddRange(childIds);
                                    }
                                    else
                                    {
                                        allowedOrgIds.Add(orgId.Value);
                                    }
                                }
                                else if (scopeMode == DataScopeMode.Custom)
                                {
                                    allowedOrgIds.Add(orgId.Value);
                                }
                            }

                            // 获取角色（保留原有逻辑，或者直接从 userEntity 加载如果已包含）
                            var user = userManager.FindByIdAsync(userId.Value.ToString()).GetAwaiter().GetResult();
                            if (user != null)
                            {
                                var r = userManager.GetRolesAsync(user).GetAwaiter().GetResult();
                                roles = r?.ToList() ?? [];
                            }
                        }
                    }
                    finally
                    {
                        dbContext.BypassQueryFilters = originalBypass;
                    }

                    if (userEntity == null)
                    {
                        var user = userManager.FindByIdAsync(userId.Value.ToString()).GetAwaiter().GetResult();
                        if (user != null)
                        {
                            userName = user.UserName;
                        }
                    }

                    // Re-implementing role loading cleanly
                    if (!string.IsNullOrEmpty(userName))
                    {
                        var user = userManager.FindByNameAsync(userName).GetAwaiter().GetResult();
                        if (user != null)
                        {
                            var r = userManager.GetRolesAsync(user).GetAwaiter().GetResult();
                            roles = r?.ToList() ?? [];
                            roleClaims = [];
                            foreach (var rn in roles)
                            {
                                var role = roleManager.FindByNameAsync(rn).GetAwaiter().GetResult();
                                if (role != null)
                                {
                                    var claims = roleManager.GetClaimsAsync(role).GetAwaiter().GetResult();
                                    if (claims != null)
                                    {
                                        foreach (var c in claims)
                                        {
                                            var text = $"{c.Type}:{c.Value}";
                                            if (!roleClaims.Contains(text))
                                            {
                                                roleClaims.Add(text);
                                            }
                                        }
                                    }
                                }
                            }
                            isSuperAdmin = roles.Any(x => string.Equals(x, "SuperAdmin", StringComparison.OrdinalIgnoreCase));
                        }
                    }
                }
                catch
                {
                    // 静默失败
                }
            }

            // 4) 设置 Ambient 数据权限上下文
            var handle = accessor.Use(new DataScopeContext
            {
                UserId = userId,
                UserName = userName,
                Roles = roles,
                RoleClaims = roleClaims,
                IsSuperAdmin = isSuperAdmin,
                BypassQueryFilters = bypass,
                OrgId = orgId,
                ScopeMode = scopeMode,
                AllowedOrgIds = allowedOrgIds ?? new()
            });

            filterContext.Items[nameof(BackgroundDataScopeFilter)] = handle;
        }

        public void OnPerformed(PerformedContext filterContext)
        {
            if (filterContext.Items.TryGetValue(nameof(BackgroundDataScopeFilter), out var obj)
                && obj is IDisposable d)
            {
                d.Dispose();
            }
        }
    }
}



