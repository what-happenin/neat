using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Login
{
    /// <summary>
    /// 滑块验证码校验请求（与 LazySlideCaptcha 的 SlideTrack 契约对齐，独立建模避免 Domain 层依赖三方库）
    /// </summary>
    public class SlideCheckRequest
    {
        /// <summary>
        /// 题面 id（生成滑块题时返回）
        /// </summary>
        [Display(Name = "题面id")]
        [Required(ErrorMessage = "{0}不能为空")]
        public string? Id { get; set; }

        /// <summary>
        /// 背景图片显示宽度（前端渲染后的实际宽度，可能经过缩放）
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "{0}异常")]
        public int BackgroundImageWidth { get; set; }

        /// <summary>
        /// 背景图片显示高度
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "{0}异常")]
        public int BackgroundImageHeight { get; set; }

        /// <summary>
        /// 滑块图片显示宽度
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "{0}异常")]
        public int SliderImageWidth { get; set; }

        /// <summary>
        /// 滑块图片显示高度
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "{0}异常")]
        public int SliderImageHeight { get; set; }

        /// <summary>
        /// 滑动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 滑动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 拖动轨迹点（x / y / 相对开始时间的毫秒数 t）
        /// </summary>
        [Required(ErrorMessage = "{0}不能为空")]
        [MinLength(1, ErrorMessage = "{0}不能为空")]
        public List<SlideTrackPoint> Tracks { get; set; } = [];
    }

    /// <summary>
    /// 滑块拖动轨迹点
    /// </summary>
    public class SlideTrackPoint
    {
        /// <summary>
        /// 相对起点的横向位移（像素）
        /// </summary>
        public int X { get; set; }

        /// <summary>
        /// 相对起点的纵向位移（像素）
        /// </summary>
        public int Y { get; set; }

        /// <summary>
        /// 从开始到该点的毫秒数
        /// </summary>
        public int T { get; set; }
    }
}