using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.Testing;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Testing
{
    /// <summary>
    /// 试卷
    /// </summary>
    [Table("Paper", Schema = "testing")]
    [Comment("试卷表")]
    [Index(nameof(QuestionBankId))]
    [Index(nameof(Code), IsUnique = true)]
    public class TestPaper : AuditableEntity
    {
        /// <summary>
        /// 试卷名称
        /// </summary>
        [Display(Name = "试卷名称")]
        [Comment("试卷名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 试卷编码 - 唯一标识
        /// </summary>
        [Display(Name = "试卷编码")]
        [Comment("试卷编码")]
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 试卷描述
        /// </summary>
        [Display(Name = "试卷描述")]
        [Comment("试卷描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 试卷类型
        /// </summary>
        [Display(Name = "试卷类型")]
        [Comment("试卷类型")]
        public TestPaperType Type { get; set; } = TestPaperType.Fixed;

        /// <summary>
        /// 试卷状态
        /// </summary>
        [Display(Name = "试卷状态")]
        [Comment("试卷状态")]
        public TestPaperStatus Status { get; set; } = TestPaperStatus.Draft;

        /// <summary>
        /// 试卷难度级别
        /// </summary>
        [Display(Name = "难度级别")]
        [Comment("难度级别")]
        public TestPaperDifficulty Difficulty { get; set; } = TestPaperDifficulty.Medium;

        /// <summary>
        /// 试卷适用范围
        /// </summary>
        [Display(Name = "适用范围")]
        [Comment("适用范围")]
        public TestPaperScope Scope { get; set; } = TestPaperScope.Public;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Comment("是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 是否已组卷
        /// 固定题目需要组卷，随机选题不需要
        /// </summary>
        [Display(Name = "是否已组卷")]
        [Comment("是否已组卷")]
        public bool IsComposed { get; set; } = false;

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 总分
        /// </summary>
        [Display(Name = "总分")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("总分")]
        public decimal TotalScore { get; set; } = 100;

        /// <summary>
        /// 及格分数
        /// </summary>
        [Display(Name = "及格分数")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("及格分数")]
        public decimal PassScore { get; set; } = 60;

        /// <summary>
        /// 题目总数
        /// </summary>
        [Display(Name = "题目总数")]
        [Comment("题目总数")]
        public int QuestionCount { get; set; } = 0;

        

        /// <summary>
        /// 试卷标签（JSON格式）
        /// </summary>
        [Display(Name = "试卷标签")]
        [StringLength(500)]
        [Comment("试卷标签")]
        public string? Tags { get; set; }

        /// <summary>
        /// 题库ID（关联题库）
        /// </summary>
        [Display(Name = "关联题库")]
        [Comment("关联题库ID")]
        public long? QuestionBankId { get; set; }
       

        // -----导航属性-----

        /// <summary>
        /// 关联的题库
        /// </summary>
        [ForeignKey(nameof(QuestionBankId))]
        public virtual QuestionBank? QuestionBank { get; set; }

        /// <summary>
        /// 测验记录（使用此试卷的测验）
        /// </summary>
        [InverseProperty(nameof(Quiz.TestPaper))]
        public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
    }
}