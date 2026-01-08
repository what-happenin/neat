using AlibabaCloud.OpenApiClient.Models;
using AlibabaCloud.SDK.Dypnsapi20170525.Models;
using AlibabaCloud.SDK.Dysmsapi20170525;
using AlibabaCloud.SDK.Dysmsapi20170525.Models;
using Common.Enums;
using System;
using System.Threading.Tasks;

// [重要提示]
// 如果您是个人开发者，推荐使用阿里云[号码认证服务-短信认证] (Dypns)，因为它提供赠送签名，无需企业资质。
// 要使用 Dypns，请执行以下步骤：
// 1. 在 Common 项目安装 NuGet 包: Install-Package AlibabaCloud.SDK.Dypnsapi20170525
// 2. 将下方的 SendAsync 方法替换为 Dypns 的实现 (参见代码底部的注释示例)

namespace Common.Infrastructure.Sms
{
    /// <summary>
    /// 阿里云短信发送服务
    /// <para>目前默认实现为标准短信服务 (Dysmsapi)。如需切换到号码认证服务 (Dypnsapi)，请参考文件底部注释。</para>
    /// </summary>
    public class AliyunSmsSender : ISmsSender
    {
        public string ProviderName => "Aliyun";

        // public async Task<string> SendAsync(SmsSenderContext context)
        // {
        //     // =================================================================================
        //     // 当前模式: 标准短信服务 (Dysmsapi)
        //     // 适用场景: 企业用户，拥有已备案的签名
        //     // =================================================================================
            
        //     // 初始化客户端
        //     var client = new Client(new Config
        //     {
        //         AccessKeyId = context.AccessKey,
        //         AccessKeySecret = context.SecretKey,
        //         Endpoint = "dysmsapi.aliyuncs.com"
        //     });

        //     // 创建发送短信请求
        //     var request = new SendSmsRequest
        //     {
        //         PhoneNumbers = context.PhoneNumbers,
        //         SignName = context.SignName,
        //         TemplateCode = context.TemplateId,  // 根据你的模板替换相应的参数
        //         TemplateParam = context.TemplateParams,
        //         OutId = Guid.NewGuid().ToString()  // 可选的，用于保证请求的幂等性
        //     };

        //     try
        //     {
        //         // 发送短信
        //         var response = await client.SendSmsAsync(request);

        //         // 处理响应
        //         if (response.Body.Code == "OK")
        //         {
        //             return response.Body.RequestId;
        //         }
        //         else
        //         {
        //             throw new Exception($"短信发送失败 (Dysms): {response.Body.Code} - {response.Body.Message}");
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new Exception($"发送短信异常: {ex.Message}", ex);
        //     }
        // }

        public async Task<string> SendAsync(SmsSenderContext context)
        {
            var client = new AlibabaCloud.SDK.Dypnsapi20170525.Client(new Config
            {
                AccessKeyId = context.AccessKey,
                AccessKeySecret = context.SecretKey,
                Endpoint = "dypnsapi.aliyuncs.com" // 注意 Endpoint 不同
            });

            var request = new SendSmsVerifyCodeRequest
            {
                PhoneNumber = context.PhoneNumbers, // 注意字段名是 PhoneNumber (单数)
                SignName = context.SignName,        // 使用赠送签名，如 "速通互联"
                TemplateCode = context.TemplateId,
                TemplateParam = context.TemplateParams, // 建议传 {"code":"123456","min":"5"} 由我们自己生成验证码，无需调用 Check 接口 有效期如果不传递默认 300秒
                SchemeName = context.SchemeName,    // 方案名称，可留空
                OutId = Guid.NewGuid().ToString()
            };

            try
            {
                var response = await client.SendSmsVerifyCodeAsync(request);
                if (response.Body.Code == "OK")
                {
                    return response.Body.RequestId;
                }
                else
                {
                    throw new Exception($"短信发送失败 (Dypns): {response.Body.Code} - {response.Body.Message}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"发送短信异常: {ex.Message}", ex);
            }
        }
    }
}

/*
// =================================================================================
// [备用代码] 号码认证服务 (Dypnsapi) 实现示例
// 适用场景: 个人开发者，使用阿里云赠送的签名 (如"速通互联")
// =================================================================================
// 1. 引入命名空间:
// using AlibabaCloud.SDK.Dypnsapi20170525;
// using AlibabaCloud.SDK.Dypnsapi20170525.Models;
//
// 2. 替换 SendAsync 实现:
//
// public async Task<string> SendAsync(SmsSenderContext context)
// {
//     var client = new AlibabaCloud.SDK.Dypnsapi20170525.Client(new Config
//     {
//         AccessKeyId = context.AccessKey,
//         AccessKeySecret = context.SecretKey,
//         Endpoint = "dypnsapi.aliyuncs.com" // 注意 Endpoint 不同
//     });
//
//     var request = new SendSmsVerifyCodeRequest
//     {
//         PhoneNumber = context.PhoneNumbers, // 注意字段名是 PhoneNumber (单数)
//         SignName = context.SignName,        // 使用赠送签名，如 "速通互联"
//         TemplateCode = context.TemplateId,
//         TemplateParam = context.TemplateParams, // 建议传 {"code":"123456"} 由我们自己生成验证码，无需调用 Check 接口
//         SchemeName = context.SchemeName,    // 方案名称，可留空
//         OutId = Guid.NewGuid().ToString()
//     };
//
//     try
//     {
//         var response = await client.SendSmsVerifyCodeAsync(request);
//         if (response.Body.Code == "OK")
//         {
//             return response.Body.RequestId;
//         }
//         else
//         {
//             throw new Exception($"短信发送失败 (Dypns): {response.Body.Code} - {response.Body.Message}");
//         }
//     }
//     catch (Exception ex)
//     {
//         throw new Exception($"发送短信异常: {ex.Message}", ex);
//     }
// }
*/
