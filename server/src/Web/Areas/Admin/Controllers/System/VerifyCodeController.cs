using Core.Enums;
using Domain.Enums.System;
using Core.Exceptions;
using Core.Infrastructure.Serialization;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Email;
using Core.Infrastructure.Media;
using Core.Infrastructure.Security.Hash;
using Core.Infrastructure.Sms;
using Contracts;
using Lazy.SlideCaptcha.Core;
using Lazy.SlideCaptcha.Core.Validator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.RegularExpressions;
using Contracts.Modules.Notification;
using Domain.Entities.Notification;
using Core.Constants.System;
using Domain.Dtos.Login;
using Server.Core.Infrastructure.Localization.Abstractions;
using Newtonsoft.Json;
using Services.Modules.Auth;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 验证码接口 - 图形码、短信码、邮箱码的签发与校验
    /// </summary>
    /// <remarks>
    /// [公开接口] 整体匿名：图形/短信/邮箱验证码是登录、注册、找回密码的前置步骤，
    /// 在校验完成前用户尚未登录，故类级统一标注 AllowAnonymous（子端点不再重复标注）。
    /// </remarks>
    [Area("Admin")]
    [Route("api/admin/system/verify-codes")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    [AllowAnonymous]
    public partial class VerifyCodeController(IHttpContextAccessor httpContextAccessor,
        IConfigService configService,
        INotifyTemplateService notifyTemplateService, ICurrentUserService currentUserService,
        ICacheService cacheService,
        IMd5HashingService md5HashingService,
        IConfiguration configuration,
        ITextProvider textProvider,
        INotifyService notifyService,
        ICaptcha slideCaptcha) : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IConfigService _configService = configService;
        private readonly ICacheService _cacheService = cacheService;
        private readonly INotifyTemplateService _notifyTemplateService = notifyTemplateService;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly IMd5HashingService _md5HashingService = md5HashingService;
        private readonly IConfiguration _configuration = configuration;
        private readonly ITextProvider _textProvider = textProvider;
        private readonly INotifyService _notifyService = notifyService;
        private readonly ICaptcha _slideCaptcha = slideCaptcha;

        /// <summary>
        /// 获取图形验证码（有效期 120 秒）
        /// 示例：/verifycode
        /// </summary>
        [HttpGet]
        [EnableRateLimiting("SmsPolicy")]
        public async Task<IActionResult> GetCode()
        {
            var code = VerifyCodeHelper.RandomCode(4);
            using var stream = VerifyCodeHelper.Create(code, 120, 44);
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

            var template = await RequireTemplateAsync(VerifyCodeConstants.SmsTemplateType, _textProvider.Get("System.VerifyCode.SmsTemplateInvalid"));
            var registerConfig = await LoadAccountRegisterConfigAsync();

            var code = VerifyCodeHelper.NumericCode(registerConfig.RegCodeLength);

            // 统一短信发送契约（Notification 模块）：配置了阿里云短信（签名+模板）才真实发送；
            // 未配置时降级为"仅生成验证码"（历史上未接入短信即此行为，避免测试/开发环境断链）
            await SendSmsWithConfigOrFallbackAsync(mobile, code, registerConfig.RegSmsExpired);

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

            var template = await RequireTemplateAsync(VerifyCodeConstants.EmailTemplateType, _textProvider.Get("System.VerifyCode.EmailTemplateInvalid"));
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
                // 统一邮件发送契约（Notification 模块）；邮箱配置校验已在上方完成
                await _notifyService.SendEmailAsync(BuildEmailOptions(emailConfig, emailPassword), email, template.Title ?? "验证码", content);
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
        /// 生成滑块验证码题面（开源 LazySlideCaptcha）
        /// 示例：GET /verify-codes/slide
        /// </summary>
        /// <returns>题面 id、背景图（含凹槽）与滑块图（均为 base64 PNG）</returns>
        [HttpGet("slide")]
        [EnableRateLimiting("SmsPolicy")]
        public IActionResult GetSlideCode()
        {
            try
            {
                var data = _slideCaptcha.Generate();
                return Ok(new
                {
                    data.Id,
                    data.BackgroundImage,
                    data.SliderImage
                });
            }
            catch (Exception e)
            {
                throw new ResponseException(_textProvider.Get("System.VerifyCode.Slide.GenerateFailed", e.Message));
            }
        }

        /// <summary>
        /// 校验滑块验证码轨迹；通过后签发一次性登录令牌（120 秒，验后即删防重放）
        /// 示例：POST /verify-codes/slide/check  body: { id, ...slideTrack }
        /// </summary>
        /// <remarks>
        /// 安全口径对齐现有图形验证码：StrictPolicy 限流（20 次/分钟）+ 同客户端连续失败 5 次锁定 15 分钟。
        /// 库本身"校验即删"保证题面一次性，本接口的失败计数防"换题狂试"。
        /// </remarks>
        [HttpPost("slide/check")]
        [EnableRateLimiting("StrictPolicy")]
        public async Task<IActionResult> CheckSlideCode([FromBody] SlideCheckRequest request)
        {
            // 请求 DTO → 库运动轨迹契约（独立建模避免 Domain 依赖三方库）
            var track = new SlideTrack
            {
                BackgroundImageWidth = request.BackgroundImageWidth,
                BackgroundImageHeight = request.BackgroundImageHeight,
                SliderImageWidth = request.SliderImageWidth,
                SliderImageHeight = request.SliderImageHeight,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                Tracks = request.Tracks.Select(p => new Track { X = p.X, Y = p.Y, T = p.T }).ToList()
            };

            ValidateResult result;
            try
            {
                result = _slideCaptcha.Validate(request.Id ?? string.Empty, track);
            }
            catch (Lazy.SlideCaptcha.Core.Exceptions.SlideCaptchaException e)
            {
                // 轨迹数据异常（库内部校验兜底）：给出可读提示，避免 500 裸错
                throw new ResponseException(_textProvider.Get("System.VerifyCode.Slide.Timeout"), innerException: e);
            }

            if (result.Result != ValidateResult.ValidateResultType.Success)
            {
                // 失败计数：同客户端连续错 N 次即锁定，防止换题无限次暴力尝试
                var client = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                var failKey = _md5HashingService.Hash32($"slide:fail:{client}");
                var fails = (await _cacheService.GetAsync<int?>(failKey)) ?? 0;
                fails++;
                if (fails >= 5)
                {
                    await _cacheService.RemoveAsync(failKey);
                    throw new ResponseException(_textProvider.Get("System.VerifyCode.TooManyAttempts"));
                }
                await _cacheService.SetAsync(failKey, fails, TimeSpan.FromMinutes(15));

                throw new ResponseException(result.Result == ValidateResult.ValidateResultType.Timeout
                    ? _textProvider.Get("System.VerifyCode.Slide.Timeout")
                    : _textProvider.Get("System.VerifyCode.Slide.CheckFailed"));
            }

            // 校验通过：清失败计数，签发一次性令牌（登录时放入 CodeKey 提交，服务层按「登录设置」形态校验）
            var passClient = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            await _cacheService.RemoveAsync(_md5HashingService.Hash32($"slide:fail:{passClient}"));
            var token = Guid.NewGuid().ToString("N");
            var passKey = $"{CaptchaValidatorService.SlidePassKeyPrefix}{token}";
            await _cacheService.SetAsync(passKey, token, CaptchaValidatorService.SlidePassExpiry);
            return Ok(new
            {
                Token = token
            });
        }

        /// <summary>
        /// 按模板类型取出验证码通知模板
        /// </summary>
        private async Task<NotifyTemplate> RequireTemplateAsync(int templateType, string failureMessage)
        {
            var template = await _notifyTemplateService.GetByCallIndexAsync(templateType, VerifyCodeConstants.UserCodeTemplate);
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

        /// <summary>
        /// 走统一短信发送契约：阿里云短信配置齐全（全局 AK + 签名 + 模板）才真实发送；
        /// 任一缺失则跳过发送（仅生成验证码落缓存），保持历史上"未接入短信"的兜底行为。
        /// </summary>
        private async Task SendSmsWithConfigOrFallbackAsync(string mobile, string code, int expireMinutes)
        {
            var accessKeyId = _configuration["Aliyun:AccessKeyId"];
            var accessKeySecret = _configuration["Aliyun:AccessKeySecret"];
            var signName = _configuration["Aliyun:Sms:SignName"];
            var templateCode = _configuration["Aliyun:Sms:TemplateCode"];

            // 配置不齐：不冒然发送，降级为仅生成验证码（与历史行为一致，开发/测试环境不依赖真实短信）
            if (string.IsNullOrWhiteSpace(accessKeyId)
                || string.IsNullOrWhiteSpace(accessKeySecret)
                || string.IsNullOrWhiteSpace(signName)
                || string.IsNullOrWhiteSpace(templateCode))
            {
                return;
            }

            var context = new SmsSenderContext
            {
                ProviderName = "Aliyun",
                AccessKey = accessKeyId,
                SecretKey = accessKeySecret,
                SignName = signName,
                TemplateId = templateCode,
                PhoneNumbers = mobile,
                // 模板参数：验证码 + 有效期（分钟）；由阿里云短信模板按此渲染
                TemplateParams = JsonConvert.SerializeObject(new { code, min = expireMinutes })
            };

            await _notifyService.SendSmsAsync(context);
        }

        [GeneratedRegex(@"^1\d{10}$", RegexOptions.IgnoreCase, "zh-CN")]
        private static partial Regex MyRegex();

        [GeneratedRegex(@"^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,})$", RegexOptions.IgnoreCase)]
        private static partial Regex EmailRegex();
    }
}
