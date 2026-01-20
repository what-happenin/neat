using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.Testing;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Testing
{
    /// <summary>
    /// 组卷策略配置
    /// </summary>
    [Table("PaperStrategy", Schema = "testing")]
    [Comment("组卷策略表")]
    [Index(nameof(TestPaperId))]
    public class TestPaperStrategy : AuditableEntity
    {
        #region 基本信息
        /// <summary>
        /// 策略名称
        /// </summary>
        [Display(Name = "策略名称")]
        [Comment("策略名称")]
        [StringLength(200)]
        [Required]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 策略描述
        /// </summary>
        [Display(Name = "策略描述")]
        [StringLength(500)]
        [Comment("策略描述")]
        public string? Description { get; set; }

        /// <summary>
        /// 策略类型
        /// </summary>
        [Display(Name = "策略类型")]
        [Comment("策略类型 1=按题型组卷,2=按难度组卷,3=按分类比例,4=混合策略")]
        public StrategyType StrategyType { get; set; } = StrategyType.ByQuestionType;

        /// <summary>
        /// 抽题策略
        /// </summary>
        [Display(Name = "抽题策略")]
        [Comment("抽题策略 1=随机抽取,2=按难度比例抽取,3=按分类比例抽取,4=优先抽取高质量题目")]
        public DrawStrategy DrawStrategy { get; set; } = DrawStrategy.Random;

        /// <summary>
        /// 题型（可为空，表示不限题型）
        /// </summary>
        [Display(Name = "题型")]
        [Comment("题型")]
        public QuestionType? QuestionType { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Comment("是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序序号
        /// </summary>
        [Display(Name = "排序序号")]
        [Comment("排序序号")]
        public int SortOrder { get; set; } = 0;
        #endregion

        #region 关联配置
        /// <summary>
        /// 试卷ID
        /// </summary>
        [Display(Name = "关联试卷")]
        [Required]
        [Comment("关联试卷Id")]
        public long TestPaperId { get; set; }

        /// <summary>
        /// 试卷大题ID（可为空，表示直接为试卷配置策略）
        /// </summary>
        [Display(Name = "关联大题")]
        [Comment("关联大题Id")]
        public long? SectionId { get; set; }

        /// <summary>
        /// 题目分类ID（可为空，表示不限分类）
        /// </summary>
        [Display(Name = "题目分类")]
        [Comment("关联题目分类Id")]
        public long? QuestionCategoryId { get; set; }

        
        
        #endregion

        #region 难度配置
        /// <summary>
        /// 不限难度数量
        /// </summary>
        [Display(Name = "不限难度数量")]
        [Comment("不限难度数量")]
        public int UnlimitedDifficultyCount { get; set; } = 0;

        /// <summary>
        /// 简单题数量
        /// </summary>
        [Display(Name = "简单题数量")]
        [Comment("简单题数量")]
        public int EasyCount { get; set; } = 0;

        /// <summary>
        /// 中等题数量
        /// </summary>
        [Display(Name = "中等题数量")]
        [Comment("中等题数量")]
        public int MediumCount { get; set; } = 0;

        /// <summary>
        /// 困难题数量
        /// </summary>
        [Display(Name = "困难题数量")]
        [Comment("困难题数量")]
        public int HardCount { get; set; } = 0;
        
        #endregion

        #region 分数配置
        /// <summary>
        /// 每题分数
        /// </summary>
        [Display(Name = "每题分数")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("每题分数")]
        public decimal ScorePerQuestion { get; set; } = 0;

        /// <summary>
        /// 总分数
        /// </summary>
        [Display(Name = "总分数")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("总分数")]
        public decimal? TotalScore { get; set; }

        /// <summary>
        /// 是否按难度分配分数
        /// </summary>
        [Display(Name = "按难度分配分数")]
        [Comment("按难度分配分数")]
        public bool ScoreByDifficulty { get; set; } = false;

        /// <summary>
        /// 简单题分数
        /// </summary>
        [Display(Name = "简单题分数")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("简单题分数")]
        public decimal? EasyScore { get; set; }

        /// <summary>
        /// 中等题分数
        /// </summary>
        [Display(Name = "中等题分数")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("中等题分数")]
        public decimal? MediumScore { get; set; }

        /// <summary>
        /// 困难题分数
        /// </summary>
        [Display(Name = "困难题分数")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("困难题分数")]
        public decimal? HardScore { get; set; }
       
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
        public int TotalQuestionCount => UnlimitedDifficultyCount + EasyCount + MediumCount + HardCount;

        /// <summary>
        /// 是否有效配置
        /// </summary>
        [NotMapped]
        public bool IsValidConfig => TotalQuestionCount > 0 && ScorePerQuestion > 0;
        #endregion
    }
}