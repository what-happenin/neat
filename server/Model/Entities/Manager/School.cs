using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Entities.Member.Enums;
using Microsoft.EntityFrameworkCore;

namespace Model.Entities.Manager
{
    /// <summary>
    /// 学校信息实体
    /// </summary>
    [Comment("学校信息")]
    [Index(nameof(Code))]
    [Index(nameof(Status))]
    [Index(nameof(IsActive))]
    public class School : FullAuditableEntity
    {
        /// <summary>
        /// 学校名称
        /// </summary>
        [Display(Name = "学校名称")]
        [Comment("学校名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 学校简称
        /// </summary>
        [Display(Name = "学校简称")]
        [Comment("学校简称")]
        [StringLength(100)]
        public string? ShortName { get; set; }

        /// <summary>
        /// 学校编码 - 唯一标识
        /// </summary>
        [Display(Name = "学校编码")]
        [Comment("学校编码")]
        [StringLength(50)]
        public string? Code { get; set; }

        /// <summary>
        /// 学校类型
        /// </summary>
        [Display(Name = "学校类型")]
        [Comment("学校类型")]
        public SchoolType Type { get; set; } = SchoolType.University;

        /// <summary>
        /// 学校状态
        /// </summary>
        [Display(Name = "学校状态")]
        [Comment("学校状态")]
        public SchoolStatus Status { get; set; } = SchoolStatus.Active;

        /// <summary>
        /// 学校地址
        /// </summary>
        [Display(Name = "学校地址")]
        [Comment("学校地址")]
        [StringLength(500)]
        public string? Address { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        [Comment("联系电话")]
        [StringLength(20)]
        public string? Phone { get; set; }

        /// <summary>
        /// 学校网站
        /// </summary>
        [Display(Name = "学校网站")]
        [Comment("学校网站")]
        [StringLength(200)]
        public string? Website { get; set; }

        /// <summary>
        /// 学校描述
        /// </summary>
        [Display(Name = "学校描述")]
        [Comment("学校描述")]
        public string? Description { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Comment("是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 授权到期时间
        /// </summary>
        [Display(Name = "授权到期时间")]
        [Comment("授权到期时间")]
        public DateTime? ExpiredTime { get; set; }

        /// <summary>
        /// 最大用户数量
        /// </summary>
        [Display(Name = "最大用户数量")]
        [Comment("最大用户数量")]
        public int MaxUsers { get; set; } = 1000;

        /// <summary>
        /// 当前用户数量
        /// </summary>
        [Display(Name = "当前用户数量")]
        public int CurrentUsers { get; set; } = 0;

        /// <summary>
        /// 是否需要审核帖子
        /// </summary>
        [Display(Name = "是否需要审核帖子")]
        public bool RequirePostAudit { get; set; } = false;

        /// <summary>
        /// 是否显示直播配置
        /// </summary>
        [Display(Name = "是否显示直播配置")]
        public bool ShowLiveStream { get; set; } = true;

        /// <summary>
        /// 授权课程ID列表(JSON格式)
        /// </summary>
        [Display(Name = "授权课程")]
        public string? AuthorizedCourseIds { get; set; }

        /// <summary>
        /// 是否启用多语言
        /// </summary>
        [Display(Name = "是否启用多语言")]
        public bool EnableMultiLanguage { get; set; } = false;

        /// <summary>
        /// 是否可访问实时数据版
        /// </summary>
        [Display(Name = "可访问实时数据版")]
        public bool CanAccessRealTimeData { get; set; } = false;

        /// <summary>
        /// 学校版本
        /// </summary>
        [Display(Name = "学校版本")]
        public SchoolEdition Edition { get; set; } = SchoolEdition.Free;

        /// <summary>
        /// 语言版本
        /// </summary>
        [Display(Name = "语言版本")]
        public SchoolLanguage Language { get; set; } = SchoolLanguage.Chinese;

        /// <summary>
        /// 课程导航页模板
        /// </summary>
        [Display(Name = "课程导航模板")]
        public CourseNavTemplate CourseNavTemplate { get; set; } = CourseNavTemplate.NotConfigured;

        /// <summary>
        /// 是否启用实训AI功能
        /// </summary>
        [Display(Name = "启用实训AI")]
        public bool IsTrainingAIEnabled { get; set; } = false;

        /// <summary>
        /// 学校LOGO
        /// </summary>
        [Display(Name = "学校LOGO")]
        [StringLength(512)]
        public string? Logo { get; set; }

        /// <summary>
        /// 学校封面图
        /// </summary>
        [Display(Name = "学校封面")]
        [StringLength(512)]
        public string? Cover { get; set; }

        /// <summary>
        /// 联系邮箱
        /// </summary>
        [Display(Name = "联系邮箱")]
        [StringLength(100)]
        [EmailAddress]
        public string? Email { get; set; }

        /// <summary>
        /// 学校成立时间
        /// </summary>
        [Display(Name = "成立时间")]
        public DateTime? EstablishedTime { get; set; }

        /// <summary>
        /// 学校规模（学生人数）
        /// </summary>
        [Display(Name = "学校规模")]
        public int? StudentCount { get; set; }

        /// <summary>
        /// 教师人数
        /// </summary>
        [Display(Name = "教师人数")]
        public int? TeacherCount { get; set; }

        /// <summary>
        /// 扩展配置(JSON格式)
        /// </summary>
        [Display(Name = "扩展配置")]
        public string? ExtendedConfig { get; set; }
    }
}
