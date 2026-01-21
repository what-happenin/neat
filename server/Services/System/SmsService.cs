using Core.Enums;
using Core.Helpers;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Core.Infrastructure.Sms;
using DataAccess.Database;
using Contracts;
using Domain.Dtos;
using Services;
using Domain.Dtos.Config;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Core.Options;
using Microsoft.EntityFrameworkCore;

namespace Services.System
{
    /// <summary>
    /// 手机短信接口实现
    /// [已废弃] 请使用 Notification 模块的 INotifyService 或 INotificationChannel
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 即使已废弃，仍需遵循 L0 规范
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    [Obsolete("请使用 Notification 模块的 INotifyService 进行统一发送")]
    public class SmsService(IDbContextFactory contentFactory, IConfigService configService, ICacheService cacheService, Func<string, ISmsSender> smsSenderFactory, IOptions<AliyunOptions> aliyunOptions, IOptions<TencentOptions> tencentOptions)
        : BaseService(contentFactory, cacheService), ISmsService
    {
        private readonly IConfigService _configService = configService;
        private readonly Func<string, ISmsSender> _smsSenderFactory = smsSenderFactory;
        private readonly AliyunOptions _aliyunOptions = aliyunOptions.Value;
        private readonly TencentOptions _tencentOptions = tencentOptions.Value;

        /// <summary>
        /// 发送短信
        /// </summary>
        public async Task<string> Send(SmsMessageDto modelDto, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库

            if (modelDto.PhoneNumbers == null)
            {
                throw new ResponseException($"手机号码不能为空，请检查重试");
            }
            if (modelDto.TemplateId == null || modelDto.TemplateParam == null)
            {
                throw new ResponseException($"请设置短信模板标识，请检查重试");
            }
            //查询系统配置
            var config = await _configService.GetAsync<SmsConfig>();
            
            // 从环境变量获取敏感信息 (通过 Options)
            string? secretId = null;
            string? secretKey = null;
            string? appId = null;

            if (config.SmsProvider == 1) // Aliyun
            {
                secretId = _aliyunOptions.AccessKeyId;
                secretKey = _aliyunOptions.AccessKeySecret;
            }
            else if (config.SmsProvider == 2) // Tencent
            {
                secretId = _tencentOptions.SecretId;
                secretKey = _tencentOptions.SecretKey;
                appId = _tencentOptions.AppId;
            }

            if (string.IsNullOrEmpty(secretId) || string.IsNullOrEmpty(secretKey) || string.IsNullOrEmpty(config.SmsSignTxt))
            {
                throw new ResponseException($"短信配置参数(Secret/Sign)有误，请联系管理员");
            }

            //检查短信平台
            string providerKey = config.SmsProvider switch
            {
                1 => "Aliyun",
                2 => "Tencent",
                _ => throw new ResponseException($"无法确认短信服务商，请联系管理员")
            };

            var sender = _smsSenderFactory(providerKey);

            var context = new SmsSenderContext
            {
                AccessKey = secretId,
                SecretKey = secretKey,
                AppId = appId,
                SignName = config.SmsSignTxt,
                PhoneNumbers = modelDto.PhoneNumbers,
                TemplateId = modelDto.TemplateId,
                TemplateParams = modelDto.TemplateParam
            };

            try 
            {
                return await sender.SendAsync(context);
            }
            catch (Exception ex)
            {
                throw new ResponseException(ex.Message);
            }
        }
    }
}
