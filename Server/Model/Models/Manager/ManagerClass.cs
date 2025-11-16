using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Manager.Enums;

namespace Model.Models.Manager
{
    /// <summary>
    /// 管理员班级关联表 - 管理员(教师/助教)与班级的多对多关系
    /// </summary>
    public class ManagerClass : FullAuditableEntity
    {
        /// <summary>
        /// 管理员ID
        /// </summary>
        [Display(Name = "管理员")]
        [Required]
        public long ManagerId { get; set; }

        /// <summary>
        /// 班级ID
        /// </summary>
        [Display(Name = "班级")]
        [Required]
        public long ClassId { get; set; }

        /// <summary>
        /// 角色ID - 在该班级中的角色(教师/助教等)
        /// </summary>
        [Display(Name = "角色")]
        [Required]
        public long RoleId { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 分配时间
        /// </summary>
        [Display(Name = "分配时间")]
        public DateTime? AssignedTime { get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        [Display(Name = "生效时间")]
        public DateTime? EffectiveTime { get; set; }

        /// <summary>
        /// 失效时间
        /// </summary>
        [Display(Name = "失效时间")]
        public DateTime? ExpiryTime { get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        [Display(Name = "备注")]
        [StringLength(500)]
        public string? Remarks { get; set; }

        #region 导航属性

        /// <summary>
        /// 关联的班级
        /// </summary>
        [ForeignKey(nameof(ClassId))]
        public virtual ClassInfo? Class { get; set; }

        // 注意: Manager 和 Role 的导航属性需要根据你的实际实体来定义
        // 这里先注释掉，等你确认 Manager 和 Role 实体的结构后再添加

        // /// <summary>
        // /// 关联的管理员
        // /// </summary>
        // [ForeignKey(nameof(ManagerId))]
        // public virtual Manager? Manager { get; set; }

        // /// <summary>
        // /// 关联的角色
        // /// </summary>
        // [ForeignKey(nameof(RoleId))]
        // public virtual Role? Role { get; set; }

        #endregion
    }
}
