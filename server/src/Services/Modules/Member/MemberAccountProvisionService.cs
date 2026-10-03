using Contracts;
using Core.Helpers;
using Domain.Dtos.OAuth;

namespace Services.Modules.Member
{
    /// <summary>
    /// 第三方登录开户实现（会员体系）
    /// </summary>
    /// <remarks>
    /// 会员模块通过实现 <see cref="IOAuthAccountProvisioner"/> 接入开放平台登录：
    /// OAuth 侧只依赖抽象，不再直接依赖会员模块，二者可在剪裁发布时各自独立。
    /// </remarks>
    public class MemberAccountProvisionService(IMemberService memberService) : IOAuthAccountProvisioner
    {
        /// <summary>
        /// 第三方登录开户不再携带站点维度，会员统一归属默认站点
        /// </summary>
        private const int DefaultSiteId = 1;

        private readonly IMemberService _memberService = memberService;

        /// <inheritdoc />
        public async Task<int?> ProvisionAsync(OAuthProvisionContext context)
        {
            var member = await _memberService.AddAsync(new MembersEditDto
            {
                SiteId = DefaultSiteId,
                UserName = UtilConvert.GetGuidToString(),
                Password = context.OpenId?.ToLower(),
                RealName = context.NickName,
                Avatar = context.Avatar
            });
            return member?.UserId;
        }
    }
}
