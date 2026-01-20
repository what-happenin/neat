using System;
using System.Collections.Generic;
using Domain.Enums.System;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 创建QO任务请求
    /// </summary>
    public class CreateQoJobDto
    {
        /// <summary>
        /// 参与处理的文件资产ID列表
        /// </summary>
        public List<long> FileAssetIds { get; set; } = new();
    }

    /// <summary>
    /// 任务创建结果
    /// </summary>
    public class QoJobCreatedDto
    {
        public long JobId { get; set; }
        public int Total { get; set; }
    }

    /// <summary>
    /// 任务进度返回
    /// </summary>
    public class QoProgressDto
    {
        public long JobId { get; set; }
        public JobStatus Status { get; set; }
        public int Total { get; set; }
        public int Succeeded { get; set; }
        public int Failed { get; set; }
        /// <summary>
        /// 0-100
        /// </summary>
        public int Progress { get; set; }
    }

    /// <summary>
    /// 任务查询参数（对象化）
    /// 继承 BaseParameter 提供 Keyword/OrderBy 等通用字段
    /// </summary>
    public class JobParameter : BaseParameter
    {
        /// <summary>
        /// 任务类别（如：QO）
        /// </summary>
        public string? Category { get; set; }

        /// <summary>
        /// 开始时间-开始（含）
        /// </summary>
        public DateTime? StartedAtStart { get; set; }
        /// <summary>
        /// 开始时间-结束（含）
        /// </summary>
        public DateTime? StartedAtEnd { get; set; }
    }

    /// <summary>
    /// 任务明细查询参数（对象化）
    /// </summary>
    public class JobItemParameter : BaseParameter
    {
        /// <summary>
        /// 完成时间-开始（含）
        /// </summary>
        public DateTime? FinishedTimeStart { get; set; }
        /// <summary>
        /// 完成时间-结束（含）
        /// </summary>
        public DateTime? FinishedTimeEnd { get; set; }
    }
}

