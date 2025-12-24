namespace Common.Infrastructure.Sms
{
    /// <summary>
    /// 短信发送接口
    /// </summary>
    public interface ISmsSender
    {
        /// <summary>
        /// 短信提供商标识
        /// </summary>
        string ProviderName { get; }

        /// <summary>
        /// 发送短信
        /// </summary>
        /// <param name="context">发送上下文</param>
        /// <returns>RequestId</returns>
        Task<string> SendAsync(SmsSenderContext context);
    }
}
