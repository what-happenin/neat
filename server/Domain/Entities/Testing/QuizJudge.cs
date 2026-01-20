using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.Testing;
using Domain.Entities.Manager;

namespace Domain.Entities.Testing
{
    /// <summary>
    /// 测验评委
    /// </summary>
    /// <remarks>
    /// 评卷人只有关联了测验才能改卷（默认只有超管能改卷）
    /// </remarks>
    public class QuizJudge : FullAuditableEntity
    {
        #region 基本信息
        /// <summary>
        /// 评委编号
        /// </summary>
        [Display(Name = "评委编号")]
        [StringLength(50)]
        public string? JudgeCode { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;
        #endregion

        #region 关联信息
        /// <summary>
        /// 试卷ID
        /// </summary>
        [Display(Name = "关联试卷")]
        [Required]
        public long TestPaperId { get; set; }

        /// <summary>
        /// 评卷人用户ID
        /// </summary>
        [Display(Name = "评卷人")]
        [Required]
        public int JudgeUserId { get; set; }

       
        #endregion

        #region 备注信息
        /// <summary>
        /// 备注信息
        /// </summary>
        [Display(Name = "备注信息")]
        [StringLength(500)]
        public string? Remarks { get; set; }

        /// <summary>
        /// 拒绝原因
        /// </summary>
        [Display(Name = "拒绝原因")]
        [StringLength(500)]
        public string? RejectionReason { get; set; }

        /// <summary>
        /// 评卷说明
        /// </summary>
        [Display(Name = "评卷说明")]
        [StringLength(1000)]
        public string? JudgeInstructions { get; set; }
        #endregion

        #region 导航属性
        /// <summary>
        /// 关联的试卷
        /// </summary>
        [ForeignKey(nameof(TestPaperId))]
        public virtual TestPaper TestPaper { get; set; } = null!;

        /// <summary>
        /// 关联的评卷人用户
        /// </summary>
        [ForeignKey(nameof(JudgeUserId))]
        public virtual Managers JudgeUser { get; set; } = null!;
        #endregion
        
    }
}
