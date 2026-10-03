using Core.Enums;
using Core.Helpers;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Email;
using Core.Infrastructure.Security.Hash;
using Contracts;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using Contracts.Notification;
using Domain.Entities.Notification;

namespace Web.Controllers
{
    /// <summary>
    /// 验证码接口
    /// </summary>
    [Route("[controller]")]
    [Route("api/system/verify-codes")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "system")]
    public partial class VerifyCodeController(IHttpContextAccessor httpContextAccessor, ISmsService smsService,
        IConfigService configService,
        IEmailSender emailSender,
        INotifyTemplateService notifyTemplateService, IUserService userService,
        ICacheService cacheService,
        IMd5HashingService md5HashingService,
        IConfiguration configuration) : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly ISmsService _smsService = smsService;
        private readonly IConfigService _configService = configService;
        private readonly ICacheService _cacheService = cacheService;
        private readonly INotifyTemplateService _notifyTemplateService = notifyTemplateService;
        private readonly IUserService _userService = userService;
        private readonly IEmailSender _emailSender = emailSender;
        private readonly IMd5HashingService _md5HashingService = md5HashingService;
        private readonly IConfiguration _configuration = configuration;

        #region 前台调用接口============================
        /// <summary>
        /// 获取图形验证码
        /// 示例：/verifycode
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetCode()
        {
            string code = VerifyCodeHelper.RandomCode(4);
            using var stream = VerifyCodeHelper.Create(code, 80, 30);
            var key = Guid.NewGuid().ToString();
            var value = Convert.ToBase64String(stream.ToArray());
            await _cacheService.SetAsync(key, code, TimeSpan.FromSeconds(120));
            return Ok(new
            {
                Key = key,
                Data = $"data:image/png;base64,{value}"
            });
        }

        /// <summary>
        /// 发送手机验证码
        /// 示例：/verifycode/mobile/13800138000
        /// </summary>
        [HttpGet("mobile/{mobile}")]
        public async Task<IActionResult> GetMobileCode([FromRoute] string mobile, [FromQuery] byte check = 1)
        {
            //检查手机号码
            Regex r = MyRegex(); //正则表达式实例，不区分大小写
            Match m = r.Match(mobile) ?? throw new ResponseException("手机号码有误"); //搜索匹配项
            //获取客户端IP
            var client = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
            if (string.IsNullOrWhiteSpace(client))
            {
                throw new ResponseException("无法获取客户端IP");
            }
            //检查是否过于频繁请求
            var cacheKey = _md5HashingService.Hash32($"code:{client}");
            var isCache = await _cacheService.GetAsync<string>(cacheKey);
            if (isCache != null)
            {
                throw new ResponseException("请求频繁，请稍候重试");
            }
            //检查账户是否存在
            if (check > 0 && !await _userService.ExistsAsync<ApplicationUser>(x => x.PhoneNumber == mobile))
            {
                throw new ResponseException("手机账户不存在，请重试");
            }

            //取出短信模板
            var template = await _notifyTemplateService.QueryAsync<NotifyTemplate>(x => x.Type == 2 && x.CallIndex != null && x.CallIndex.ToLower().Equals("usercode"));
            if (template == null || template.Content == null)
            {
                throw new ResponseException("短信模板有误，请联系管理员");
            }
            //取出站点和会员设置
            var siteConfig = await _configService.GetAsync<SiteBaseConfig>();
            var jsonData2 = await _configService.QueryByTypeAsync(ConfigType.AccountRegister);
            if (jsonData2 == null)
            {
                throw new ResponseException("会员设置有误，请联系管理员");
            }
            var registerConfig = JsonHelper.ToJson<AccountRegisterConfig>(jsonData2.JsonData);
            if (registerConfig == null)
            {
                throw new ResponseException("会员设置格式有误，请联系管理员");
            }
            //生成验证码
            var code = UtilConvert.Number(registerConfig.RegCodeLength);
            //替换模板变量
            var smsContent = template.Content;
            smsContent = smsContent.Replace("{webname}", siteConfig.WebName);
            smsContent = smsContent.Replace("{weburl}", siteConfig.WebUrl);
            smsContent = smsContent.Replace("{webtel}", siteConfig.WebTel);
            smsContent = smsContent.Replace("{code}", code);
            smsContent = smsContent.Replace("{valid}", registerConfig.RegSmsExpired.ToString());
            smsContent = smsContent.Replace("{min}", registerConfig.RegSmsExpired.ToString());

            //开始发送短信
            await _smsService.Send(new SmsMessageDto
            {
                PhoneNumbers = mobile,
                TemplateId = template.TemplateId,
                TemplateParam = smsContent
            });
            //写入缓存
            var key = Guid.NewGuid().ToString(); //获取缓存Key
            var secret = _md5HashingService.Hash32(mobile + code); //将key和手机号码加密放入缓存中，保证一致性
            await _cacheService.SetAsync(cacheKey, mobile, TimeSpan.FromMinutes(registerConfig.RegCodeCtrl)); //设置请求间隔限制
            await _cacheService.SetAsync(key, secret, TimeSpan.FromMinutes(registerConfig.RegSmsExpired));
            return Ok(new
            {
                CodeKey = key
            });
        }

        /// <summary>
        /// 发送邮箱验证码
        /// 示例：/verifycode/email/test@qq.com
        /// </summary>
        [HttpGet("email/{email}")]
        public async Task<IActionResult> GetEmailCode([FromRoute] string email, [FromQuery] byte check = 1)
        {
            //检查邮箱账户
            //正则表达式实例，不区分大小写
            Match m = EmailRegex().Match(email) ?? throw new ResponseException("邮箱格式有误");
            //检查账户是否存在
            if (check > 0 && !await _userService.ExistsAsync<ApplicationUser>(x => x.Email != null && x.Email.ToLower() == email.ToLower()))
            {
                throw new ResponseException("邮箱账户不存在，请重试");
            }
            //取出邮箱模板
            var template = await _notifyTemplateService.QueryAsync<NotifyTemplate>(x => x.Type == 1 && x.CallIndex != null && x.CallIndex.ToLower().Equals("usercode"));
            if (template == null || template.Content == null)
            {
                throw new ResponseException("邮箱模板有误，请联系管理员");
            }
            //取出站点和会员设置
            var siteConfig = await _configService.GetAsync<SiteBaseConfig>();
            var emailConfig = await _configService.GetAsync<EmailConfig>();
            var emailPassword = _configuration["Email:Password"];

            if (string.IsNullOrEmpty(emailConfig.EmailSmtp) || string.IsNullOrEmpty(emailConfig.EmailFrom) || string.IsNullOrEmpty(emailPassword))
            {
                throw new ResponseException("邮箱账户未设置，请联系管理员");
            }
            var jsonData2 = await _configService.QueryByTypeAsync(ConfigType.AccountRegister)
                ?? throw new ResponseException("会员设置有误，请联系管理员");
            var registerConfig = JsonHelper.ToJson<AccountRegisterConfig>(jsonData2.JsonData)
                ?? throw new ResponseException("会员设置格式有误，请联系管理员");

            //生成验证码
            var code = UtilConvert.GetCheckCode(registerConfig.RegCodeLength);
            //替换模板变量
            string content = template.Content;
            content = content.Replace("{webname}", siteConfig.WebName);
            content = content.Replace("{weburl}", siteConfig.WebUrl);
            content = content.Replace("{webtel}", siteConfig.WebTel);
            content = content.Replace("{code}", code);
            content = content.Replace("{valid}", registerConfig.RegSmsExpired.ToString());
            //发送邮件
            try
            {
                var emailOptions = new EmailOptions
                {
                    Host = emailConfig.EmailSmtp,
                    Port = emailConfig.EmailPort.GetValueOrDefault(),
                    UseSsl = emailConfig.EmailSSL > 0,
                    UserName = emailConfig.EmailUserName,
                    Password = emailPassword,
                    FromName = emailConfig.EmailNickname,
                    FromAddress = emailConfig.EmailFrom
                };
                await _emailSender.SendAsync(emailOptions, email, template.Title ?? "验证码", content);
            }
            catch (Exception e)
            {
                throw new ResponseException($"邮件发送失败：{e.Message}");
            }
            //写入缓存
            var key = Guid.NewGuid().ToString(); //获取缓存Key
            var secret = _md5HashingService.Hash32(email + code); //将邮箱+验证码加密放入缓存中，保证一致性
            await _cacheService.SetAsync(key, secret, TimeSpan.FromMinutes(registerConfig.RegSmsExpired));
            return Ok(new
            {
                CodeKey = key
            });
        }

        /// <summary>
        /// 验证普通验证码
        /// 示例：/verifycode
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ValidateCode([FromBody] VerifyCode verifyCode)
        {
            var code = await _cacheService.GetAsync<string>(verifyCode.CodeKey ?? string.Empty)
                ?? throw new ResponseException("验证码已过期，请重试");

            if (code.ToString()?.ToLower() != verifyCode.CodeValue?.ToLower())
            {
                throw new ResponseException("验证码有误，请重试");
            }
            return NoContent();
        }

        [GeneratedRegex(@"^1\d{10}$", RegexOptions.IgnoreCase, "zh-CN")]
        private static partial Regex MyRegex();

        [GeneratedRegex(@"^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,})$", RegexOptions.IgnoreCase)]
        private static partial Regex EmailRegex();
        #endregion
    }
}
