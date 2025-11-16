using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Testing.Enums;
using Model.Models.QuestionLibrary;

namespace Model.Models.Testing
{
    /// <summary>
    /// 组卷策略配置
    /// </summary>
    public class TestPaperStrategy : FullAuditableEntity
    {
        #region 基本信息
        /// <summary>
        /// 策略名称
        /// </summary>
        [Display(Name = "策略名称")]
        [StringLength(200)]
        [Required]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 策略描述
        /// </summary>
        [Display(Name = "策略描述")]
        [StringLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// 策略类型
        /// </summary>
        [Display(Name = "策略类型")]
        public StrategyType StrategyType { get; set; } = StrategyType.ByQuestionType;

        /// <summary>
        /// 抽题策略
        /// </summary>
        [Display(Name = "抽题策略")]
        public DrawStrategy DrawStrategy { get; set; } = DrawStrategy.Random;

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

        #region 关联配置
        /// <summary>
        /// 试卷ID
        /// </summary>
        [Display(Name = "关联试卷")]
        [Required]
        public long TestPaperId { get; set; }

        /// <summary>
        /// 试卷大题ID（可为空，表示直接为试卷配置策略）
        /// </summary>
        [Display(Name = "关联大题")]
        public long? SectionId { get; set; }

        /// <summary>
        /// 题目分类ID（可为空，表示不限分类）
        /// </summary>
        [Display(Name = "题目分类")]
        public long? QuestionCategoryId { get; set; }

        /// <summary>
        /// 知识点ID（可为空，表示不限知识点）
        /// </summary>
        [Display(Name = "知识点")]
        public long? KnowledgePointId { get; set; }
        #endregion

        #region 题型配置
        /// <summary>
        /// 题型（可为空，表示不限题型）
        /// </summary>
        [Display(Name = "题型")]
        public int? QuestionType { get; set; }

        /// <summary>
        /// 题型名称
        /// </summary>
        [Display(Name = "题型名称")]
        [StringLength(100)]
        public string? QuestionTypeName { get; set; }
        #endregion

        #region 难度配置
        /// <summary>
        /// 不限难度数量
        /// </summary>
        [Display(Name = "不限难度数量")]
        public int UnlimitedDifficultyCount { get; set; } = 0;

        /// <summary>
        /// 简单题数量
        /// </summary>
        [Display(Name = "简单题数量")]
        public int EasyCount { get; set; } = 0;

        /// <summary>
        /// 中等题数量
        /// </summary>
        [Display(Name = "中等题数量")]
        public int MediumCount { get; set; } = 0;

        /// <summary>
        /// 困难题数量
        /// </summary>
        [Display(Name = "困难题数量")]
        public int HardCount { get; set; } = 0;

        /// <summary>
        /// 专家级题数量
        /// </summary>
        [Display(Name = "专家级题数量")]
        public int ExpertCount { get; set; } = 0;
        #endregion

        #region 分数配置
        /// <summary>
        /// 每题分数
        /// </summary>
        [Display(Name = "每题分数")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ScorePerQuestion { get; set; } = 0;

        /// <summary>
        /// 总分数
        /// </summary>
        [Display(Name = "总分数")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalScore { get; set; }

        /// <summary>
        /// 是否按难度分配分数
        /// </summary>
        [Display(Name = "按难度分配分数")]
        public bool ScoreByDifficulty { get; set; } = false;

        /// <summary>
        /// 简单题分数
        /// </summary>
        [Display(Name = "简单题分数")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? EasyScore { get; set; }

        /// <summary>
        /// 中等题分数
        /// </summary>
        [Display(Name = "中等题分数")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MediumScore { get; set; }

        /// <summary>
        /// 困难题分数
        /// </summary>
        [Display(Name = "困难题分数")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? HardScore { get; set; }

        /// <summary>
        /// 专家级题分数
        /// </summary>
        [Display(Name = "专家级题分数")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ExpertScore { get; set; }
        #endregion

        #region 高级配置
        /// <summary>
        /// 是否允许重复题目
        /// </summary>
        [Display(Name = "允许重复题目")]
        public bool AllowDuplicateQuestions { get; set; } = false;

        /// <summary>
        /// 最小题目质量分数
        /// </summary>
        [Display(Name = "最小题目质量分数")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MinQualityScore { get; set; }

        /// <summary>
        /// 是否优先选择高质量题目
        /// </summary>
        [Display(Name = "优先高质量题目")]
        public bool PreferHighQuality { get; set; } = true;

        /// <summary>
        /// 题目池大小限制
        /// </summary>
        [Display(Name = "题目池大小限制")]
        public int? QuestionPoolLimit { get; set; }
        #endregion

        #region 扩展配置
        /// <summary>
        /// 自定义配置（JSON格式）
        /// </summary>
        [Display(Name = "自定义配置")]
        [StringLength(2000)]
        public string? CustomConfig { get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        [Display(Name = "备注信息")]
        [StringLength(500)]
        public string? Remarks { get; set; }
        #endregion

        #region 导航属性
        /// <summary>
        /// 关联的试卷
        /// </summary>
        [ForeignKey(nameof(TestPaperId))]
        public virtual TestPaper TestPaper { get; set; } = null!;

        /// <summary>
        /// 关联的试卷大题（可为空）
        /// </summary>
        [ForeignKey(nameof(SectionId))]
        public virtual TestPaperSection? Section { get; set; }

        /// <summary>
        /// 关联的题目分类（可为空）
        /// </summary>
        [ForeignKey(nameof(QuestionCategoryId))]
        public virtual QuestionCategory? QuestionCategory { get; set; }
        #endregion

        #region 计算属性
        /// <summary>
        /// 总题目数量
        /// </summary>
        [NotMapped]
        public int TotalQuestionCount => UnlimitedDifficultyCount + EasyCount + MediumCount + HardCount + ExpertCount;

        /// <summary>
        /// 是否有效配置
        /// </summary>
        [NotMapped]
        public bool IsValidConfig => TotalQuestionCount > 0 && ScorePerQuestion > 0;
        #endregion
    }
}