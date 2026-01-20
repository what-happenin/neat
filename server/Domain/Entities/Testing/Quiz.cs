using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.Testing;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Learning;

namespace Domain.Entities.Testing
{
    /// <summary>
    /// 测验(包括:考试/练习/比赛等
    /// </summary>
    [Table("Quiz", Schema = "testing")]
    [Comment("测验(包括:考试/作业/练习/比赛等所有类型的测验)")]
    [Index(nameof(Code), IsUnique = true)]
    [Index(nameof(TestPaperId))]
    [Index(nameof(CourseId))]
    public class Quiz : AuditableEntity
    {
        #region 基本信息
        /// <summary>
        /// 测验名称
        /// </summary>
        [Display(Name = "测验名称")]
        [Comment("测验名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 测验编码 - 唯一标识
        /// </summary>
        [Display(Name = "测验编码")]
        [Comment("测验编码")]
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 测验描述
        /// </summary>
        [Display(Name = "测验描述")]
        [Comment("测验描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 测验类型
        /// </summary>
        [Display(Name = "测验类型")]
        [Comment("测验类型")]
        public QuizType Type { get; set; } = QuizType.Exam;

        /// <summary>
        /// 练习类型（仅当测验类型=练习 时有效）
        /// </summary>
        [Display(Name = "练习类型")]
        [Comment("练习类型，仅当测验类型=练习(Practice)时有效")]
        public PracticeType? PracticeType { get; set; }

        /// <summary>
        /// 内容类型（理论/实操/混合）
        /// </summary>
        [Display(Name = "内容类型")]
        [Comment("测验内容类型：理论/实操/混合")]
        public QuizContentType ContentType { get; set; } = QuizContentType.Theoretical;

        /// <summary>
        /// 测验状态
        /// </summary>
        [Display(Name = "测验状态")]
        [Comment("测验状态")]
        public QuizStatus Status { get; set; } = QuizStatus.Published;

        /// <summary>
        /// 封面图片
        /// </summary>
        [Display(Name = "封面图片")]
        [StringLength(512)]
        [Comment("封面图片")]
        public string? CoverUrl { get; set; }

        /// <summary>
        /// 是否启用自动实操评分
        /// </summary>
        [Display(Name = "启用自动实操评分")]
        [Comment("启用自动实操评分")]
        public bool EnableAutoOperationScore { get; set; } = false;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Comment("是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序")]
        public int SortOrder { get; set; } = 0;

        #endregion

        #region 时间设置
        /// <summary>
        /// 开始时间
        /// </summary>
        [Display(Name = "开始时间")]
        [Required]
        [Comment("开始时间")]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [Display(Name = "结束时间")]
        [Required]
        [Comment("结束时间")]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 时长（分钟）
        /// </summary>
        [Display(Name = "时长")]
        [Required]
        [Comment("时长")]
        public int Duration { get; set; }

        /// <summary>
        /// 是否随到随考
        /// </summary>
        [Display(Name = "随到随考")]
        [Comment("随到随考")]
        public bool IsFlexibleTime { get; set; } = false;

        /// <summary>
        /// 仅考试当天可见
        /// </summary>
        [Display(Name = "仅考试当天可见")]
        [Comment("仅考试当天可见")]
        public bool OnlyVisibleOnExamDay { get; set; } = false;


        #endregion

        #region 分数设置
        /// <summary>
        /// 及格分数
        /// </summary>
        [Display(Name = "及格分数")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("及格分数")]
        public decimal PassScore { get; set; } = 60;

        /// <summary>
        /// 提交后是否显示成绩
        /// </summary>
        [Display(Name = "显示成绩")]
        [Comment("显示成绩")]
        public bool ShowScoreAfterSubmit { get; set; } = true;

        /// <summary>
        /// 是否可以查看错题
        /// </summary>
        [Display(Name = "允许查看错题")]
        [Comment("允许查看错题")]
        public bool AllowViewWrongAnswers { get; set; } = false;
        #endregion

        #region 考试控制
        /// <summary>
        /// 考试最大次数
        /// </summary>
        [Display(Name = "最大考试次数")]
        [Comment("最大考试次数")]
        public int MaxAttempts { get; set; } = 1;

        /// <summary>
        /// 是否每个人题目都不同
        /// </summary>
        [Display(Name = "每人题目不同")]
        [Comment("每人题目不同")]
        public bool IsDifferentForEach { get; set; } = false;

        /// <summary>
        /// 是否打乱题目顺序
        /// </summary>
        [Display(Name = "打乱题目顺序")]
        [Comment("打乱题目顺序")]
        public bool ShuffleQuestions { get; set; } = false;

        /// <summary>
        /// 是否打乱选项顺序
        /// </summary>
        [Display(Name = "打乱选项顺序")]
        [Comment("打乱选项顺序")]
        public bool ShuffleOptions { get; set; } = false;

        /// <summary>
        /// 是否提示切屏次数
        /// </summary>
        [Display(Name = "监控切屏")]
        [Comment("监控切屏")]
        public bool MonitorWindowBlur { get; set; } = false;

        /// <summary>
        /// 是否显示帮助内容
        /// </summary>
        [Display(Name = "显示帮助")]
        [Comment("显示帮助")]
        public bool ShowHelp { get; set; } = false;

        /// <summary>
        /// 是否允许查看答案
        /// </summary>
        [Display(Name = "允许查看答案")]
        [Comment("允许查看答案")]
        public bool AllowViewAnswer { get; set; } = false;

        /// <summary>
        /// 是否允许查看解析
        /// </summary>
        [Display(Name = "允许查看解析")]
        [Comment("允许查看解析")]
        public bool AllowViewExplanation { get; set; } = false;

        /// <summary>
        /// 考试说明/注意事项
        /// </summary>
        [Display(Name = "考试说明")]
        [Comment("考试说明")]
        [StringLength(2000)]
        public string? Instructions { get; set; }
        #endregion

        #region 中场休息
        /// <summary>
        /// 是否中场休息
        /// </summary>
        [Display(Name = "中场休息")]
        [Comment("中场休息")]
        public bool HasHalftime { get; set; } = false;

        /// <summary>
        /// 中场休息开始时间
        /// </summary>
        [Display(Name = "中场休息开始")]
        [Comment("中场休息开始时间")]
        public DateTime? HalftimeStartTime { get; set; }

        /// <summary>
        /// 中场休息结束时间
        /// </summary>
        [Display(Name = "中场休息结束")]
        [Comment("中场休息结束时间")]
        public DateTime? HalftimeEndTime { get; set; }
        #endregion


        #region 自动评分

        #endregion

        #region 评卷设置
        /// <summary>
        /// 是否限制评卷时间
        /// </summary>
        [Display(Name = "限制评卷时间")]
        [Comment("限制评卷时间")]
        public bool IsJudgeTimeRestricted { get; set; } = false;

        /// <summary>
        /// 评卷开始时间
        /// </summary>
        [Display(Name = "评卷开始时间")]
        [Comment("评卷开始时间")]
        public DateTime? JudgeStartTime { get; set; }

        /// <summary>
        /// 评卷结束时间
        /// </summary>
        [Display(Name = "评卷结束时间")]
        [Comment("评卷结束时间")]
        public DateTime? JudgeEndTime { get; set; }

        /// <summary>
        /// 是否包含全校老师可以评卷
        /// </summary>
        [Display(Name = "是否包含全校老师可以评卷")]
        [Comment("是否包含全校老师可以评卷")]
        public bool IncludeAllTeachers { get; set; } = false;
        #endregion

        #region 关联关系
        /// <summary>
        /// 课程ID（关联课程）
        /// </summary>
        [Display(Name = "关联课程")]
        [Comment("关联课程Id")]
        public long? CourseId { get; set; }

        /// <summary>
        /// 试卷ID（关联试卷）
        /// </summary>
        [Display(Name = "关联试卷")]
        [Comment("关联试卷Id")]
        [Required]
        public long TestPaperId { get; set; }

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
