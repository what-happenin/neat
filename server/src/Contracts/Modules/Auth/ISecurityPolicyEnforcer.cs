namespace Contracts.Modules.Auth
{
    /// <summary>
    /// 认证安全策略执行器：防爆破、锁定与账号状态校验。
    /// </summary>
    public interface ISecurityPolicyEnforcer
    {
        /// <summary>
        /// 生成防爆破计数键。
        /// </summary>
        /// <param name="identifier">输入标识。</param>
        /// <param name="user">命中的账号。</param>
        /// <returns>缓存键。</returns>
        string BuildGuardKey(string identifier, ApplicationUser? user);

        /// <summary>
        /// 校验当前标识是否已锁定。
        /// </summary>
        /// <param name="guardKey">防爆破计数键。</param>
        Task EnsureNotLockedAsync(string guardKey);

        /// <summary>
        /// 累计登录失败次数。
        /// </summary>
        /// <param name="guardKey">防爆破计数键。</param>
        /// <param name="user">命中的账号。</param>
        Task CountLoginFailureAsync(string guardKey, ApplicationUser? user = null);

        /// <summary>
        /// 校验账号状态是否允许登录。
        /// </summary>
        /// <param name="user">账号实体。</param>
        void EnsureUserStatusValid(ApplicationUser user);
    }
}
