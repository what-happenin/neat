using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Domain.Abstractions.Entities;

namespace Domain.Entities.DataOrg
{
    [Table("RefineTemplateGroup", Schema = "dataorg")]
    [Comment("智能精炼 - 模板分组")]
    [Index(nameof(SortOrder))]
    public class RefineTemplateGroup : FullAuditableEntity
    {
        [Required]
        [StringLength(64)]
        [Comment("分组名称")]
        public string Name { get; set; } = string.Empty;

        [StringLength(256)]
        [Comment("分组描述")]
        public string? Description { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Comment("是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序")]
        public int SortOrder { get; set; } = 0;

        public ICollection<RefineTemplate>? Templates { get; set; }
    }
}
