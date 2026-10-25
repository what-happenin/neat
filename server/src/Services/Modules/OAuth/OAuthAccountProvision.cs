using Contracts;
using Core.Exceptions;
using Domain.Dtos.OAuth;

namespace Services.Modules.OAuth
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
            string? provider,
            string? openId,
            string? nickName,
            string? avatar,
            ITextProvider textProvider)
        {
            if (provisioner == null)
            {
                throw new ResponseException(textProvider.Get("OAuth.Provision.NotProvisioned"));
            }

            return await provisioner.ProvisionAsync(new OAuthProvisionContext
            {
                Provider = provider,
                OpenId = openId,
                NickName = nickName,
                Avatar = avatar
            });
        }
    }
}
