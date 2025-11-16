using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.QuestionLibrary;
using Model.Models.Testing.Enums;

namespace Model.Models.Testing
{
    /// <summary>
    /// 试卷
    /// </summary>
    public class TestPaper : FullAuditableEntity
    {
        /// <summary>
        /// 试卷名称
        /// </summary>
        [Display(Name = "试卷名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 试卷编码 - 唯一标识
        /// </summary>
        [Display(Name = "试卷编码")]
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 试卷描述
        /// </summary>
        [Display(Name = "试卷描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 试卷类型
        /// </summary>
        [Display(Name = "试卷类型")]
        public TestPaperType Type { get; set; } = TestPaperType.Fixed;

        /// <summary>
        /// 试卷状态
        /// </summary>
        [Display(Name = "试卷状态")]
        public TestPaperStatus Status { get; set; } = TestPaperStatus.Draft;

        /// <summary>
        /// 试卷难度级别
        /// </summary>
        [Display(Name = "难度级别")]
        public TestPaperDifficulty Difficulty { get; set; } = TestPaperDifficulty.Medium;

        /// <summary>
        /// 试卷适用范围
        /// </summary>
        [Display(Name = "适用范围")]
        public TestPaperScope Scope { get; set; } = TestPaperScope.Public;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 是否已组卷
        /// 固定题目需要组卷，随机选题不需要
        /// </summary>
        [Display(Name = "是否已组卷")]
        public bool IsComposed { get; set; } = false;

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 总分
        /// </summary>
        [Display(Name = "总分")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalScore { get; set; } = 100;

        /// <summary>
        /// 及格分数
        /// </summary>
        [Display(Name = "及格分数")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PassScore { get; set; } = 60;

        /// <summary>
        /// 题目总数
        /// </summary>
        [Display(Name = "题目总数")]
        public int QuestionCount { get; set; } = 0;

        /// <summary>
        /// 是否允许查看答案
        /// </summary>
        [Display(Name = "允许查看答案")]
        public bool AllowViewAnswer { get; set; } = false;

        /// <summary>
        /// 是否允许查看解析
        /// </summary>
        [Display(Name = "允许查看解析")]
        public bool AllowViewExplanation { get; set; } = false;

        /// <summary>
        /// 是否包含全校老师
        /// </summary>
        [Display(Name = "包含全校老师")]
        public bool IncludeAllTeachers { get; set; } = false;

        /// <summary>
        /// 是否限制评卷时间
        /// </summary>
        [Display(Name = "限制评卷时间")]
        public bool IsJudgeTimeRestricted { get; set; } = false;

        /// <summary>
        /// 评卷开始时间
        /// </summary>
        [Display(Name = "评卷开始时间")]
        public DateTime? JudgeStartTime { get; set; }

        /// <summary>
        /// 评卷结束时间
        /// </summary>
        [Display(Name = "评卷结束时间")]
        public DateTime? JudgeEndTime { get; set; }

        /// <summary>
        /// 试卷标签（JSON格式）
        /// </summary>
        [Display(Name = "试卷标签")]
        [StringLength(500)]
        public string? Tags { get; set; }

        /// <summary>
        /// 试卷说明/注意事项
        /// </summary>
        [Display(Name = "试卷说明")]
        [StringLength(2000)]
        public string? Instructions { get; set; }
        

        /// <summary>
        /// 课程ID（关联课程）
        /// </summary>
        [Display(Name = "关联课程")]
        public long? CourseId { get; set; }

        /// <summary>
        /// 题库ID（关联题库）
        /// </summary>
        [Display(Name = "关联题库")]
        public long? QuestionBankId { get; set; }

        /// <summary>
        /// 试卷分类ID
        /// </summary>
        [Display(Name = "试卷分类")]
        public long? CategoryId { get; set; }

        // -----导航属性-----

        /// <summary>
        /// 关联的课程
        /// </summary>
        /// 
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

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