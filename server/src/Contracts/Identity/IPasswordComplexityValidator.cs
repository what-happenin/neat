namespace Contracts.Identity
{
    /// <summary>
    /// 密码复杂度校验器（NONE / LOW / MEDIUM / HIGH 四档，读配置 IdentitySettings:Password:ComplexityLevel）
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 后端强校验，不依赖前端 rules
    /// 2. 落点：改密、验证码重置、邮箱找回重置、后台建号/重置密码
    /// 3. 纯策略对象，不继承 IBaseService（无数据访问需求）
    /// </remarks>
    public interface IPasswordComplexityValidator
    {
        /// <summary>
        /// 当前生效的复杂度档位
        /// </summary>
        string CurrentLevel { get; }

        /// <summary>
        /// 校验密码复杂度，不满足时抛出 ResponseException
        /// </summary>
        /// <param name="password">待校验密码</param>
        void Validate(string? password);
    }
}
