using Contracts;
using Core.Exceptions;
using Domain.Dtos.OAuth;

namespace Services.OAuth
{
    /// <summary>
    /// 第三方登录账号开通的公共入口
    /// </summary>
    internal static class OAuthAccountProvision
    {
        /// <summary>
        /// 调用业务侧开户扩展点；未接入任何实现时给出明确提示
        /// </summary>
        internal static async Task<int?> ProvisionAsync(
            IOAuthAccountProvisioner? provisioner,
            int siteId,
            string? provider,
            string? openId,
            string? nickName,
            string? avatar)
        {
            if (provisioner == null)
            {
                throw new ResponseException("当前系统未接入第三方登录开户能力，请先将第三方账号绑定到已有账号");
            }

            return await provisioner.ProvisionAsync(new OAuthProvisionContext
            {
                SiteId = siteId,
                Provider = provider,
                OpenId = openId,
                NickName = nickName,
                Avatar = avatar
            });
        }
    }
}
