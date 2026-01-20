using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.DataOrg.SmartRefine
{
    public class TemplateDto : TemplateReqDto
    {
        [Display(Name = "ID")]
        public long Id { get; set; }
        
        [Display(Name = "分组名称")]
        public string? GroupName { get; set; }

        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        [Display(Name = "修改时间")]
        public DateTime? ModifiedTime { get; set; }

        [Display(Name = "文件名")]
        public string? FileName { get; set; }

        [Display(Name = "下载链接")]
        public string? Url { get; set; }

        [global::System.Text.Json.Serialization.JsonIgnore]
        public string? Path { get; set; }
    }

    public class TemplateReqDto
    {
        [Display(Name = "分组ID")]
        public long? GroupId { get; set; }

        [Display(Name = "模板文件资产ID")]
        public long? TemplateFileId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "模板名称")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "模板描述")]
        public string? Description { get; set; }

        [Display(Name = "提示词内容")]
        public string? PromptContent { get; set; }

        [Display(Name = "示例数据")]
        public string? ExampleData { get; set; }

        [Display(Name = "结果结构定义")]
        public string? ResultSchema { get; set; }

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

    public class TemplateParameter : BaseParameter
    {
        public long? GroupId { get; set; }
        public bool? IsActive { get; set; }
    }
}
