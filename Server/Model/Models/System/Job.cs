using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Model.Abstractions.Entities;
using Model.Models.System.Enums;

namespace Model.Models.System
{
    /// <summary>
    /// 通用任务表（统一任务域）
    /// </summary>
    [Comment("通用任务表")] 
    [Index(nameof(JobCategory), Name = "IX_Job_JobCategory")]
    public class Job : FullAuditableEntity
    {
        [Required]
        [MaxLength(32)]
        [Comment("任务类别（如：QO）")] 
        public string JobCategory { get; set; } = string.Empty;

        [Comment("任务状态（Pending:待处理；Running:进行中；Succeeded:全部成功；Failed:全部失败；PartiallySucceeded:部分成功；Canceled:已取消）")] 
        public JobStatus Status { get; set; } = JobStatus.Pending;

        [Comment("总项数")] 
        public int Total { get; set; } = 0;

        [Comment("成功项数")] 
        public int Succeeded { get; set; } = 0;

        [Comment("失败项数")] 
        public int Failed { get; set; } = 0;

        [Comment("进度百分比 0-100")] 
        public int Progress { get; set; } = 0;

        [Comment("开始时间")] 
        public DateTime? StartedAt { get; set; }

        [Comment("完成时间")] 
        public DateTime? FinishedAt { get; set; }

        [Comment("任务元数据（JSON）")] 
        public string? MetaJson { get; set; }
    }
}

