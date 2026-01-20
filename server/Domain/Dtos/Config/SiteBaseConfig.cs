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
        public string WebUrl { get; set; } = "https://demo.dataorg.com";

        /// <summary>
        /// 系统版本号
        /// </summary>
        [Display(Name = "系统版本号")]
        [Required(ErrorMessage = "{0}不可为空")]
        public string WebVersion { get; set; } = "DataOrg 0.0.1";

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
        /// 网站备案号
        /// </summary>
        public string? WebCrod { get; set; }

        /// <summary>
        /// 是否关闭网站
        /// </summary>
        public byte WebStatus { get; set; } = 0;

        /// <summary>
        /// 关闭原因描述
        /// </summary>
        public string? WebCloseReason { get; set; }
    }
}
