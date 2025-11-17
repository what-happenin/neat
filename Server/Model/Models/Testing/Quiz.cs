using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Testing.Enums;

namespace Model.Models.Testing
{
    /// <summary>
    /// 测验/考试/练习/比赛
    /// </summary>
    public class Quiz : FullAuditableEntity
    {
        #region 基本信息
        /// <summary>
        /// 测验名称
        /// </summary>
        [Display(Name = "测验名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 测验编码 - 唯一标识
        /// </summary>
        [Display(Name = "测验编码")]
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 测验描述
        /// </summary>
        [Display(Name = "测验描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 测验类型
        /// </summary>
        [Display(Name = "测验类型")]
        public QuizType Type { get; set; } = QuizType.Exam;

        /// <summary>
        /// 测验状态
        /// </summary>
        [Display(Name = "测验状态")]
        public QuizStatus Status { get; set; } = QuizStatus.Published;

        /// <summary>
        /// 封面图片
        /// </summary>
        [Display(Name = "封面图片")]
        [StringLength(512)]
        public string? CoverUrl { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;
        #endregion

        #region 时间设置
        /// <summary>
        /// 开始时间
        /// </summary>
        [Display(Name = "开始时间")]
        [Required]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [Display(Name = "结束时间")]
        [Required]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 时长（分钟）
        /// </summary>
        [Display(Name = "时长")]
        [Required]
        public int Duration { get; set; }

        /// <summary>
        /// 是否随到随考
        /// </summary>
        [Display(Name = "随到随考")]
        public bool IsFlexibleTime { get; set; } = false;

        /// <summary>
        /// 仅考试当天可见
        /// </summary>
        [Display(Name = "仅考试当天可见")]
        public bool OnlyVisibleOnExamDay { get; set; } = false;
        #endregion

        #region 分数设置
        /// <summary>
        /// 及格分数
        /// </summary>
        [Display(Name = "及格分数")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PassScore { get; set; } = 60;

        /// <summary>
        /// 提交后是否显示成绩
        /// </summary>
        [Display(Name = "显示成绩")]
        public bool ShowScoreAfterSubmit { get; set; } = true;

        /// <summary>
        /// 是否可以查看错题
        /// </summary>
        [Display(Name = "允许查看错题")]
        public bool AllowViewWrongAnswers { get; set; } = false;
        #endregion

        #region 考试控制
        /// <summary>
        /// 考试最大次数
        /// </summary>
        [Display(Name = "最大考试次数")]
        public int MaxAttempts { get; set; } = 1;

        /// <summary>
        /// 是否每个人题目都不同
        /// </summary>
        [Display(Name = "每人题目不同")]
        public bool IsDifferentForEach { get; set; } = false;

        /// <summary>
        /// 是否打乱题目顺序
        /// </summary>
        [Display(Name = "打乱题目顺序")]
        public bool ShuffleQuestions { get; set; } = false;

        /// <summary>
        /// 是否打乱选项顺序
        /// </summary>
        [Display(Name = "打乱选项顺序")]
        public bool ShuffleOptions { get; set; } = false;

        /// <summary>
        /// 是否提示切屏次数
        /// </summary>
        [Display(Name = "监控切屏")]
        public bool MonitorWindowBlur { get; set; } = false;

        /// <summary>
        /// 是否显示帮助内容
        /// </summary>
        [Display(Name = "显示帮助")]
        public bool ShowHelp { get; set; } = false;
        #endregion

        #region 中场休息
        /// <summary>
        /// 是否中场休息
        /// </summary>
        [Display(Name = "中场休息")]
        public bool HasHalftime { get; set; } = false;

        /// <summary>
        /// 中场休息开始时间
        /// </summary>
        [Display(Name = "中场休息开始")]
        public DateTime? HalftimeStartTime { get; set; }

        /// <summary>
        /// 中场休息结束时间
        /// </summary>
        [Display(Name = "中场休息结束")]
        public DateTime? HalftimeEndTime { get; set; }
        #endregion
        

        #region 自动评分
        /// <summary>
        /// 是否启用自动实操评分
        /// </summary>
        [Display(Name = "自动实操评分")]
        public bool EnableAutoOperationScore { get; set; } = false;
        #endregion

        #region 关联关系
        /// <summary>
        /// 课程ID（关联课程）
        /// </summary>
        [Display(Name = "关联课程")]
        public long? CourseId { get; set; }

        /// <summary>
        /// 试卷ID（关联试卷）
        /// </summary>
        [Display(Name = "关联试卷")]
        [Required]
        public long TestPaperId { get; set; }

        /// <summary>
        /// 题目分类ID
        /// </summary>
        [Display(Name = "题目分类")]
        public long? QuestionCategoryId { get; set; }
        #endregion

        #region 导航属性
        /// <summary>
        /// 关联的课程
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

        /// <summary>
        /// 关联的试卷
        /// </summary>
        [ForeignKey(nameof(TestPaperId))]
        public virtual TestPaper TestPaper { get; set; } = null!;
        
        #endregion
    }
}
