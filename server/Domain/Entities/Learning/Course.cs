using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;  
using Domain.Abstractions.Entities;
using Domain.Enums.Learning;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Learning
{
    /// <summary>
    /// 课程
    /// </summary>
    [Comment("课程表")]
    [Index(nameof(Code), IsUnique = true, Name = "IX_Course_Code_Unique")]
    [Index(nameof(CategoryId), Name = "IX_Course_CategoryId")]
    [Index(nameof(Status), nameof(IsActive), Name = "IX_Course_Status_IsActive")]
    public class Course : FullAuditableEntity
    {
        #region 基础信息
        /// <summary>
        /// 课程名称
        /// </summary>
        [Display(Name = "课程名称")]
        [Comment("课程名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 课程编码 - 唯一标识
        /// </summary>
        [Display(Name = "课程编码")]
        [Comment("课程编码 - 唯一标识")]
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 课程描述
        /// </summary>
        [Display(Name = "课程描述")]
        [Comment("课程描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 课程简介
        /// </summary>
        [Display(Name = "课程简介")]
        [Comment("课程简介")]
        [StringLength(500)]
        public string? Summary { get; set; }

        /// <summary>
        /// 封面图片
        /// </summary>
        [Display(Name = "封面图片")]
        [Comment("课程封面图片URL")]
        [StringLength(512)]
        public string? Cover { get; set; }

        /// <summary>
        /// 课程标签（JSON格式）
        /// </summary>
        [Display(Name = "课程标签")]
        [Comment("课程标签（JSON格式）")]
        [StringLength(500)]
        public string? Tags { get; set; }
        #endregion

        #region 课程属性
        /// <summary>
        /// 课程类型：1、公开课程  2、私有课程
        /// </summary>  
        [Display(Name = "课程类型 公开课程:1 私有课程:2")]
        [Comment("课程类型 1=公开 2=私有")]
        public CourseType Type { get; set; } = CourseType.Public;

        /// <summary>
        /// 课程难度级别
        /// </summary>  
        [Display(Name = "课程难度级别 初级:1 中级:2 高级:3 专家级:4")]
        [Comment("课程难度级别 1=初级 2=中级 3=高级 4=专家级")]
        public CourseLevel? Level { get; set; } = CourseLevel.Beginner;

        /// <summary>
        /// 课程状态
        /// </summary>
        [Display(Name = "课程状态 草稿:0 已发布:1 已归档:2 已暂停:3")]
        [Comment("课程状态 0=草稿 1=已发布 2=已归档 3=已暂停")]
        public CourseStatus Status { get; set; } = CourseStatus.Draft;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Comment("课程是否启用")] 
        public bool IsActive { get; set; }

        /// <summary>
        /// 顺序
        /// </summary>
        [Display(Name = "排序")]
        [Comment("课程排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否推荐
        /// </summary>
        [Display(Name = "是否推荐")]
        [Comment("课程是否推荐")]
        public bool IsRecommended { get; set; } = false;

        /// <summary>
        /// 是否热门
        /// </summary>
        [Display(Name = "是否热门")]
        [Comment("课程是否热门")]
        public bool IsHot { get; set; } = false;
        #endregion

        #region 商业信息
        /// <summary>
        /// 课程价格
        /// </summary>
        [Display(Name = "课程价格")]
        [Comment("课程价格")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; } = 0;

        /// <summary>
        /// 原价
        /// </summary>
        [Display(Name = "原价")]
        [Comment("课程原价")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? OriginalPrice { get; set; }

        /// <summary>
        /// 是否免费
        /// </summary>
        [Display(Name = "是否免费")]
        [Comment("课程是否免费")]
        public bool IsFree { get; set; } = false;

        /// <summary>
        /// 最大学员数量
        /// </summary>
        [Display(Name = "最大学员数量")]
        [Comment("课程最大学员数量")]
        public int? MaxStudents { get; set; }

        /// <summary>
        /// 当前学员数量
        /// </summary>
        [Display(Name = "当前学员数量")]
        [Comment("课程当前学员数量")]
        public int CurrentStudents { get; set; } = 0;
        #endregion

        #region 时间信息
        /// <summary>
        /// 预计学习时长（小时）
        /// </summary>
        [Display(Name = "预计学习时长")]
        [Comment("课程预计学习时长（小时）")]
        public int? EstimatedHours { get; set; } = 0;

        /// <summary>
        /// 课程开始时间
        /// </summary>
        [Display(Name = "课程开始时间")]
        [Comment("课程开始时间")]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 课程结束时间
        /// </summary>
        [Display(Name = "课程结束时间")]
        [Comment("课程结束时间")]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 报名截止时间
        /// </summary>
        [Display(Name = "报名截止时间")]
        [Comment("课程报名截止时间")]
        public DateTime? RegistrationDeadline { get; set; }
        #endregion

        #region 统计信息
        /// <summary>
        /// 课程评分
        /// </summary>
        [Display(Name = "课程评分")]
        [Comment("课程评分")]
        [Column(TypeName = "decimal(3,2)")]
        public decimal? Rating { get; set; } = 0;

        /// <summary>
        /// 评价数量
        /// </summary>
        [Display(Name = "评价数量")]
        [Comment("课程评价数量")]
        public int ReviewCount { get; set; } = 0;

        /// <summary>
        /// 浏览次数
        /// </summary>
        [Display(Name = "浏览次数")]
        [Comment("课程浏览次数")]
        public int ViewCount { get; set; } = 0;

        /// <summary>
        /// 收藏次数
        /// </summary>
        [Display(Name = "收藏次数")]
        [Comment("课程收藏次数")]
        public int FavoriteCount { get; set; } = 0;
        #endregion

        #region 关联信息
        /// <summary>
        /// 主讲师ID
        /// </summary>
        [Display(Name = "主讲师")]
        [Comment("课程主讲师ID")]
        public long? InstructorId { get; set; }

        /// <summary>
        /// 课程分类ID
        /// </summary>
        [Display(Name = "课程分类")]
        [Comment("课程分类ID")]
        public long? CategoryId { get; set; }

        /// <summary>
        /// 机构ID
        /// </summary>
        [Display(Name = "所属机构")]
        [Comment("课程所属机构ID")]
        public long? OrganizationId { get; set; }
        #endregion
    }
}
