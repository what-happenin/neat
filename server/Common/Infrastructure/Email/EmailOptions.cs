namespace Common.Infrastructure.Email
{
    /// <summary>
    /// 邮件发送配置选项
    /// </summary>
    public class EmailOptions
    {
        /// <summary>
        /// SMTP服务器地址
        /// </summary>
        public string? Host { get; set; }
        /// <summary>
        /// SMTP端口
        /// </summary>
        public int Port { get; set; }
        /// <summary>
        /// 是否使用SSL
        /// </summary>
        public bool UseSsl { get; set; }
        /// <summary>
        /// 登录用户名
        /// <para>SMTP 认证账号。对于阿里云邮件推送，此处填写控制台创建的[发信地址] (例如: hongjy@email-aliyun.hongjy.cn)</para>
        /// </summary>
        public string? UserName { get; set; }
        /// <summary>
        /// 登录密码
        /// <para>SMTP 服务密码 (需在阿里云控制台单独设置，非阿里云登录密码)</para>
        /// </summary>
        public string? Password { get; set; }
        /// <summary>
        /// 发件人显示昵称
        /// <para>邮件中显示的发送者名称 (例如: 简序)</para>
        /// </summary>
        public string? FromName { get; set; }
        /// <summary>
        /// 发件人邮箱地址
        /// <para>实际发出邮件的地址。**注意：** 必须使用阿里云验证通过的域名邮箱，不可随意填写个人邮箱，否则会被服务器拒绝。</para>
        /// </summary>
        public string? FromAddress { get; set; }
    }
}
