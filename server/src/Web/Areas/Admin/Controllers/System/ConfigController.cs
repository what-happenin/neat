using Contracts;
using Microsoft.AspNetCore.Mvc;
using Core.Constants;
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
        /// 获取短信配置
        /// </summary>
        [HttpGet("sms")]
        [PermissionAuthorize(Permissions.System.Setting.View)]
        public async Task<IActionResult> GetSms()
        {
            var config = await _configService.GetAsync<SmsConfig>();
            // 检查环境变量 (支持多种前缀，根据实际情况调整)
            config.HasSecret = !string.IsNullOrEmpty(_configuration["Sms:SecretKey"])
                            || !string.IsNullOrEmpty(_configuration["Tencent:SecretKey"])
                            || !string.IsNullOrEmpty(_configuration["Aliyun:AccessKeySecret"]);
            return Ok(config);
        }

        /// <summary>
        /// 保存短信配置
        /// </summary>
        [HttpPost("sms")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> SaveSms([FromBody] SmsConfig config)
        {
            await _configService.SaveConfigAsync(config);
            return Ok();
        }

        /// <summary>
        /// 获取存储配置
        /// </summary>
        [HttpGet("storage")]
        [PermissionAuthorize(Permissions.System.Setting.View)]
        public async Task<IActionResult> GetStorage()
        {
            var config = await _configService.GetAsync<StorageConfig>();
            // 检查环境变量
            config.HasSecret = !string.IsNullOrEmpty(_configuration["Aliyun:AccessKeySecret"])
                            || !string.IsNullOrEmpty(_configuration["Qiniu:SecretKey"]);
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
        /// 获取账户注册设置
        /// </summary>
        [HttpGet("register")]
        [PermissionAuthorize(Permissions.System.Setting.View)]
        public async Task<IActionResult> GetRegister()
        {
            var config = await _configService.GetAsync<AccountRegisterConfig>();
            return Ok(config);
        }

        /// <summary>
        /// 保存账户注册设置
        /// </summary>
        [HttpPost("register")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> SaveRegister([FromBody] AccountRegisterConfig config)
        {
            await _configService.SaveConfigAsync(config);
            return Ok();
        }
    }
}
