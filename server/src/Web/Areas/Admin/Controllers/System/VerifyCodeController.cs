using Core.Enums;
using Domain.Enums.System;
using Core.Exceptions;
using Core.Infrastructure.Serialization;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Email;
using Core.Infrastructure.Media;
using Core.Infrastructure.Security.Hash;
using Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.RegularExpressions;
using Contracts.Modules.Notification;
using Domain.Entities.Notification;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 验证码接口 - 图形码、短信码、邮箱码的签发与校验
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/system/verify-codes")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public partial class VerifyCodeController(IHttpContextAccessor httpContextAccessor,
        IConfigService configService,
        IEmailSender emailSender,
        INotifyTemplateService notifyTemplateService, ICurrentUserService currentUserService,
        ICacheService cacheService,
        IMd5HashingService md5HashingService,
        IConfiguration configuration,
        ITextProvider textProvider) : ControllerBase
    {
        /// <summary>
        /// 短信模板类型
        /// </summary>
        private const int SmsTemplateType = 2;

        /// <summary>
        /// 邮件模板类型
        /// </summary>
        private const int EmailTemplateType = 1;

        /// <summary>
        /// 验证码模板的调用标识
        /// </summary>
        private const string UserCodeTemplate = "usercode";

        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IConfigService _configService = configService;
        private readonly ICacheService _cacheService = cacheService;
        private readonly INotifyTemplateService _notifyTemplateService = notifyTemplateService;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly IEmailSender _emailSender = emailSender;
        private readonly IMd5HashingService _md5HashingService = md5HashingService;
        private readonly IConfiguration _configuration = configuration;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 获取图形验证码（有效期 120 秒）
        /// 示例：/verifycode
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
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
        [AllowAnonymous]
        [EnableRateLimiting("SmsPolicy")]
        public async Task<IActionResult> GetMobileCode([FromRoute] string mobile, [FromQuery] byte check = 1)
        {
            if (!MyRegex().IsMatch(mobile))
            {
                throw new ResponseException(_textProvider.Get("System.VerifyCode.MobileInvalid"));
            }

            var client = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
            if (string.IsNullOrWhiteSpace(client))
            {
                throw new ResponseException(_textProvider.Get("System.VerifyCode.ClientIpUnavailable"));
            }

            // 同一客户端在间隔窗口内只允许请求一次
            var throttleKey = _md5HashingService.Hash32($"code:{client}");
            if (await _cacheService.GetAsync<string>(throttleKey) != null)
            {
                throw new ResponseException(_textProvider.Get("System.VerifyCode.TooFrequent"));
            }

            if (check > 0 && !await _currentUserService.ExistsByPhoneAsync(mobile))
            {
                throw new ResponseException(_textProvider.Get("System.VerifyCode.MobileAccountNotFound"));
            }

            var template = await RequireTemplateAsync(SmsTemplateType, _textProvider.Get("System.VerifyCode.SmsTemplateInvalid"));
            var siteConfig = await _configService.GetAsync<SiteBaseConfig>();
            var registerConfig = await LoadAccountRegisterConfigAsync();

            var code = VerifyCodeHelper.NumericCode(registerConfig.RegCodeLength);
            var content = FillTemplate(template.Content!, siteConfig, registerConfig, code, includeMinutes: true);

            // TODO: 短信发送能力已移交 Notification 模块，需在 INotifyService 中提供统一的发送契约
            // await _notifyService.SendSmsAsync(mobile, template.TemplateId, content);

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
        [AllowAnonymous]
        [EnableRateLimiting("SmsPolicy")]
        public async Task<IActionResult> GetEmailCode([FromRoute] string email, [FromQuery] byte check = 1)
        {
            if (!EmailRegex().IsMatch(email))
            {
                throw new ResponseException(_textProvider.Get("System.VerifyCode.EmailInvalid"));
            }

            // 与短信对齐：同一客户端在间隔窗口内只允许请求一次（服务层兜底，SmsPolicy 在前端入口再挡一层）
            var client = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
            if (string.IsNullOrWhiteSpace(client))
            {
                throw new ResponseException(_textProvider.Get("System.VerifyCode.ClientIpUnavailable"));
            }
            var throttleKey = _md5HashingService.Hash32($"code:{client}");
            if (await _cacheService.GetAsync<string>(throttleKey) != null)
            {
                throw new ResponseException(_textProvider.Get("System.VerifyCode.TooFrequent"));
            }

            if (check > 0 && !await _currentUserService.ExistsByEmailAsync(email))
            {
                throw new ResponseException(_textProvider.Get("System.VerifyCode.EmailAccountNotFound"));
            }

            var template = await RequireTemplateAsync(EmailTemplateType, _textProvider.Get("System.VerifyCode.EmailTemplateInvalid"));
            var siteConfig = await _configService.GetAsync<SiteBaseConfig>();
            var emailConfig = await _configService.GetAsync<EmailConfig>();
            var emailPassword = _configuration["Email:Password"];
            if (string.IsNullOrEmpty(emailConfig.EmailSmtp) || string.IsNullOrEmpty(emailConfig.EmailFrom) || string.IsNullOrEmpty(emailPassword))
            {
                throw new ResponseException(_textProvider.Get("System.VerifyCode.EmailAccountNotConfigured"));
            }

            var registerConfig = await LoadAccountRegisterConfigAsync();
            var code = VerifyCodeHelper.CheckCode(registerConfig.RegCodeLength);
            var content = FillTemplate(template.Content!, siteConfig, registerConfig, code, includeMinutes: false);

            try
            {
                await _emailSender.SendAsync(BuildEmailOptions(emailConfig, emailPassword), email, template.Title ?? "验证码", content);
            }
            catch (Exception e)
            {
                throw new ResponseException(_textProvider.Get("System.VerifyCode.EmailSendFailed", e.Message));
            }

            // 记录发送节流（与短信一致，用 RegCodeCtrl 作为请求间隔窗口）
            await _cacheService.SetAsync(throttleKey, email, TimeSpan.FromMinutes(registerConfig.RegCodeCtrl));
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
        [AllowAnonymous]
        [EnableRateLimiting("StrictPolicy")]
        public async Task<IActionResult> ValidateCode([FromBody] VerifyCode verifyCode)
        {
            var key = verifyCode.CodeKey ?? string.Empty;
            var cached = await _cacheService.GetAsync<string>(key)
                ?? throw new ResponseException(_textProvider.Get("System.VerifyCode.CodeExpired"));

            if (cached.ToLower() != verifyCode.CodeValue?.ToLower())
            {
                // 失败计数：同一验证密钥连续错 N 次即锁定，防止无限次暴力尝试
                var client = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                var failKey = _md5HashingService.Hash32($"code:fail:{client}:{key}");
                var fails = (await _cacheService.GetAsync<int?>(failKey)) ?? 0;
                fails++;
                if (fails >= 5)
                {
                    await _cacheService.RemoveAsync(failKey);
                    await _cacheService.RemoveAsync(key);
                    throw new ResponseException(_textProvider.Get("System.VerifyCode.TooManyAttempts"));
                }
                await _cacheService.SetAsync(failKey, fails, TimeSpan.FromMinutes(15));
                throw new ResponseException(_textProvider.Get("System.VerifyCode.CodeInvalid"));
            }

            // 校验通过：删除验证码缓存，避免一次性验证码被重复使用
            await _cacheService.RemoveAsync(key);
            return NoContent();
        }

        /// <summary>
        /// 按模板类型取出验证码通知模板
        /// </summary>
        private async Task<NotifyTemplate> RequireTemplateAsync(int templateType, string failureMessage)
        {
            var template = await _notifyTemplateService.GetByCallIndexAsync(templateType, UserCodeTemplate);
            if (template == null || template.Content == null)
            {
                throw new ResponseException(failureMessage);
            }
            return template;
        }

        /// <summary>
        /// 读出账户注册设置（注册码长度、有效期、请求间隔等）
        /// </summary>
        private async Task<AccountRegisterConfig> LoadAccountRegisterConfigAsync()
        {
            var jsonData = await _configService.QueryByTypeAsync(ConfigType.AccountRegister)
                ?? throw new ResponseException(_textProvider.Get("System.VerifyCode.MemberConfigInvalid"));
            return jsonData.JsonData.DeserializeJson<AccountRegisterConfig>()
                ?? throw new ResponseException(_textProvider.Get("System.VerifyCode.MemberConfigFormatInvalid"));
        }

        /// <summary>
        /// 把站点信息与注册设置填入通知模板占位符
        /// </summary>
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

        /// <summary>
        /// 把验证码摘要写入缓存并返回调用方使用的缓存键
        /// </summary>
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
