using Core.Constants;
using Core.Infrastructure.Cache;
using DataAccess.Database;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Seeders.System
{
    /// <summary>
    /// 演示角色( Demo )只读权限种子：为「演示人员」角色补齐全菜单 View 权限，
    /// 使其可浏览全部后台功能页面，但无任何增/删/改/授权操作权限。
    /// </summary>
    /// <remarks>
    /// 1. 使用场景：neatu.cn 生产站点即开源演示站，公开 demo 账号（独立密码，区别于种子默认 Qwe!23）
    ///    供访客体验框架功能；只读权限保证「能看全功能、改不了数据」。
    /// 2. 权限来源：与 AuditorRoleClaimSeeder 共用 <see cref="AuditorRoleClaimSeeder.SeedRoleReadOnlyPermissionsAsync"/>，
    ///    动态读取 Menu 表全部非空 View 权限码，新增菜单后重启即自动补齐。
    /// 3. 幂等：按 (RoleId, ClaimType, ClaimValue) 去重，不重复插入，不删用户后续新增的 Claims。
    /// 4. 播种后清理该角色下所有用户的权限缓存：防止「旧缓存空权限 12h」导致新种权限不生效
    ///    （本地/生产首次登录前人未登录则无缓存，此处为兜底防脏缓存）。
    /// 5. Order=13：排在 MenuSeeder(Order=10) 与 RoleClaimSeeder(Order=11)、AuditorRoleClaimSeeder(Order=12) 之后，
    ///    确保菜单与角色就位；只种 View 码，不种 Add/Edit/Delete，也不包含 codegen:execute。
    /// </remarks>
    public class DemoRoleClaimSeeder(AppDbContext context, ICacheService cacheService) : IDataSeeder
    {
        private readonly AppDbContext _context = context;
        private readonly ICacheService _cacheService = cacheService;

        public int Order => 13;

        public string Environment => "All";

        public async Task SeedAsync()
        {
            await AuditorRoleClaimSeeder.SeedRoleReadOnlyPermissionsAsync(_context, Core.Constants.RoleNames.Demo);

            // 幂等播种后清理该角色下用户权限缓存（旧缓存可能是空列表/旧权限，12h 内不刷新会挡新权限）
            var role = await _context.Set<ApplicationRole>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Name == Core.Constants.RoleNames.Demo);
            if (role == null)
            {
                return;
            }

            var userIds = await _context.Set<ApplicationUserRole>()
                .AsNoTracking()
                .Where(x => x.RoleId == role.Id)
                .Select(x => x.UserId)
                .ToListAsync();

            foreach (var userId in userIds)
            {
                await _cacheService.RemoveAsync(AuthCacheKeys.Permissions(userId));
            }
        }
    }
}