using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 站点域名
    /// </summary>
    [Comment("站点域名")]
    [Index(nameof(SiteId))]
    [Index(nameof(Domain))]
    public class SiteDomains : AuditableEntity<int>
    {
        /// <summary>
        /// 所属站点ID
        /// </summary>
        [Display(Name = "所属站点")]
        [Comment("所属站点ID")]
        public int SiteId { get; set; }

        /// <summary>
        /// 站点域名
        /// </summary>
        [Display(Name = "站点域名")]
        [Comment("站点域名")]
        [Required]
        [StringLength(128)]
        public string? Domain { get; set; }

        /// <summary>
        /// 备注说明
        /// </summary>
        [Display(Name = "备注说明")]
        [Comment("备注说明")]
        [StringLength(512)]
        public string? Remark { get; set; }

        /// <summary>
        /// 站点信息
        /// </summary>
        [ForeignKey("SiteId")]
        public Sites? Site { get; set; }
    }
}
