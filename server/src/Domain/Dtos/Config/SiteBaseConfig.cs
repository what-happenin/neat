using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Config
{
    /// <summary>
    /// 基础站点配置 (SysConfig表 Type='SiteBase')
    /// </summary>
    public class SiteBaseConfig
    {
        /// <summary>
        /// 主站名称
        /// </summary>
        [Display(Name = "网站名称")]
        [Required(ErrorMessage = "{0}不可为空")]
        public string? WebName { get; set; }

        /// <summary>
        /// 主站LOGO
        /// </summary>
        [Display(Name = "主站LOGO")]
        public string? WebLogo { get; set; }

        /// <summary>
        /// 主站域名
        /// </summary>
        [Display(Name = "主站域名")]
        [Required(ErrorMessage = "{0}不可为空")]
        public string WebUrl { get; set; } = "https://neatu.cn";

        /// <summary>
        /// 系统版本号
        /// </summary>
        [Display(Name = "系统版本号")]
        [Required(ErrorMessage = "{0}不可为空")]
        public string WebVersion { get; set; } = "NEAT 1.0.0";

        /// <summary>
        /// 公司名称
        /// </summary>
        public string? WebCompany { get; set; }

        /// <summary>
        /// 通讯地址
        /// </summary>
        public string? WebAddress { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string? WebTel { get; set; }

        /// <summary>
        /// 传真号码
        /// </summary>
        public string? WebFax { get; set; }

        /// <summary>
        /// 管理员邮箱
        /// </summary>
        public string? WebMail { get; set; }

        /// <summary>
        /// 网站 ICP 备案号
        /// </summary>
        public string? WebIcpRecord { get; set; }

        /// <summary>
        /// 网站公安备案号（格式：浙公网安备XXXXXXXXXXXX号）
        /// </summary>
        public string? WebGonganRecord { get; set; }

        /// <summary>
        /// 是否关闭网站
        /// </summary>
        public byte WebStatus { get; set; }

        /// <summary>
        /// 关闭原因描述
        /// </summary>
        public string? WebCloseReason { get; set; }

        /// <summary>
        /// 是否启用后台公告跑马灯
        /// </summary>
        public bool WebAnnouncementEnabled { get; set; } = true;

        /// <summary>
        /// SEO 标题（站点头部 meta title 与浏览器标签页标题）
        /// </summary>
        [Display(Name = "SEO标题")]
        [MaxLength(128, ErrorMessage = "{0}不能超过128字符")]
        public string? SeoTitle { get; set; }

        /// <summary>
        /// SEO 关键词（逗号分隔）
        /// </summary>
        [Display(Name = "SEO关键词")]
        [MaxLength(255, ErrorMessage = "{0}不能超过255字符")]
        public string? SeoKeywords { get; set; }

        /// <summary>
        /// SEO 描述（站点简介，供搜索引擎收录摘要）
        /// </summary>
        [Display(Name = "SEO描述")]
        [MaxLength(512, ErrorMessage = "{0}不能超过512字符")]
        public string? SeoDescription { get; set; }
    }
}
