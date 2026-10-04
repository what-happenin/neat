using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 审计日志
    /// </summary>
    [Comment("审计日志")]
    [Index(nameof(CreatedTime))]
    [Index(nameof(ControllerName))]
    [Index(nameof(ActionName))]
    [Index(nameof(Method))]
    [Index(nameof(LogType))]
    public class AuditLogs : AuditableEntity
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public new int Id { get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>
        [Display(Name = "日志类型")]
        [Comment("日志类型")]
        public AuditLogType LogType { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        [Display(Name = "用户名")]
        [Comment("用户名")]
        [StringLength(128)]
        public string? UserName { get; set; }

        /// <summary>
        /// 控制器名称
        /// </summary>
        [Display(Name = "控制器名称")]
        [StringLength(128)]
        [Comment("控制器名称")]
        public string? ControllerName { get; set; }

        /// <summary>
        /// Action名称
        /// </summary>
        [Display(Name = "Action名称")]
        [StringLength(128)]
        [Comment("Action名称")]
        public string? ActionName { get; set; }

        /// <summary>
        /// 请求方法
        /// </summary>
        [Display(Name = "请求方法")]
        [StringLength(128)]
        [Comment("请求方法(GET/POST/PUT/DELETE)")]
        public string? Method { get; set; }

        /// <summary>
        /// 请求路径
        /// </summary>
        [Display(Name = "请求路径")]
        [StringLength(512)]
        [Comment("请求路径")]
        public string? Path { get; set; }

        /// <summary>
        /// 请求参数
        /// </summary>
        [Display(Name = "请求参数")]
        [StringLength(512)]
        [Comment("请求URL参数")]
        public string? Query { get; set; }

        /// <summary>
        /// 响应状态码
        /// </summary>
        [Display(Name = "响应状态码")]
        [StringLength(128)]
        [Comment("响应状态码")]
        public string? StatusCode { get; set; }

        /// <summary>
        /// 客户端IP
        /// </summary>
        [Display(Name = "客户端IP")]
        [StringLength(50)]
        [Comment("客户端IP")]
        public string? IP { get; set; }

        /// <summary>
        /// 耗时(毫秒)
        /// </summary>
        [Display(Name = "耗时(毫秒)")]
        [Comment("耗时(毫秒)")]
        public long Duration { get; set; }

        /// <summary>
        /// 浏览器信息
        /// </summary>
        [Display(Name = "浏览器信息")]
        [StringLength(256)]
        [Comment("浏览器信息")]
        public string? BrowserInfo { get; set; }

        /// <summary>
        /// 操作系统信息
        /// </summary>
        [Display(Name = "操作系统信息")]
        [StringLength(256)]
        [Comment("操作系统信息")]
        public string? OsInfo { get; set; }

        /// <summary>
        /// 请求头信息
        /// </summary>
        [Display(Name = "请求头信息")]
        [Column(TypeName = "nvarchar(max)")]
        [Comment("请求头信息")]
        public string? RequestHeaders { get; set; }

        /// <summary>
        /// 请求体(JSON)
        /// </summary>
        [Display(Name = "请求体")]
        [Column(TypeName = "nvarchar(max)")]
        [Comment("请求体(JSON)")]
        public string? Body { get; set; }

        /// <summary>
        /// 响应体(JSON)
        /// </summary>
        [Display(Name = "响应体")]
        [Column(TypeName = "nvarchar(max)")]
        [Comment("响应体(JSON)")]
        public string? ResponseBody { get; set; }

        /// <summary>
        /// 异常信息
        /// </summary>
        [Display(Name = "异常信息")]
        [Column(TypeName = "nvarchar(max)")]
        [Comment("异常信息")]
        public string? ErrorMessage { get; set; }
    }
}
