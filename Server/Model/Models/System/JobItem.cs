using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Model.Abstractions.Entities;
using Model.Models.System.Enums;

namespace Model.Models.System
{
    /// <summary>
    /// 通用任务明细表
    /// </summary>
    [Comment("通用任务明细表")] 
    [Index(nameof(JobId), Name = "IX_JobItem_JobId")]
    public class JobItem : FullAuditableEntity
    {
        [Comment("所属任务ID")] 
        public long JobId { get; set; }

        [Comment("明细状态（Pending:待处理；Running:进行中；Succeeded:成功；Failed:失败；Skipped:跳过；Canceled:已取消）")] 
        public JobItemStatus Status { get; set; } = JobItemStatus.Pending;

        [Comment("原始负载（JSON，如文件/段落信息）")] 
        public string? PayloadJson { get; set; }

        [Comment("处理结果（JSON）")] 
        public string? ResultJson { get; set; }

        [Comment("问题列表（JSON）")] 
        public string? IssuesJson { get; set; }

        [Comment("完成时间")] 
        public DateTime? FinishedTime { get; set; }
    }
}

