using Domain.Dtos.OAuth;

namespace Contracts.Modules.OAuth
{
    /// <summary>
    /// 第三方登录账号开通扩展点
    /// </summary>
    /// <remarks>
    /// 开放平台授权只负责拿到 OpenId；"给谁开户"由业务侧决定。
    /// 系统内核不内置任何实现，业务模块（如会员体系）通过实现本接口接入；
    /// 没有任何实现时，第三方登录只支持绑定到已有账号。
    /// </remarks>
    public interface IOAuthAccountProvisioner
    {
        /// <summary>
        /// 按开放平台用户信息开通账号，返回账号对应的用户ID
        /// </summary>
        /// <param name="context">开户上下文</param>
        /// <returns>账号用户ID；返回 null 表示未开通成功</returns>
        Task<int?> ProvisionAsync(OAuthProvisionContext context);
    }
}
