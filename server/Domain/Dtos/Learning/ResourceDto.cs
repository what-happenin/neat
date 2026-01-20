using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Domain.Enums.Learning;
using Domain.Entities.Learning;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Learning
{
    /// <summary>
    /// 课程资源（显示）DTO
    /// 说明：用于管理端/客户端统一输出资源信息。
    /// </summary>
    public class ResourceDto : ResourceReqDto
    {
        /// <summary>
        /// 资源ID
        /// </summary>
        [Display(Name = "资源ID")]
        public long Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [Display(Name = "修改时间")]
        public DateTime? ModifiedTime { get; set; }

        /// <summary>
        /// 所属课程（展示用，逗号样式分隔，如：课程A、课程B）
        /// </summary>
        [Display(Name = "所属课程")]
        public string? CourseNames { get; set; }
    }

    /// <summary>
    /// 课程资源（编辑/新增）DTO
    /// 说明：供新增/修改/Patch 使用；字段与实体保持语义一致，但不包含 Id/CreatedTime 等只读字段。
    /// </summary>
    public class ResourceReqDto
    {
        /// <summary>
        /// 资源名称
        /// </summary>
        [Display(Name = "资源名称")]
        [Required(ErrorMessage = "请输入资源名称")]
        [StringLength(200, ErrorMessage = "资源名称长度不能超过200个字符")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 资源内容/描述
        /// </summary>
        [Display(Name = "资源内容")]
        [StringLength(int.MaxValue)]
        public string? Content { get; set; }

        /// <summary>
        /// 资源类型（1=文档 2=视频 3=图片 4=音频 5=压缩包 6=代码 7=其他）
        /// </summary>
        [Display(Name = "资源类型")]
        [Required(ErrorMessage = "请选择资源类型")]
        public ResourceType ResourceType { get; set; } = ResourceType.Document;

        /// <summary>
        /// 资源URL
        /// </summary>
        [Display(Name = "资源URL")]
        [StringLength(500)]
        public string? Url { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        [Display(Name = "文件路径")]
        [StringLength(500)]
        public string? FilePath { get; set; }

        /// <summary>
        /// 文件大小（字节）
        /// </summary>
        [Display(Name = "文件大小")]
        [Range(0, long.MaxValue)]
        public long FileSize { get; set; } = 0;

        /// <summary>
        /// 浏览量
        /// </summary>
        public int PageView { get; set; } = 0;

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序号")]
        [Range(0, int.MaxValue)]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 关联课程ID集合（可空，支持多选）
        /// </summary>
        public List<long>? CourseIds { get; set; }
    }

    /// <summary>
    /// 课程资源查询参数（对象化）
    /// </summary>
    public class ResourceParameter : BaseParameter
    {
        /// <summary>
        /// 限制数量
        /// </summary>
        public int Limit { get; set; } = 20;

        /// <summary>
        /// 资源类型（可空）
        /// </summary>
        public ResourceType? ResourceType { get; set; }

        /// <summary>
        /// 指定所属课程（单选筛选，null=全部）
        /// </summary>
        public long? CourseId { get; set; }

        /// <summary>
        /// 启用状态筛选（true=启用，false=禁用，null=全部）
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
