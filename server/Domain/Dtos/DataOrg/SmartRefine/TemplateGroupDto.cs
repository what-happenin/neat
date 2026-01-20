using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.DataOrg.SmartRefine
{
    public class TemplateGroupDto : TemplateGroupReqDto
    {
        [Display(Name = "ID")]
        public long Id { get; set; }
        
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }
    }

    public class TemplateGroupReqDto
    {
        [Required]
        [StringLength(64)]
        [Display(Name = "分组名称")]
        public string Name { get; set; } = string.Empty;

        [StringLength(256)]
        [Display(Name = "分组描述")]
        public string? Description { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;
    }

    public class TemplateGroupParameter : BaseParameter
    {
        public bool? IsActive { get; set; }
        public string? Keyword { get; set; }
    }
}
