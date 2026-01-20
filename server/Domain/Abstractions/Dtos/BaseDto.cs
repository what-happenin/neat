using System.ComponentModel.DataAnnotations;

namespace Domain.Abstractions.Dtos
{
    /// <summary>
    /// 基础DTO (泛型)
    /// </summary>
    /// <typeparam name="TKey">主键类型</typeparam>
    public abstract class BaseDto<TKey>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [Display(Name = "主键ID")]
        public TKey Id { get; set; } = default!;
    }

    /// <summary>
    /// 基础DTO (默认 long)
    /// </summary>
    public abstract class BaseDto : BaseDto<long>
    {
    }

    /// <summary>
    /// 可审计DTO (泛型)
    /// </summary>
    /// <typeparam name="TKey">主键类型</typeparam>
    public abstract class BaseAuditableDto<TKey> : BaseDto<TKey>
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [Display(Name = "最后修改时间")]
        public DateTime? ModifiedTime { get; set; }

        /// <summary>
        /// 最后修改人
        /// </summary>
        [Display(Name = "最后修改人")]
        public string? ModifiedBy { get; set; }
    }

    /// <summary>
    /// 可审计DTO (默认 long)
    /// </summary>
    public abstract class BaseAuditableDto : BaseAuditableDto<long>
    {
    }
}
