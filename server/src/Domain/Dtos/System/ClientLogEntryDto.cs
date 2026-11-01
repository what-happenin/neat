using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 前端上报日志条目（仅写 Serilog，不落库）
    /// </summary>
    /// <remarks>
    /// [P1 前端日志] 由 admin 前端统一 logger 批量上报，明文字段便于直接排障。
    /// 只写入 Serilog 文件/Seq，不落数据库，无实体映射。
    /// </remarks>
    public class ClientLogEntryDto
    {
        /// <summary>
        /// 日志级别（trace/debug/info/warn/error/fatal，小写）
        /// </summary>
        [MaxLength(16)]
        public string? Level { get; set; }

        /// <summary>
        /// 日志消息（必填，异常时会拼上错误信息）
        /// </summary>
        [StringLength(2000)]
        public string? Message { get; set; }

        /// <summary>
        /// 错误堆栈
        /// </summary>
        [StringLength(8000)]
        public string? Stack { get; set; }

        /// <summary>
        /// 来源模块/页面标识（如 route 路径、组件名）
        /// </summary>
        [StringLength(200)]
        public string? Module { get; set; }

        /// <summary>
        /// 发生位置 URL / 文档
        /// </summary>
        [StringLength(500)]
        public string? DocumentUri { get; set; }

        /// <summary>
        /// 发生行号
        /// </summary>
        public int? Line { get; set; }

        /// <summary>
        /// 发生列号
        /// </summary>
        public int? Column { get; set; }

        /// <summary>
        /// 发生时间（前端本地时间，ISO 字符串）
        /// </summary>
        public DateTime? OccurredAt { get; set; }
    }
}
