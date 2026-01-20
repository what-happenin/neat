
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.System;
using Microsoft.EntityFrameworkCore;



namespace Domain.Entities.System
{
    /// <summary>
    /// 平台地址信息表 - 实训平台的网络地址配置
    /// </summary>
    [Comment("平台地址信息")]
    [Index(nameof(PlatformId))]
    [Index(nameof(AddressType))]
    [Index(nameof(IsActive))]
    [Index(nameof(SortOrder))]
    public class PlatformAddress : FullAuditableEntity
    {
        /// <summary>
        /// 地址类型
        /// </summary>
        [Display(Name = "地址类型")]
        [Comment("地址类型")]
        [Required]
        public AddressEnums AddressType { get; set; }

        /// <summary>
        /// 地址名称
        /// </summary>
        [Display(Name = "地址名称")]
        [Comment("地址名称")]
        [Required]
        [StringLength(200)]
        public required string Name { get; set; }

        /// <summary>
        /// 地址标题
        /// </summary>
        [Display(Name = "地址标题")]
        [Comment("地址标题")]
        [StringLength(500)]
        public string? Title { get; set; }

        /// <summary>
        /// 详细地址URL
        /// </summary>
        [Display(Name = "地址URL")]
        [Comment("地址URL")]
        [Required]
        [StringLength(2000)]
        public required string Url { get; set; }

        /// <summary>
        /// 根域名地址ID（用于地址继承和关联）
        /// </summary>
        [Display(Name = "根域名ID")]
        [Comment("根域名ID")]
        public long? RootAddressId { get; set; }

        /// <summary>
        /// 实训平台ID - 外键
        /// </summary>
        [Display(Name = "实训平台")]
        [Comment("实训平台ID")]
        [Required]
        public long PlatformId { get; set; }

        /// <summary>
        /// 排序序号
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
        /// 备注信息
        /// </summary>
        [Display(Name = "备注")]
        [Comment("备注")]
        [StringLength(1000)]
        public string? Remarks { get; set; }

        #region 导航属性

        /// <summary>
        /// 关联的实训平台
        /// </summary>
        [ForeignKey(nameof(PlatformId))]
        public virtual Platform? Platform { get; set; }

        /// <summary>
        /// 根域名地址（自关联）
        /// </summary>
        [ForeignKey(nameof(RootAddressId))]
        public virtual PlatformAddress? RootAddress { get; set; }

        /// <summary>
        /// 子地址列表（自关联）
        /// </summary>
        public virtual ICollection<PlatformAddress> ChildAddresses { get; set; } = new List<PlatformAddress>();

        #endregion
    }
}
