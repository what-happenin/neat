using System;
using System.ComponentModel.DataAnnotations;
using Model.Models.Learning.Enums;

namespace Model.ViewModels.Learning
{
    /// <summary>
    /// 课程（显示）DTO
    /// 说明：用于管理端/客户端统一输出课程信息；不做树形封装。
    /// </summary>
    public class CourseDto : CourseReqDto
    {
        /// <summary>
        /// 课程ID
        /// </summary>
        [Display(Name = "课程ID")]
        public long Id { get; set; }

        /// <summary>
        /// 分类名称（仅显示）
        /// </summary>
        [Display(Name = "课程分类")]
        public string? CategoryName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }
    }

    /// <summary>
    /// 课程（编辑/新增）DTO
    /// 说明：供新增/修改/Patch 使用；字段与实体保持语义一致，但不包含 Id/CreatedTime 等只读字段。
    /// </summary>
    public class CourseReqDto
    {
        #region 基础信息
        [Display(Name = "课程名称")]
        [Required(ErrorMessage = "请输入课程名称")]
        [StringLength(200, ErrorMessage = "课程名称长度不能超过200个字符")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "课程编码")]
        [StringLength(50, ErrorMessage = "课程编码长度不能超过50个字符")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "课程描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        [Display(Name = "课程简介")]
        [StringLength(500)]
        public string? Summary { get; set; }

        [Display(Name = "封面图片")]
        [StringLength(512)]
        public string? Cover { get; set; }

        [Display(Name = "课程标签")]
        [StringLength(500)]
        public string? Tags { get; set; }
        #endregion

        #region 课程属性
        [Display(Name = "课程类型 公开课程:1 私有课程:2")]
        public CourseType Type { get; set; } = CourseType.Public;

        [Display(Name = "课程难度级别 初级:1 中级:2 高级:3 专家级:4")]
        public CourseLevel? Level { get; set; } = Model.Models.Learning.Enums.CourseLevel.Beginner;

        [Display(Name = "课程状态 草稿:0 已发布:1 已归档:2 已暂停:3")]
        public Model.Models.Learning.Enums.CourseStatus Status { get; set; } = Model.Models.Learning.Enums.CourseStatus.Draft;

        [Display(Name = "是否启用")]
        public bool IsActive { get; set; }

        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        [Display(Name = "是否推荐")]
        public bool IsRecommended { get; set; } = false;

        [Display(Name = "是否热门")]
        public bool IsHot { get; set; } = false;
        #endregion

        #region 商业信息
        [Display(Name = "课程价格")]
        public decimal? Price { get; set; } = 0;

        [Display(Name = "原价")]
        public decimal? OriginalPrice { get; set; }

        [Display(Name = "是否免费")]
        public bool IsFree { get; set; } = false;

        [Display(Name = "最大学员数量")]
        public int? MaxStudents { get; set; }

        [Display(Name = "当前学员数量")]
        public int CurrentStudents { get; set; } = 0;
        #endregion

        #region 时间信息
        [Display(Name = "预计学习时长")]
        public int? EstimatedHours { get; set; } = 0;

        [Display(Name = "课程开始时间")]
        public DateTime? StartTime { get; set; }

        [Display(Name = "课程结束时间")]
        public DateTime? EndTime { get; set; }

        [Display(Name = "报名截止时间")]
        public DateTime? RegistrationDeadline { get; set; }
        #endregion

        #region 统计信息
        [Display(Name = "课程评分")]
        public decimal? Rating { get; set; } = 0;

        [Display(Name = "评价数量")]
        public int ReviewCount { get; set; } = 0;

        [Display(Name = "浏览次数")]
        public int ViewCount { get; set; } = 0;

        [Display(Name = "收藏次数")]
        public int FavoriteCount { get; set; } = 0;
        #endregion

        #region 关联信息
        [Display(Name = "主讲师")]
        public long? InstructorId { get; set; }

        [Display(Name = "课程分类")]
        public long? CategoryId { get; set; }

        [Display(Name = "所属机构")]
        public long? OrganizationId { get; set; }
        #endregion
    }

    /// <summary>
    /// 课程查询参数（对象化）
    /// </summary>
    public class CourseParameter : BaseParameter
    {
        /// <summary>
        /// 限制数量
        /// </summary>
        public int Limit { get; set; } = 20;

        /// <summary>
        /// 分类ID（可空）
        /// </summary>
        public long? CategoryId { get; set; }

        /// <summary>
        /// 是否启用（可空）
        /// </summary>
        public bool? IsActive { get; set; }

        // /// <summary>
        // /// 课程状态（可空）
        // /// </summary>
        // public new CourseStatus? Status { get; set; }
        
    }
}

