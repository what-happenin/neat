using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Enums.System;

namespace Domain.Dtos.Config
{
    /// <summary>
    /// 登录页配置 (SysConfig表 Type='LoginPage')
    /// <para>
    /// 背景图 / 品牌标语 / 各登录方式开关 / 图形验证码开关。
    /// 匿名展示子集由 <c>GET /api/admin/system/config/login-page-public</c> 下发，登录页未登录时读取。
    /// </para>
    /// </summary>
    public class LoginPageConfig
    {
        /// <summary>
        /// 登录页背景图（页面左侧品牌区背景，相对路径或完整 URL）
        /// </summary>
        [Display(Name = "登录页背景图")]
        [StringLength(512)]
        public string? BackgroundImage { get; set; }

        /// <summary>
        /// 左侧品牌标语（一行短句，如"高效协作，安全可靠"）
        /// </summary>
        [Display(Name = "品牌标语")]
        [StringLength(128)]
        public string? BrandSlogan { get; set; }

        /// <summary>
        /// 账号密码登录开关
        /// </summary>
        [Display(Name = "账号密码登录")]
        public bool PasswordEnabled { get; set; } = true;

        /// <summary>
        /// 手机号登录开关
        /// </summary>
        [Display(Name = "手机号登录")]
        public bool PhoneEnabled { get; set; }

        /// <summary>
        /// 第三方登录总开关（收敛登录页第三方总开关；与旧 OAuthLogin 配置映射）
        /// <para>
        /// 固定 JSON 键名 oauthEnabled：camelCase 策略会把缩写 OAuth 序列化为 oAuth（A 大写），
        /// 与前端 LoginPageSettingDto 的全小写键不一致导致读回失败。
        /// <br/>System.Text.Json 用 <see cref="JsonPropertyNameAttribute"/>、MVC 响应用 Newtonsoft 走
        /// <see cref="JsonPropertyAttribute"/>，两套都钉住键名，保证读写一致。
        /// </para>
        /// </summary>
        [JsonPropertyName("oauthEnabled")]
        [Newtonsoft.Json.JsonProperty("oauthEnabled")]
        [Display(Name = "第三方登录")]
        public bool OAuthEnabled { get; set; }

        /// <summary>
        /// 微信登录开关（承接已有 WeChatAuthHandler）
        /// </summary>
        [Display(Name = "微信登录")]
        public bool WeChatEnabled { get; set; }

        /// <summary>
        /// QQ 登录开关（承接已有 QQAuthHandler）
        /// </summary>
        [Display(Name = "QQ登录")]
        public bool QQEnabled { get; set; }

        /// <summary>
        /// GitHub 登录开关（既有平台保留）
        /// </summary>
        [Display(Name = "GitHub登录")]
        public bool GitHubEnabled { get; set; }

        /// <summary>
        /// Google 登录开关（既有平台保留）
        /// </summary>
        [Display(Name = "Google登录")]
        public bool GoogleEnabled { get; set; }

        /// <summary>
        /// 图形验证码开关（关闭后登录页不出现验证码字段；为后续滑块形态留位）
        /// </summary>
        [Display(Name = "图形验证码")]
        public bool CaptchaEnabled { get; set; } = true;

        /// <summary>
        /// 验证码形态（图形验证码 / 滑块验证码；登录页按此渲染对应形态，两种形态并存可切换）
        /// <para>
        /// 固定 JSON 键名 captchaType：与 CaptchaEnabled 解耦，CaptchaEnabled 控制"是否启用验证码"，
        /// 本字段控制"启用时用哪种形态"。默认图形验证码，与未配置时行为一致。
        /// </para>
        /// </summary>
        [JsonPropertyName("captchaType")]
        [Newtonsoft.Json.JsonProperty("captchaType")]
        [Display(Name = "验证码类型")]
        public CaptchaType CaptchaType { get; set; } = CaptchaType.Graphic;
    }
}