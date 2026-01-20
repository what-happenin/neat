using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Domain.Abstractions.Entities;
using Domain.Entities.System;

namespace Domain.Entities.DataOrg
{
    [Table("RefineTemplate", Schema = "dataorg")]
    [Comment("智能精炼 - 模板")]
    [Index(nameof(GroupId))]
    [Index(nameof(SortOrder))]
    [Index(nameof(TemplateFileId))]
    public class RefineTemplate : FullAuditableEntity
    {
        [Comment("分组ID")]
        public long? GroupId { get; set; }

        [ForeignKey(nameof(GroupId))]
        public RefineTemplateGroup? Group { get; set; }

        [Comment("模板文件资产ID")]
        public long? TemplateFileId { get; set; }

        

        [Required, StringLength(100)]
        [Comment("模板名称")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Comment("模板描述")]
        public string? Description { get; set; }

        [Comment("提示词内容")]
        public string? PromptContent { get; set; }

        [Comment("示例数据")]
        public string? ExampleData { get; set; }

        [Comment("结果结构定义(JSON Schema)")]
        public string? ResultSchema { get; set; }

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


        [ForeignKey(nameof(TemplateFileId))]
        public FileAsset? TemplateFile { get; set; }
    }
}
