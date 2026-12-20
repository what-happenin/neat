using Core.Constants;
using Core.Exceptions;
using Microsoft.AspNetCore.Identity;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Services.Foundation.Security
{
    /// <summary>
    /// 演示账号保护守卫：拦截 Demo 角色的自助变更操作。
    /// </summary>
    /// <remarks>
    /// 公开演示站（neatu.cn）的 demo 账号密码是公开的（Demo!23），任何访客都能登录。
    /// 若允许其自助「修改密码 / 修改资料 / 注销账号」，公开密码会被篡改、账号可能被注销，
    /// 导致演示站对后续访客失效。故对所有 Demo 角色的用户统一拦截这三类自助操作。
    /// 管理员侧的重置密码/删除仍不受影响（由管理员权限接口控制）。
    /// </remarks>
    public static class DemoAccountGuard
    {
        /// <summary>
        /// 校验当前用户是否为演示账号，是则抛出「演示账号不支持此操作」。
        /// </summary>
        public static async Task EnsureNotDemoAsync(UserManager<ApplicationUser> userManager, ApplicationUser user, ITextProvider textProvider)
        {
            if (await userManager.IsInRoleAsync(user, RoleNames.Demo))
            {
                throw new ResponseException(textProvider.Get("Identity.User.DemoNotAllowed"));
            }
        }
    }
}