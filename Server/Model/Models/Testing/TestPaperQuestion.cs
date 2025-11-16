using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Testing.Enums;
using Model.Models.QuestionLibrary;

namespace Model.Models.Testing
{
    /// <summary>
    /// 试卷题目
    /// </summary>
    public class TestPaperQuestion : FullAuditableEntity
    {
        #region 基本信息
        /// <summary>
        /// 题目编号（在试卷中的序号）
        /// </summary>
        [Display(Name = "题目编号")]
        [Required]
        public int QuestionNumber { get; set; }

        /// <summary>
        /// 题目标题（可覆盖原题目标题）
        /// </summary>
        [Display(Name = "题目标题")]
        [StringLength(500)]
        public string? Title { get; set; }

        /// <summary>
        /// 题目状态
        /// </summary>
        [Display(Name = "题目状态")]
        public TestPaperQuestionStatus Status { get; set; } = TestPaperQuestionStatus.Normal;

        /// <summary>
        /// 题目来源类型
        /// </summary>
        [Display(Name = "来源类型")]
        public QuestionSourceType SourceType { get; set; } = QuestionSourceType.QuestionBank;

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

        #region 分数配置
        /// <summary>
        /// 题目分值
        /// </summary>
        [Display(Name = "题目分值")]
        [Column(TypeName = "decimal(18,2)")]
        [Required]
        public decimal Score { get; set; } = 0;

        /// <summary>
        /// 是否允许部分得分
        /// </summary>
        [Display(Name = "允许部分得分")]
        public bool AllowPartialScore { get; set; } = false;

        /// <summary>
        /// 最低得分
        /// </summary>
        [Display(Name = "最低得分")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MinScore { get; set; }
        #endregion

        #region 显示配置
        /// <summary>
        /// 显示方式
        /// </summary>
        [Display(Name = "显示方式")]
        public QuestionDisplayMode DisplayMode { get; set; } = QuestionDisplayMode.Normal;

        /// <summary>
        /// 是否显示分值
        /// </summary>
        [Display(Name = "显示分值")]
        public bool ShowScore { get; set; } = true;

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

        #region 自定义内容
        /// <summary>
        /// 自定义题目内容（覆盖原题目内容）
        /// </summary>
        [Display(Name = "自定义题目内容")]
        [StringLength(4000)]
        public string? CustomContent { get; set; }

        /// <summary>
        /// 自定义选项（JSON格式，覆盖原题目选项）
        /// </summary>
        [Display(Name = "自定义选项")]
        [StringLength(2000)]
        public string? CustomOptions { get; set; }

        /// <summary>
        /// 自定义答案（覆盖原题目答案）
        /// </summary>
        [Display(Name = "自定义答案")]
        [StringLength(1000)]
        public string? CustomAnswer { get; set; }

        /// <summary>
        /// 自定义解析（覆盖原题目解析）
        /// </summary>
        [Display(Name = "自定义解析")]
        [StringLength(2000)]
        public string? CustomExplanation { get; set; }
        #endregion

        #region 备注信息
        /// <summary>
        /// 备注信息
        /// </summary>
        [Display(Name = "备注信息")]
        [StringLength(500)]
        public string? Remarks { get; set; }

        /// <summary>
        /// 出题说明
        /// </summary>
        [Display(Name = "出题说明")]
        [StringLength(500)]
        public string? Instructions { get; set; }
        #endregion

        #region 关联关系
        /// <summary>
        /// 试卷ID
        /// </summary>
        [Display(Name = "关联试卷")]
        [Required]
        public long TestPaperId { get; set; }

        /// <summary>
        /// 试卷大题ID
        /// </summary>
        [Display(Name = "关联大题")]
        [Required]
        public long SectionId { get; set; }

        /// <summary>
        /// 题目ID（可为空，表示试卷可以没有具体题目）
        /// </summary>
        [Display(Name = "关联题目")]
        public long? QuestionId { get; set; }

        /// <summary>
        /// 题目分类ID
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
        /// 关联的试卷大题
        /// </summary>
        [ForeignKey(nameof(SectionId))]
        public virtual TestPaperSection Section { get; set; } = null!;

        /// <summary>
        /// 关联的题目（可为空）
        /// </summary>
        [ForeignKey(nameof(QuestionId))]
        public virtual Question? Question { get; set; }

        /// <summary>
        /// 关联的题目分类
        /// </summary>
        [ForeignKey(nameof(QuestionCategoryId))]
        public virtual QuestionCategory? QuestionCategory { get; set; }
        #endregion
    }
}