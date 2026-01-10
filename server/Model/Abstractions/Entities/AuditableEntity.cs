using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Model.Abstractions.Entities
{
    /// <summary>
    /// 可审计实体抽象类 (泛型) - 包含创建和修改时间及数据权限字段
    /// </summary>
    /// <typeparam name="TKey">主键类型</typeparam>
    [Comment("可审计实体基类")]
    [Index(nameof(CreatedTime), Name = "IX_CreatedTime")]
    [Index(nameof(CreateId), Name = "IX_CreateId")]
    [Index(nameof(OrgId), Name = "IX_OrgId")]
    public abstract class AuditableEntity<TKey> : Entity<TKey>, IAuditableEntity, IDataScoped
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public virtual DateTime CreatedTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 创建人用户名
        /// </summary>
        [Display(Name = "创建人")]
        [Comment("创建人")]
        public virtual string? CreatedBy { get; set; }

        /// <summary>
        /// 数据拥有者用户ID（用于行级权限控制）
        /// </summary>
        [Display(Name = "创建人ID")]
        [Comment("创建人ID（数据拥有者）")]
        public virtual int CreateId { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [Display(Name = "最后修改时间")]
        [Comment("最后修改时间")]
        public virtual DateTime? ModifiedTime { get; set; }

        /// <summary>
        /// 最后修改人用户名
        /// </summary>
        [Display(Name = "最后修改人")]
        [Comment("最后修改人")]
        public virtual string? ModifiedBy { get; set; }

        /// <summary>
        /// 组织ID（预留字段，用于未来组织级数据权限控制）
        /// </summary>
        [Display(Name = "组织ID")]
        [Comment("组织ID（预留）")]
        public virtual long? OrgId { get; set; }
    }

    /// <summary>
    /// 可审计实体抽象类 (默认 long)
    /// </summary>
    public abstract class AuditableEntity : AuditableEntity<long>
    {
    }
}
