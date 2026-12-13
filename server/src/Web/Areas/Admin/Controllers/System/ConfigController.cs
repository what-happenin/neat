using Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Core.Constants;
using Core.Exceptions;
using Domain.Dtos.Config;
using Web.Filters;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 系统参数配置 (重构版)
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/system/config")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class ConfigController(IConfigService configService, IConfiguration configuration) : ControllerBase
    {
        private readonly IConfigService _configService = configService;
        private readonly IConfiguration _configuration = configuration;

        /// <summary>
        /// 备案信息公开接口（免鉴权）：供登录页等未登录页面展示 ICP / 公安备案号。
        /// </summary>
        /// <remarks>
        /// [公开接口] 只返回备案展示必需字段，避免把可编辑的整份 SiteBase 配置暴露给匿名访问；
        /// 链接目标（工信部 / 公安平台）由前端固定拼接，不随配置下发。
        /// </remarks>
        [HttpGet("footprint")]
        [AllowAnonymous]
        public async Task<IActionResult> GetFootprint()
        {
            var config = await _configService.GetAsync<SiteBaseConfig>();
            return Ok(new
            {
                icpRecord = config.WebIcpRecord,
                gonganRecord = config.WebGonganRecord,
                company = config.WebCompany,
            });
        }

        /// <summary>
        /// 获取基础站点配置
        /// </summary>
        [HttpGet("site-base")]
        [PermissionAuthorize(Permissions.System.Setting.View)]
        public async Task<IActionResult> GetSiteBase()
        {
            var config = await _configService.GetAsync<SiteBaseConfig>();
            return Ok(config);
        }

        /// <summary>
        /// 保存基础站点配置
        /// </summary>
        [HttpPost("site-base")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> SaveSiteBase([FromBody] SiteBaseConfig config)
        {
            await _configService.SaveConfigAsync(config);
            return Ok();
        }

        /// <summary>
        /// 获取邮件配置
        /// </summary>
        [HttpGet("email")]
        [PermissionAuthorize(Permissions.System.Setting.View)]
        public async Task<IActionResult> GetEmail()
        {
            var config = await _configService.GetAsync<EmailConfig>();
            // 检查环境变量中是否存在密码
            config.HasPassword = !string.IsNullOrEmpty(_configuration["Email:Password"]);
            return Ok(config);
        }

        /// <summary>
        /// 保存邮件配置
        /// </summary>
        [HttpPost("email")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> SaveEmail([FromBody] EmailConfig config)
        {
            await _configService.SaveConfigAsync(config);
            return Ok();
        }

        /// <summary>
        /// 获取存储配置（上传规则：目录/类型/大小/缩略图/水印）
        /// </summary>
        /// <remarks>
        /// 存储介质（本地/OSS）与 OSS Bucket/域名由服务器静态配置（FileServer + Aliyun:Oss）决定，不在此接口返回。
        /// </remarks>
        [HttpGet("storage")]
        [PermissionAuthorize(Permissions.System.Setting.View)]
        public async Task<IActionResult> GetStorage()
        {
            var config = await _configService.GetAsync<StorageConfig>();
            return Ok(config);
        }

        /// <summary>
        /// 保存存储配置
        /// </summary>
        [HttpPost("storage")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> SaveStorage([FromBody] StorageConfig config)
        {
            await _configService.SaveConfigAsync(config);
            return Ok();
        }

        /// <summary>
        /// 获取账号设置（注册设置 + 安全策略聚合，供「系统设置-账号设置」Tab 单接口读取）
        /// </summary>
        [HttpGet("account")]
        [PermissionAuthorize(Permissions.System.Setting.View)]
        public async Task<IActionResult> GetAccount()
        {
            // 注意：不直接 GetAsync<AccountSettingConfigDto>（会按类名查 Type="AccountSetting" 行），
            // 而是读取既有两条配置行（AccountRegister / SecurityPolicy）组装返回，与既有存储兼容。
            var config = new AccountSettingConfigDto
            {
                Register = await _configService.GetAsync<AccountRegisterConfig>(),
                SecurityPolicy = await _configService.GetAsync<SecurityPolicyConfig>(),
            };
            return Ok(config);
        }

        /// <summary>
        /// 保存账号设置（注册设置 + 安全策略聚合，分别落库，与既有双行存储兼容）
        /// </summary>
        [HttpPost("account")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> SaveAccount([FromBody] AccountSettingConfigDto config)
        {
            await _configService.SaveConfigAsync(config.Register ?? new AccountRegisterConfig());
            await _configService.SaveConfigAsync(config.SecurityPolicy ?? new SecurityPolicyConfig());
            return Ok();
        }

        /// <summary>
        /// 获取 AI 配置（默认模型 + 可选模型白名单；密钥仍在服务器静态配置）
        /// </summary>
        [HttpGet("ai")]
        [PermissionAuthorize(Permissions.System.Setting.View)]
        public async Task<IActionResult> GetAi()
        {
            var config = await _configService.GetAsync<AiConfig>();
            return Ok(config);
        }

        /// <summary>
        /// 保存 AI 配置
        /// </summary>
        [HttpPost("ai")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> SaveAi([FromBody] AiConfig config)
        {
            await _configService.SaveConfigAsync(config);
            return Ok();
        }

        /// <summary>
        /// 获取登录页配置（背景图 / 标语 / 登录方式开关 / 验证码开关）
        /// </summary>
        [HttpGet("login-page")]
        [PermissionAuthorize(Permissions.System.Setting.View)]
        public async Task<IActionResult> GetLoginPage()
        {
            var config = await _configService.GetAsync<LoginPageConfig>();
            return Ok(config);
        }

        /// <summary>
        /// 保存登录页配置
        /// </summary>
        /// <remarks>
        /// login-page 为登录页面配置唯一事实源；第三方总开关由 <c>OAuthController</c> 统一读取，
        /// 保存时不再单独写旧 OAuthLogin 行（读取侧做兼容回退）。
        /// </remarks>
        [HttpPost("login-page")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> SaveLoginPage([FromBody] LoginPageConfig config)
        {
            await _configService.SaveConfigAsync(config);
            return Ok();
        }

        /// <summary>
        /// 登录页公开配置（免鉴权）：仅返回登录页展示必需字段（背景图 / 标语 / 各登录方式开关）。
        /// </summary>
        /// <remarks>
        /// [公开接口] 与 footprint 同理，只下发展示用字段，避免把整份可编辑配置暴露给匿名访问；
        /// 安全策略（防爆破、短信真实发送 TODO 等）不在此接口承接。
        /// </remarks>
        [HttpGet("login-page-public")]
        [AllowAnonymous]
        public async Task<IActionResult> GetLoginPagePublic()
        {
            var config = await _configService.GetAsync<LoginPageConfig>();
            return Ok(new
            {
                backgroundImage = config.BackgroundImage,
                brandSlogan = config.BrandSlogan,
                passwordEnabled = config.PasswordEnabled,
                phoneEnabled = config.PhoneEnabled,
                oauthEnabled = config.OAuthEnabled,
                weChatEnabled = config.WeChatEnabled,
                qqEnabled = config.QQEnabled,
                gitHubEnabled = config.GitHubEnabled,
                googleEnabled = config.GoogleEnabled,
                captchaEnabled = config.CaptchaEnabled,
            });
        }
    }
}
