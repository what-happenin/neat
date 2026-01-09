using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Enums.Manager;
using Microsoft.EntityFrameworkCore;



namespace Model.Entities.Manager
{
    /// <summary>
    /// 班级信息实体
    /// </summary>
    [Comment("班级信息")]
    [Index(nameof(SchoolId))]
    [Index(nameof(Code))]
    [Index(nameof(Status))]
    [Index(nameof(IsActive))]
    public class ClassInfo : FullAuditableEntity
    {
        /// <summary>
        /// 班级名称
        /// </summary>
        [Display(Name = "班级名称")]
        [Comment("班级名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 班级编码 - 唯一标识
        /// </summary>
        [Display(Name = "班级编码")]
        [Comment("班级编码")]
        [StringLength(50)]
        public string? Code { get; set; }

        /// <summary>
        /// 班级类型
        /// </summary>
        [Display(Name = "班级类型")]
        [Comment("班级类型")]
        public ClassType Type { get; set; } = ClassType.Regular;

        /// <summary>
        /// 班级状态
        /// </summary>
        [Display(Name = "班级状态")]
        [Comment("班级状态")]
        public ClassStatus Status { get; set; } = ClassStatus.Active;

        /// <summary>
        /// 所属学校ID
        /// </summary>
        [Display(Name = "所属学校")]
        [Comment("所属学校ID")]
        [Required]
        public long SchoolId { get; set; }

        /// <summary>
        /// 班级描述
        /// </summary>
        [Display(Name = "班级描述")]
        [Comment("班级描述")]
        [StringLength(1000)]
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
        /// 是否限制直播功能
        /// </summary>
        [Display(Name = "限制直播功能")]
        [Comment("限制直播功能")]
        public bool IsLiveStreamRestricted { get; set; } = false;

        /// <summary>
        /// 是否显示题目正确答案
        /// </summary>
        [Display(Name = "显示正确答案")]
        [Comment("显示正确答案")]
        public bool IsShowCorrectAnswer { get; set; } = true;

        /// <summary>
        /// 是否启用实训AI功能
        /// </summary>
        [Display(Name = "启用实训AI")]
        [Comment("启用实训AI")]
        public bool IsTrainingAIEnabled { get; set; } = true;

        /// <summary>
        /// 授权到期时间
        /// </summary>
        [Display(Name = "授权到期时间")]
        [Comment("授权到期时间")]
        public DateTime? ExpiredTime { get; set; }

        /// <summary>
        /// 授权课程组ID列表(JSON格式)
        /// </summary>
        [Display(Name = "授权课程组")]
        [Comment("授权课程组ID列表")]
        [StringLength(2000)]
        public string? AuthorizedCourseGroupIds { get; set; }

        /// <summary>
        /// 最大学生数量
        /// </summary>
        [Display(Name = "最大学生数量")]
        public int? MaxStudents { get; set; }

        /// <summary>
        /// 当前学生数量
        /// </summary>
        [Display(Name = "当前学生数量")]
        public int CurrentStudents { get; set; } = 0;

        /// <summary>
        /// 班主任姓名
        /// </summary>
        [Display(Name = "班主任")]
        [StringLength(100)]
        public string? TeacherName { get; set; }
        

        /// <summary>
        /// 扩展配置(JSON格式)
        /// </summary>
        [Display(Name = "扩展配置")]
        public string? ExtendedConfig { get; set; }

        #region 导航属性

        /// <summary>
        /// 所属学校
        /// </summary>
        [ForeignKey(nameof(SchoolId))]
        public virtual School? School { get; set; }

        #endregion
    }
}
