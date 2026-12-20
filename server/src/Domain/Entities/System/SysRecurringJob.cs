using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 周期任务配置（定时任务管理，表名 SysRecurringJob）
    /// </summary>
    /// <remarks>
    /// 1. JobId 为唯一键（与 <see cref="Core.Infrastructure.BackgroundJobs.JobIds"/> 常量对应，
    ///    注册器按此分发到具体 Job 类型）；Hangfire 原生表（HangFire.*）不受本实体影响。
    /// 2. 本表是周期任务配置的「唯一事实源」：启动时 DB 优先、appsettings 仅首次种子导入兜底；
    ///    删除 DB 记录后重启不会复活。
    /// 3. 富字段（Tag/描述/超时/重试/参数）落库存取用于展示与编辑；
    ///    超时/重试暂不做强调度语义（保持 Hangfire 默认），预留字段。
    /// </remarks>
    [Comment("周期任务配置")]
    public class SysRecurringJob : AuditableEntity<int>
    {
        /// <summary>
        /// 任务唯一标识（JobId，唯一键，如 system:cleanup-logs）
        /// </summary>
        [Display(Name = "任务ID")]
        [Comment("任务唯一标识（JobId）")]
        [Required]
        [MaxLength(120)]
        public string JobId { get; set; } = string.Empty;

        /// <summary>
        /// 任务显示名（中文，如 清理系统日志）
        /// </summary>
        [Display(Name = "任务名称")]
        [Comment("任务显示名")]
        [MaxLength(120)]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 任务描述
        /// </summary>
        [Display(Name = "描述")]
        [Comment("任务描述")]
        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        [Comment("备注")]
        [MaxLength(500)]
        public string? Remark { get; set; }

        /// <summary>
        /// 分组标签（如 系统维护/认证清理；缺失时前端回退取 JobId 前缀）
        /// </summary>
        [Display(Name = "分组标签")]
        [Comment("分组标签")]
        [MaxLength(50)]
        public string? Tag { get; set; }

        /// <summary>
        /// Cron 表达式（5 段式，如 0 2 * * * 表示每天 02:00）
        /// </summary>
        [Display(Name = "Cron")]
        [Comment("Cron 表达式")]
        [Required]
        [MaxLength(64)]
        public string Cron { get; set; } = string.Empty;

        /// <summary>
        /// 是否启用（false 时启动会从调度器移除该任务）
        /// </summary>
        [Display(Name = "启用")]
        [Comment("是否启用")]
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// 执行超时（秒，预留字段，暂不做强调度语义）
        /// </summary>
        [Display(Name = "超时(秒)")]
        [Comment("执行超时（秒，预留）")]
        public int TimeoutSeconds { get; set; } = 600;

        /// <summary>
        /// 失败最大重试次数（预留字段，暂不做强调度语义）
        /// </summary>
        [Display(Name = "重试次数")]
        [Comment("失败最大重试次数（预留）")]
        public int MaxRetry { get; set; } = 3;

        /// <summary>
        /// 任务参数（JSON 字符串，如 {"RetentionDays":"90"}；仅存取展示，Job 执行仍读原配置或默认值）
        /// </summary>
        [Display(Name = "任务参数")]
        [Comment("任务参数（JSON）")]
        [Column(TypeName = "nvarchar(max)")]
        public string? ArgsJson { get; set; }

        /// <summary>
        /// 排序号（列表展示顺序，小在前）
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序号")]
        public int SortOrder { get; set; } = 0;
    }
}