using Domain.Abstractions.Dtos;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 管理日志查询参数
    /// </summary>
    public class AuditLogParameter : BaseParameter
    {
        public int? LogType { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 状态 (Success/Fail)
        /// </summary>
        public string? LogStatus { get; set; }

        /// <summary>
        /// 响应状态码
        /// </summary>
        public string? StatusCode { get; set; }

        /// <summary>
        /// 控制器名称
        /// </summary>
        public string? ControllerName { get; set; }

        /// <summary>
        /// 客户端IP
        /// </summary>
        public string? IP { get; set; }

        /// <summary>
        /// 请求方法
        /// </summary>
        public string? Method { get; set; }

        /// <summary>
        /// 浏览器信息
        /// </summary>
        public string? BrowserInfo { get; set; }
    }
}
