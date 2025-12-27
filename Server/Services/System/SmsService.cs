using Common.Emums;
using Common.Helpers;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Common.Infrastructure.Sms;
using DBFactory.Database;
using IServices;
using Model.ViewModels;
using Services;

namespace Services.System
{
    /// <summary>
    /// 手机短信接口实现
    /// </summary>
    public class SmsService(IDbContextFactory contentFactory, IConfigService configService, ICacheService cacheService, Func<string, ISmsSender> smsSenderFactory)
        : BaseService(contentFactory, cacheService), ISmsService
    {
        private readonly IConfigService _configService = configService;
        private readonly Func<string, ISmsSender> _smsSenderFactory = smsSenderFactory;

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
            var configModel = await _configService.QueryByTypeAsync(ConfigType.SysConfig);
            if (configModel == null)
            {
                throw new ResponseException($"获取系统参数有误，请联系管理员");
            }
            var config = JsonHelper.ToJson<SysConfigDto>(configModel.JsonData);
            if (config == null)
            {
                throw new ResponseException($"系统参数格式有误，请联系管理员");
            }
            if (string.IsNullOrEmpty(config.SmsSecretId) || string.IsNullOrEmpty(config.SmsSecretKey) || string.IsNullOrEmpty(config.SmsSignTxt))
            {
                throw new ResponseException($"短信配置参数有误，请联系管理员");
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
                AccessKey = config.SmsSecretId,
                SecretKey = config.SmsSecretKey,
                AppId = config.SmsAppId,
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
