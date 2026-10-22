namespace Contracts.Foundation.Security
{
    /// <summary>
    /// 密码复杂度校验器接口（NONE / LOW / MEDIUM / HIGH 四档）
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 档位来自动态安全策略配置（SecurityPolicyConfig，后台可改、保存后立即生效），默认 MEDIUM
    /// 2. 后端强校验，不依赖前端 rules
    /// 3. 落点：改密、验证码重置、邮箱找回重置、后台建号与重置密码
    /// </remarks>
    public interface IPasswordComplexityValidator
    {
        /// <summary>
        /// 当前生效的复杂度档位（运行时读取，随配置变化）
        /// </summary>
        Task<string> GetCurrentLevelAsync();

        /// <summary>
        /// 校验密码复杂度（运行时读取档位，不满足时抛业务异常）
        /// </summary>
        /// <param name="password">待校验的明文密码</param>
        Task ValidateAsync(string? password);
    }
}
