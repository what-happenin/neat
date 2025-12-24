using Common.Infrastructure.Email;
using Microsoft.Extensions.DependencyInjection;

namespace API.Extensions
{
    /// <summary>
    /// 邮件服务扩展
    /// </summary>
    public static class EmailServiceExtensions
    {
        /// <summary>
        /// 注册邮件服务
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddEmailService(this IServiceCollection services)
        {
            services.AddTransient<IEmailSender, SmtpEmailSender>();
            return services;
        }
    }
}
