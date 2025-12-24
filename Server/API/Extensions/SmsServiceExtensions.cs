using Common.Infrastructure.Sms;
using Microsoft.Extensions.DependencyInjection;

namespace API.Extensions
{
    public static class SmsServiceExtensions
    {
        /// <summary>
        /// 注册短信服务
        /// </summary>
        /// <param name="services"></param>
        public static void AddSmsServices(this IServiceCollection services)
        {
            // 注册具体的短信发送实现
            services.AddSingleton<ISmsSender, AliyunSmsSender>();
            services.AddSingleton<ISmsSender, TencentSmsSender>();

            // 注册一个工厂委托，用于根据提供商名称获取服务
            services.AddSingleton<Func<string, ISmsSender>>(serviceProvider => key =>
            {
                var senders = serviceProvider.GetServices<ISmsSender>();
                return senders.FirstOrDefault(s => s.ProviderName == key) 
                       ?? throw new ArgumentException($"未找到名为 {key} 的短信服务提供商");
            });
        }
    }
}
