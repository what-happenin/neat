using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Manager
{
    /// <summary>
    /// 管理员信息
    /// </summary>
    [Comment("管理员信息")]
    [Index(nameof(UserId))]
    [Index(nameof(IsAudit))]
    [Index(nameof(IsSuperAdmin))]
    public class Managers : FullAuditableEntity<int>
    {
        /// <summary>
        /// 所属用户
        /// </summary>
        [Display(Name = "所属用户")]
        [Comment("所属用户ID")]
        public int UserId { get; set; }

        /// <summary>
        /// 会员头像
        /// </summary>
        [Display(Name = "头像")]
        [Comment("头像")]
        [StringLength(512)]
        public string? Avatar { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [Display(Name = "姓名")]
        [Comment("姓名")]
        [StringLength(30)]
        public string? RealName { get; set; }

        /// <summary>
        /// 启用发布审核
        /// </summary>
        [Display(Name = "启用发布审核")]
        [Comment("启用发布审核")]
        public byte IsAudit { get; set; } = 0;

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        [Obsolete("已过时")]

        public DateTime AddTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 是否超级管理员
        /// </summary>
        [Display(Name = "是否超级管理员")]
        [Comment("是否超级管理员")]
        public bool IsSuperAdmin { get; set; } = false;

        /// <summary>
        /// 管理员编码
        /// </summary>
        [Display(Name = "管理员编码")]
        [Comment("管理员编码")]
        [StringLength(30)]
        public string ManagerCode { get; set; } = string.Empty;

        


        /// <summary>
        /// 用户信息
        /// </summary>
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
    }
}
