namespace Domain.Dtos.OAuth
{
    /// <summary>
    /// 第三方登录账号开通上下文 - 开放平台登录成功后交给业务侧开户所需的最小信息
    /// </summary>
    public class OAuthProvisionContext
    {
        /// <summary>
        /// 所属站点ID
        /// </summary>
        public int SiteId { get; set; }

        /// <summary>
        /// 平台标识
        /// qq|wechat
        /// </summary>
        public string? Provider { get; set; }

        /// <summary>
        /// 开放平台用户OpenId
        /// </summary>
        public string? OpenId { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string? NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string? Avatar { get; set; }
    }
}
