using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 管理日志(显示)
    /// </summary>
    public class AuditLogsDto
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        public int Id { get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>
        public int LogType { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        [Display(Name = "用户名")]
        [StringLength(128)]
        public string? UserName { get; set; }

        /// <summary>
        /// 请求方法
        /// </summary>
        [Display(Name = "请求方法")]
        [StringLength(128)]
        public string? Method { get; set; }

        /// <summary>
        /// 请求路径
        /// </summary>
        [Display(Name = "请求路径")]
        [StringLength(512)]
        public string? Path { get; set; }

        /// <summary>
        /// 请求参数
        /// </summary>
        [Display(Name = "请求参数")]
        [StringLength(512)]
        public string? Query { get; set; }

        /// <summary>
        /// 响应状态码
        /// </summary>
        [Display(Name = "响应状态码")]
        [StringLength(128)]
        public string? StatusCode { get; set; }

        /// <summary>
        /// 客户端IP
        /// </summary>
        [Display(Name = "客户端IP")]
        [StringLength(50)]
        public string? IP { get; set; }

        /// <summary>
        /// 耗时(毫秒)
        /// </summary>
        [Display(Name = "耗时(毫秒)")]
        public long Duration { get; set; }

        /// <summary>
        /// 请求体(JSON)
        /// </summary>
        [Display(Name = "请求体")]
        public string? Body { get; set; }

        /// <summary>
        /// 异常信息
        /// </summary>
        [Display(Name = "异常信息")]
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// 记录时间
        /// </summary>
        [Display(Name = "记录时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 控制器名称
        /// </summary>
        [Display(Name = "控制器名称")]
        public string? ControllerName { get; set; }

        /// <summary>
        /// Action名称
        /// </summary>
        [Display(Name = "Action名称")]
        public string? ActionName { get; set; }

        /// <summary>
        /// 浏览器信息
        /// </summary>
        [Display(Name = "浏览器信息")]
        public string? BrowserInfo { get; set; }

        /// <summary>
        /// 操作系统信息
        /// </summary>
        [Display(Name = "操作系统信息")]
        public string? OsInfo { get; set; }

        /// <summary>
        /// 请求头信息
        /// </summary>
        [Display(Name = "请求头信息")]
        public string? RequestHeaders { get; set; }

        /// <summary>
        /// 响应体(JSON)
        /// </summary>
        [Display(Name = "响应体")]
        public string? ResponseBody { get; set; }
    }
}
