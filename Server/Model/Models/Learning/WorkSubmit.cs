using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Learning.Enums;

namespace Model.Models.Learning
{
    /// <summary>
    /// 作业提交记录 - 学生提交的作业内容
    /// </summary>
    public class WorkSubmit : FullAuditableEntity
    {
        /// <summary>
        /// 作业ID
        /// </summary>
        [Display(Name = "作业ID")]
        public long WorkId { get; set; }

        /// <summary>
        /// 提交学生ID
        /// </summary>
        [Display(Name = "学生ID")]
        public long StudentId { get; set; }

        /// <summary>
        /// 提交次数（第几次提交）
        /// </summary>
        [Display(Name = "提交次数")]
        public int SubmissionCount { get; set; } = 1;

        /// <summary>
        /// 提交内容（JSON格式存储表单数据）
        /// </summary>
        [Display(Name = "提交内容")]
        [Column(TypeName = "nvarchar(max)")]
        public string SubmissionData { get; set; } = string.Empty;

        /// <summary>
        /// 附件信息（JSON格式存储上传的文件）
        /// </summary>
        [Display(Name = "附件信息")]
        [Column(TypeName = "nvarchar(max)")]
        public string? Attachments { get; set; }

        /// <summary>
        /// 提交时间
        /// </summary>
        [Display(Name = "提交时间")]
        public DateTime SubmissionTime { get; set; }

        /// <summary>
        /// 是否延期提交
        /// </summary>
        [Display(Name = "延期提交")]
        public bool IsLateSubmission { get; set; } = false;

        /// <summary>
        /// 提交状态
        /// </summary>
        [Display(Name = "提交状态")]
        public SubmissionStatus Status { get; set; } = SubmissionStatus.Submitted;

        /// <summary>
        /// 得分
        /// </summary>
        [Display(Name = "得分")]
        public decimal? Score { get; set; }

        /// <summary>
        /// 是否通过
        /// </summary>
        [Display(Name = "是否通过")]
        public bool? IsPassed { get; set; }

        /// <summary>
        /// 学生备注
        /// </summary>
        [Display(Name = "学生备注")]
        [StringLength(1000)]
        public string? StudentNote { get; set; }

        /// <summary>
        /// 提交IP地址
        /// </summary>
        [Display(Name = "提交IP")]
        [StringLength(50)]
        public string? SubmissionIp { get; set; }

        /// <summary>
        /// 用时（秒）
        /// </summary>
        [Display(Name = "用时")]
        public int? TimeSpent { get; set; }

        // --- 导航属性 ---

        /// <summary>
        /// 所属作业
        /// </summary>
        [ForeignKey(nameof(WorkId))]
        public virtual Work? Work { get; set; }

        /// <summary>
        /// 评审记录集合
        /// </summary>
        public virtual ICollection<WorkReview> Reviews { get; set; } = new List<WorkReview>();
    }
}