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
        /// </summary>
        public string? UserName { get; set; }
        /// <summary>
        /// 登录密码
        /// </summary>
        public string? Password { get; set; }
        /// <summary>
        /// 发件人显示昵称
        /// </summary>
        public string? FromName { get; set; }
        /// <summary>
        /// 发件人邮箱地址
        /// </summary>
        public string? FromAddress { get; set; }
    }
}
