using System.ComponentModel;

namespace Domain.Enums.System
{
    /// <summary>
    /// 验证码形态（登录页按此渲染对应验证码；由「登录设置」切换，图形 / 滑块并存）
    /// </summary>
    public enum CaptchaType
    {
        /// <summary>
        /// 图形验证码（4 位字符 + 干扰线，默认形态）
        /// </summary>
        [Description("图形验证码")]
        Graphic = 0,

        /// <summary>
        /// 滑块行为验证码（拖动拼图，开源 LazySlideCaptcha）
        /// </summary>
        [Description("滑块验证码")]
        Slider = 1
    }
}