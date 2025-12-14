using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Model.Abstractions.Entities
{
    /// <summary>
    /// 可审计实体抽象类 - 包含创建和修改时间
    /// </summary>
    [Comment("可审计实体基类")]
    [Index(nameof(CreatedTime), Name = "IX_CreatedTime")]
    public abstract class AuditableEntity : Entity, IAuditableEntity
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public virtual DateTime CreatedTime { get; set; } = DateTime.Now;

        /// <summary>
        /// The user who created this entity.
        /// </summary>
        [Display(Name = "创建人")]
        [Comment("创建人")]
        public virtual string? CreatedBy { get; set; }

        /// <summary>
        /// The last time this entity was modified.
        /// </summary>
        [Display(Name = "最后修改时间")]
        [Comment("最后修改时间")]
        public virtual DateTime? ModifiedTime { get; set; }

        /// <summary>
        /// The user who modified this entity.
        /// </summary>
        [Display(Name = "最后修改人")]
        [Comment("最后修改人")]
        public virtual string? ModifiedBy { get; set; }
    }
}