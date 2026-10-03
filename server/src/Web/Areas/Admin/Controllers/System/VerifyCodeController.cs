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

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 验证码接口 - 图形码、短信码、邮箱码的签发与校验
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/system/verify-codes")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public partial class VerifyCodeController(IHttpContextAccessor httpContextAccessor, ISmsService smsService,
        IConfigService configService,
        IEmailSender emailSender,
        INotifyTemplateService notifyTemplateService, IUserService userService,
        ICacheService cacheService,
        IMd5HashingService md5HashingService,
        IConfiguration configuration) : ControllerBase
    {
        /// <summary>短信模板类型</summary>
        private const int SmsTemplateType = 2;

        /// <summary>邮件模板类型</summary>
        private const int EmailTemplateType = 1;

        /// <summary>验证码模板的调用标识</summary>
        private const string UserCodeTemplate = "usercode";

        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly ISmsService _smsService = smsService;
        private readonly IConfigService _configService = configService;
        private readonly ICacheService _cacheService = cacheService;
        private readonly INotifyTemplateService _notifyTemplateService = notifyTemplateService;
        private readonly IUserService _userService = userService;
        private readonly IEmailSender _emailSender = emailSender;
        private readonly IMd5HashingService _md5HashingService = md5HashingService;
        private readonly IConfiguration _configuration = configuration;

        /// <summary>
        /// 获取图形验证码（有效期 120 秒）
        /// 示例：/verifycode
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetCode()
        {
            var code = VerifyCodeHelper.RandomCode(4);
            using var stream = VerifyCodeHelper.Create(code, 80, 30);
            var key = Guid.NewGuid().ToString();
            await _cacheService.SetAsync(key, code, TimeSpan.FromSeconds(120));
            return Ok(new
            {
                Key = key,
                Data = $"data:image/png;base64,{Convert.ToBase64String(stream.ToArray())}"
            });
        }

        /// <summary>
        /// 发送手机验证码
        /// 示例：/verifycode/mobile/13800138000
        /// </summary>
        [HttpGet("mobile/{mobile}")]
        public async Task<IActionResult> GetMobileCode([FromRoute] string mobile, [FromQuery] byte check = 1)
        {
            if (!MyRegex().IsMatch(mobile))
            {
                throw new ResponseException("手机号码有误");
            }

            var client = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
            if (string.IsNullOrWhiteSpace(client))
            {
                throw new ResponseException("无法获取客户端IP");
            }

            // 同一客户端在间隔窗口内只允许请求一次
            var throttleKey = _md5HashingService.Hash32($"code:{client}");
            if (await _cacheService.GetAsync<string>(throttleKey) != null)
            {
                throw new ResponseException("请求频繁，请稍候重试");
            }

            if (check > 0 && !await _userService.ExistsAsync<ApplicationUser>(x => x.PhoneNumber == mobile))
            {
                throw new ResponseException("手机账户不存在，请重试");
            }

            var template = await RequireTemplateAsync(SmsTemplateType, "短信模板有误，请联系管理员");
            var siteConfig = await _configService.GetAsync<SiteBaseConfig>();
            var registerConfig = await LoadAccountRegisterConfigAsync();

            var code = UtilConvert.Number(registerConfig.RegCodeLength);
            var content = FillTemplate(template.Content!, siteConfig, registerConfig, code, includeMinutes: true);

            await _smsService.Send(new SmsMessageDto
            {
                PhoneNumbers = mobile,
                TemplateId = template.TemplateId,
                TemplateParam = content
            });

            await _cacheService.SetAsync(throttleKey, mobile, TimeSpan.FromMinutes(registerConfig.RegCodeCtrl));
            var codeKey = await IssueCodeAsync(mobile, code, registerConfig.RegSmsExpired);
            return Ok(new
            {
                CodeKey = codeKey
            });
        }

        /// <summary>
        /// 发送邮箱验证码
        /// 示例：/verifycode/email/test@qq.com
        /// </summary>
        [HttpGet("email/{email}")]
        public async Task<IActionResult> GetEmailCode([FromRoute] string email, [FromQuery] byte check = 1)
        {
            if (!EmailRegex().IsMatch(email))
            {
                throw new ResponseException("邮箱格式有误");
            }

            if (check > 0 && !await _userService.ExistsAsync<ApplicationUser>(x => x.Email != null && x.Email.ToLower() == email.ToLower()))
            {
                throw new ResponseException("邮箱账户不存在，请重试");
            }

            var template = await RequireTemplateAsync(EmailTemplateType, "邮箱模板有误，请联系管理员");
            var siteConfig = await _configService.GetAsync<SiteBaseConfig>();
            var emailConfig = await _configService.GetAsync<EmailConfig>();
            var emailPassword = _configuration["Email:Password"];
            if (string.IsNullOrEmpty(emailConfig.EmailSmtp) || string.IsNullOrEmpty(emailConfig.EmailFrom) || string.IsNullOrEmpty(emailPassword))
            {
                throw new ResponseException("邮箱账户未设置，请联系管理员");
            }

            var registerConfig = await LoadAccountRegisterConfigAsync();
            var code = UtilConvert.GetCheckCode(registerConfig.RegCodeLength);
            var content = FillTemplate(template.Content!, siteConfig, registerConfig, code, includeMinutes: false);

            try
            {
                await _emailSender.SendAsync(BuildEmailOptions(emailConfig, emailPassword), email, template.Title ?? "验证码", content);
            }
            catch (Exception e)
            {
                throw new ResponseException($"邮件发送失败：{e.Message}");
            }

            var codeKey = await IssueCodeAsync(email, code, registerConfig.RegSmsExpired);
            return Ok(new
            {
                CodeKey = codeKey
            });
        }

        /// <summary>
        /// 校验验证码
        /// 示例：POST /verifycode
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ValidateCode([FromBody] VerifyCode verifyCode)
        {
            var cached = await _cacheService.GetAsync<string>(verifyCode.CodeKey ?? string.Empty)
                ?? throw new ResponseException("验证码已过期，请重试");

            if (cached.ToLower() != verifyCode.CodeValue?.ToLower())
            {
                throw new ResponseException("验证码有误，请重试");
            }
            return NoContent();
        }

        /// <summary>按模板类型取出验证码通知模板</summary>
        private async Task<NotifyTemplate> RequireTemplateAsync(int templateType, string failureMessage)
        {
            var template = await _notifyTemplateService.QueryAsync<NotifyTemplate>(
                x => x.Type == templateType && x.CallIndex != null && x.CallIndex.ToLower().Equals(UserCodeTemplate));
            if (template == null || template.Content == null)
            {
                throw new ResponseException(failureMessage);
            }
            return template;
        }

        /// <summary>读出账户注册设置（注册码长度、有效期、请求间隔等）</summary>
        private async Task<AccountRegisterConfig> LoadAccountRegisterConfigAsync()
        {
            var jsonData = await _configService.QueryByTypeAsync(ConfigType.AccountRegister)
                ?? throw new ResponseException("会员设置有误，请联系管理员");
            return JsonHelper.ToJson<AccountRegisterConfig>(jsonData.JsonData)
                ?? throw new ResponseException("会员设置格式有误，请联系管理员");
        }

        /// <summary>把站点信息与注册设置填入通知模板占位符</summary>
        private static string FillTemplate(string template, SiteBaseConfig site, AccountRegisterConfig register, string code, bool includeMinutes)
        {
            var content = template
                .Replace("{webname}", site.WebName)
                .Replace("{weburl}", site.WebUrl)
                .Replace("{webtel}", site.WebTel)
                .Replace("{code}", code)
                .Replace("{valid}", register.RegSmsExpired.ToString());
            return includeMinutes ? content.Replace("{min}", register.RegSmsExpired.ToString()) : content;
        }

        /// <summary>把验证码摘要写入缓存并返回调用方使用的缓存键</summary>
        private async Task<string> IssueCodeAsync(string subject, string code, int expireMinutes)
        {
            var key = Guid.NewGuid().ToString();
            var secret = _md5HashingService.Hash32(subject + code);
            await _cacheService.SetAsync(key, secret, TimeSpan.FromMinutes(expireMinutes));
            return key;
        }

        private static EmailOptions BuildEmailOptions(EmailConfig config, string? password)
            => new()
            {
                Host = config.EmailSmtp,
                Port = config.EmailPort.GetValueOrDefault(),
                UseSsl = config.EmailSSL > 0,
                UserName = config.EmailUserName,
                Password = password,
                FromName = config.EmailNickname,
                FromAddress = config.EmailFrom
            };

        [GeneratedRegex(@"^1\d{10}$", RegexOptions.IgnoreCase, "zh-CN")]
        private static partial Regex MyRegex();

        [GeneratedRegex(@"^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,})$", RegexOptions.IgnoreCase)]
        private static partial Regex EmailRegex();
    }
}
