using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Testing.Enums;

namespace Model.Models.Testing
{
    /// <summary>
    /// 试卷大题
    /// </summary>
    public class TestPaperSection : FullAuditableEntity
    {
        #region 基本信息
        /// <summary>
        /// 大题名称
        /// </summary>
        [Display(Name = "大题名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 大题编码
        /// </summary>
        [Display(Name = "大题编码")]
        [StringLength(50)]
        public string? Code { get; set; }

        /// <summary>
        /// 大题描述/题干内容
        /// 可用于保存阅读理解题、论述题、组合题等各种复杂题型的题干内容
        /// </summary>
        [Display(Name = "大题描述")]
        [StringLength(4000)]
        public string? Description { get; set; }

        /// <summary>
        /// 大题类型
        /// </summary>
        [Display(Name = "大题类型")]
        public TestPaperSectionType Type { get; set; } = TestPaperSectionType.Fixed;

        /// <summary>
        /// 大题状态
        /// </summary>
        [Display(Name = "大题状态")]
        public TestPaperSectionStatus Status { get; set; } = TestPaperSectionStatus.Draft;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序序号
        /// </summary>
        [Display(Name = "排序序号")]
        public int SortOrder { get; set; } = 0;
        #endregion

        #region 题目配置
        /// <summary>
        /// 题目数量
        /// </summary>
        [Display(Name = "题目数量")]
        [Required]
        public int QuestionCount { get; set; } = 0;

        /// <summary>
        /// 实际题目数量（随机抽题时使用）
        /// </summary>
        [Display(Name = "实际题目数量")]
        public int? ActualQuestionCount { get; set; }

        /// <summary>
        /// 是否必答
        /// </summary>
        [Display(Name = "是否必答")]
        public bool IsRequired { get; set; } = true;

        /// <summary>
        /// 是否允许跳过
        /// </summary>
        [Display(Name = "允许跳过")]
        public bool AllowSkip { get; set; } = false;
        #endregion

        #region 分数配置
        /// <summary>
        /// 大题总分
        /// </summary>
        [Display(Name = "大题总分")]
        [Column(TypeName = "decimal(18,2)")]
        [Required]
        public decimal TotalScore { get; set; } = 0;

        /// <summary>
        /// 单题分值
        /// </summary>
        [Display(Name = "单题分值")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ScorePerQuestion { get; set; }

        /// <summary>
        /// 评分方式
        /// </summary>
        [Display(Name = "评分方式")]
        public ScoringMethod ScoringMethod { get; set; } = ScoringMethod.ByQuestion;

        /// <summary>
        /// 是否允许部分得分
        /// </summary>
        [Display(Name = "允许部分得分")]
        public bool AllowPartialScore { get; set; } = true;
        #endregion

        #region 显示配置
        /// <summary>
        /// 是否显示题号
        /// </summary>
        [Display(Name = "显示题号")]
        public bool ShowQuestionNumber { get; set; } = true;

        /// <summary>
        /// 是否显示分值
        /// </summary>
        [Display(Name = "显示分值")]
        public bool ShowScore { get; set; } = true;

        /// <summary>
        /// 是否分页显示
        /// </summary>
        [Display(Name = "分页显示")]
        public bool IsPaginated { get; set; } = false;

        /// <summary>
        /// 每页题目数量
        /// </summary>
        [Display(Name = "每页题目数")]
        public int? QuestionsPerPage { get; set; }
        #endregion

        #region 时间配置
        /// <summary>
        /// 是否限制答题时间
        /// </summary>
        [Display(Name = "限制答题时间")]
        public bool IsTimeRestricted { get; set; } = false;

        /// <summary>
        /// 答题时长（分钟）
        /// </summary>
        [Display(Name = "答题时长")]
        public int? TimeLimit { get; set; }

        /// <summary>
        /// 是否显示倒计时
        /// </summary>
        [Display(Name = "显示倒计时")]
        public bool ShowCountdown { get; set; } = false;
        #endregion

        #region 说明信息
        /// <summary>
        /// 答题说明
        /// </summary>
        [Display(Name = "答题说明")]
        [StringLength(1000)]
        public string? Instructions { get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        [Display(Name = "备注信息")]
        [StringLength(500)]
        public string? Remarks { get; set; }
        #endregion

        #region 关联关系
        /// <summary>
        /// 试卷ID
        /// </summary>
        [Display(Name = "关联试卷")]
        [Required]
        public long TestPaperId { get; set; }

        /// <summary>
        /// 题目分类ID（用于随机抽题）
        /// </summary>
        [Display(Name = "题目分类")]
        public long? QuestionCategoryId { get; set; }
        #endregion

        #region 导航属性
        /// <summary>
        /// 关联的试卷
        /// </summary>
        [ForeignKey(nameof(TestPaperId))]
        public virtual TestPaper TestPaper { get; set; } = null!;

        /// <summary>
        /// 大题包含的题目
        /// </summary>
        [InverseProperty(nameof(TestPaperQuestion.Section))]
        public virtual ICollection<TestPaperQuestion> Questions { get; set; } = new List<TestPaperQuestion>();

        /// <summary>
        /// 随机大题抽题策略
        /// </summary>
        [InverseProperty(nameof(TestPaperStrategy.Section))]
        public virtual ICollection<TestPaperStrategy> Strategies { get; set; } = new List<TestPaperStrategy>();
        #endregion
    }
}