using Core.Constants;
using DataAccess.Database;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Seeders.System
{
    /// <summary>
    /// 基线角色权限声明种子：为「系统管理员(admin)」角色幂等补齐系统管理域全量权限码。
    /// </summary>
    /// <remarks>
    /// 1. 权限模型：权限码存储于 ApplicationRoleClaim（ClaimType="Permission", ClaimValue=权限码），
    ///    由 PermissionService.LoadPermissionsAsync 读取角色 Claims 聚合得到用户权限集合。
    /// 2. 超级管理员(superadmin) 在 PermissionAuthorizationHandler 中按角色名直接放行，无需种 Claims。
    /// 3. 本种子仅为 admin 角色补齐「系统管理域 + 身份域 + 通知域 + OAuth 域 + OpenApi 域」的 View/Edit/Add/Delete 全量权限，
    ///    operator/auditor 暂不种（上线后按需通过 UI 配置）。
    /// 4. 幂等：按 (RoleId, ClaimType, ClaimValue) 去重，已存在的跳过，不重复插入；不删除用户后续新增的 Claims。
    /// 5. Order=11：排在 MenuSeeder(Order=10) 之后，确保角色与菜单均就位后再种权限。
    /// </remarks>
    public class RoleClaimSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 11;
        public string Environment => "All";

        /// <summary>
        /// 权限声明统一类型（与 RoleService.SaveAuthorizeAsync 保持一致）
        /// </summary>
        private const string PermissionClaimType = "Permission";

        public async Task SeedAsync()
        {
            // 1. 定位 admin 角色（按名称，避免依赖主键）
            var adminRole = await _context.Set<ApplicationRole>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Name == RoleNames.SystemAdmin);
            if (adminRole == null)
            {
                // 角色尚未播种（SysUserSeeder 未跑或被跳过），本次不种
                return;
            }

            var roleId = adminRole.Id;

            // 2. 读取该角色已有的权限 Claims（幂等基础）
            var existingValues = await _context.Set<ApplicationRoleClaim>()
                .AsNoTracking()
                .Where(x => x.RoleId == roleId && x.ClaimType == PermissionClaimType)
                .Select(x => x.ClaimValue)
                .ToListAsync();

            // 3. 计算待新增的权限码（全量基线 - 已有）
            var baselinePermissions = GetBaselinePermissions();
            var toAdd = baselinePermissions
                .Where(p => !existingValues.Contains(p, StringComparer.OrdinalIgnoreCase))
                .ToList();

            if (toAdd.Count == 0)
            {
                return;
            }

            // 4. 批量插入缺失项
            var newClaims = toAdd.Select(value => new ApplicationRoleClaim
            {
                RoleId = roleId,
                ClaimType = PermissionClaimType,
                ClaimValue = value
            }).ToList();

            await _context.Set<ApplicationRoleClaim>().AddRangeAsync(newClaims);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// admin 角色基线权限码（系统管理域 + 身份域 + 通知域 + OAuth 域 + OpenApi 域，全量 View/Add/Edit/Delete）。
        /// 与 Permissions 常量定义保持一致；新增权限常量时按域补入此处。
        /// </summary>
        private static List<string> GetBaselinePermissions() => new()
        {
            // Identity 域
            Permissions.Identity.User.View,
            Permissions.Identity.User.Add,
            Permissions.Identity.User.Edit,
            Permissions.Identity.User.Delete,
            Permissions.Identity.User.Reset,
            Permissions.Identity.Role.View,
            Permissions.Identity.Role.Add,
            Permissions.Identity.Role.Edit,
            Permissions.Identity.Role.Delete,
            Permissions.Identity.Role.Auth,
            Permissions.Identity.Menu.View,
            Permissions.Identity.Menu.Add,
            Permissions.Identity.Menu.Edit,
            Permissions.Identity.Menu.Delete,
            Permissions.Identity.Org.View,
            Permissions.Identity.Org.Add,
            Permissions.Identity.Org.Edit,
            Permissions.Identity.Org.Delete,

            // System 域
            Permissions.System.Area.View,
            Permissions.System.Area.Add,
            Permissions.System.Area.Edit,
            Permissions.System.Area.Delete,
            Permissions.System.Log.View,
            Permissions.System.Log.Delete,
            Permissions.System.Job.View,
            Permissions.System.Job.Add,
            Permissions.System.Job.Edit,
            Permissions.System.Job.Delete,
            Permissions.System.FileAsset.View,
            Permissions.System.FileAsset.Delete,
            Permissions.System.Dict.View,
            Permissions.System.Dict.Add,
            Permissions.System.Dict.Edit,
            Permissions.System.Dict.Delete,
            Permissions.System.DevTool.View,
            Permissions.System.DevTool.CodeGen,
            Permissions.System.DevTool.CodeGenExecute,
            Permissions.System.DevTool.Components,
            Permissions.System.Setting.View,
            Permissions.System.Setting.Edit,
            Permissions.System.Monitor.View,
            Permissions.System.Monitor.Cache,
            Permissions.System.Monitor.OnlineKick,

            // Notification 域
            Permissions.Notification.Announcement.View,
            Permissions.Notification.Announcement.Add,
            Permissions.Notification.Announcement.Edit,
            Permissions.Notification.Announcement.Delete,
            Permissions.Notification.UserMessage.View,
            Permissions.Notification.UserMessage.Add,
            Permissions.Notification.UserMessage.Edit,
            Permissions.Notification.UserMessage.Delete,
            Permissions.Notification.UserMessage.Send,
            Permissions.Notification.NotifyTemplate.View,
            Permissions.Notification.NotifyTemplate.Add,
            Permissions.Notification.NotifyTemplate.Edit,
            Permissions.Notification.NotifyTemplate.Delete,

            // OAuth 域
            Permissions.OAuth.Provider.View,
            Permissions.OAuth.Provider.Add,
            Permissions.OAuth.Provider.Edit,
            Permissions.OAuth.Provider.Delete,
            Permissions.OAuth.Record.View,
            Permissions.OAuth.Record.Delete,

            // OpenApi 域
            Permissions.OpenApi.Client.View,
            Permissions.OpenApi.Client.Add,
            Permissions.OpenApi.Client.Edit,
            Permissions.OpenApi.Client.Delete
        };
    }
}
