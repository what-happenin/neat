using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Domain.Abstractions.Entities
{
    /// <summary>
    /// 完整审计实体抽象类 (泛型) - 包含创建时间、修改时间和软删除
    /// </summary>
    /// <typeparam name="TKey">主键类型</typeparam>
    [Comment("完整审计实体基类")]
    [Index(nameof(IsDeleted), Name = "IX_IsDeleted")]
    public abstract class FullAuditableEntity<TKey> : AuditableEntity<TKey>, ISoftDeletable
    {
        /// <summary>
        /// 是否已删除
        /// </summary>
        [Display(Name = "是否已删除")]
        [Comment("是否已删除")]
        public virtual bool IsDeleted { get; set; } = false;

        /// <summary>
        /// 删除时间
        /// </summary>
        [Display(Name = "删除时间")]
        [Comment("删除时间")]
        public virtual DateTime? DeletedTime { get; set; }
    }

    /// <summary>
    /// 完整审计实体抽象类 (默认 long)
    /// </summary>
    public abstract class FullAuditableEntity : FullAuditableEntity<long>
    {
    }
}
