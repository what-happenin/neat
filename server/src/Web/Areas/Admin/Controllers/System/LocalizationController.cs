using Core.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 多语言能力下发接口：把全局开关（i18nEnabled / defaultLanguage）以公开接口形式下发前端，
    /// 供前端在启动时读取——关闭态下前端强制中文并隐藏语言切换。
    /// </summary>
    /// <remarks>
    /// [公开接口] 免鉴权：前端登录页/布局页在渲染前均需读取该开关，故不允许挂在需登录的业务接口下。
    /// </remarks>
    [Area("Admin")]
    [ApiController]
    [Route("api/admin/system/localization")]
    [ApiExplorerSettings(GroupName = "admin")]
    [AllowAnonymous]
    public class LocalizationController(IOptions<LocalizationOptions> options) : ControllerBase
    {
        private readonly LocalizationOptions _options = options.Value;

        /// <summary>
        /// 获取多语言能力开关（前端启动时读取，用于决定是否显示语言切换、是否强制中文）
        /// </summary>
        /// <returns>多语言开关 DTO</returns>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                i18nEnabled = _options.Enabled,
                defaultLanguage = _options.DefaultLanguage,
            });
        }
    }
}