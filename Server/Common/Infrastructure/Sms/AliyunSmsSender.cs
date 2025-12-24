using AlibabaCloud.OpenApiClient.Models;
using AlibabaCloud.SDK.Dysmsapi20170525;
using AlibabaCloud.SDK.Dysmsapi20170525.Models;
using Common.Emums;
using System;
using System.Threading.Tasks;

namespace Common.Infrastructure.Sms
{
    /// <summary>
    /// 阿里云短信服务 https://help.aliyun.com/zh/sms/
    /// </summary>
    public class AliyunSmsSender : ISmsSender
    {
        public string ProviderName => "Aliyun";

        public async Task<string> SendAsync(SmsSenderContext context)
        {
            // 初始化客户端
            var client = new Client(new Config
            {
                AccessKeyId = context.AccessKey,
                AccessKeySecret = context.SecretKey
            });

            // 创建发送短信请求
            var request = new SendSmsRequest
            {
                PhoneNumbers = context.PhoneNumbers,
                SignName = context.SignName,
                TemplateCode = context.TemplateId,  // 根据你的模板替换相应的参数
                TemplateParam = context.TemplateParams,
                OutId = Guid.NewGuid().ToString()  // 可选的，用于保证请求的幂等性
            };

            try
            {
                // 发送短信
                var response = await client.SendSmsAsync(request);

                // 处理响应
                if (response.Body.Code == "OK")
                {
                    return response.Body.RequestId;
                }
                else
                {
                    // 这里假设 ResponseException 是可用的，或者抛出标准异常
                    throw new Exception($"短信发送失败：{response.Body.Message}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"发送短信时异常：{ex.Message}", ex);
            }
        }
    }
}
