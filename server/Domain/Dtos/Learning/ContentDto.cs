using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Domain.Enums.Learning;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Learning
{
    /// <summary>
    /// 章节内容（显示）DTO
    /// 说明：用于管理端/客户端统一输出内容信息，包含只读字段。
    /// </summary>
    public class ContentDto : ContentReqDto
    {
        /// <summary>
        /// 内容ID
        /// </summary>
        [Display(Name = "内容ID")]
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
        /// 所属章节名称（展示用）
        /// </summary>
        [Display(Name = "所属章节")]
        public string? ChapterName { get; set; }

        /// <summary>
        /// 所属课程ID（冗余展示，便于前端编辑预填）
        /// </summary>
        [Display(Name = "课程ID")]
        public long? CourseId { get; set; }
    }

    /// <summary>
    /// 章节内容（编辑/新增）DTO
    /// 说明：供新增/修改/Patch 使用；字段与实体保持语义一致，但不包含 Id/CreatedTime 等只读字段。
    /// </summary>
    public class ContentReqDto
    {
        /// <summary>
        /// 所属章节ID
        /// </summary>
        [Display(Name = "章节ID")]
        [Required(ErrorMessage = "请选择所属章节")]
        public long ChapterId { get; set; }

        /// <summary>
        /// 内容类型（1=视频 2=文档 3=音频 4=图片 5=测验 6=作业 7=讨论 11=实训任务）
        /// </summary>
        [Display(Name = "内容类型")]
        [Required(ErrorMessage = "请选择内容类型")]
        public ContentType ContentType { get; set; } = ContentType.Document;

        /// <summary>
        /// 标题
        /// </summary>
        [Display(Name = "标题")]
        [Required(ErrorMessage = "请输入标题")]
        [StringLength(200, ErrorMessage = "标题长度不能超过200个字符")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 描述
        /// </summary>
        [Display(Name = "描述")]
        [StringLength(1000, ErrorMessage = "描述长度不能超过1000个字符")]
        public string? Description { get; set; }

        /// <summary>
        /// 内容（富文本内容）
        /// </summary>
        [Display(Name = "内容")]
        public string? ContentData { get; set; }

        /// <summary>
        /// 附件信息（保存附件地址）
        /// </summary>
        [Display(Name = "附件信息")]
        [StringLength(500)]
        public string? Attachment { get; set; }

        /// <summary>
        /// 视频资源路径（保存视频地址）
        /// </summary>
        [Display(Name = "视频资源")]
        [StringLength(500)]
        public string? Video { get; set; }

        /// <summary>
        /// 外部资源URL（视频链接、文档链接等）
        /// </summary>
        [Display(Name = "资源链接")]
        [StringLength(500)]
        public string? ResourceUrl { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序号")]
        [Range(0, int.MaxValue, ErrorMessage = "排序号必须大于等于0")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否可选
        /// </summary>
        [Display(Name = "是否可选")]
        public bool IsOptional { get; set; } = false;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 预计完成时长（分钟）
        /// </summary>
        [Display(Name = "预计完成时长")]
        [Range(0, int.MaxValue, ErrorMessage = "预计完成时长必须大于等于0")]
        public int EstimatedMinutes { get; set; } = 0;

        /// <summary>
        /// 难度级别（1=简单 2=中等 3=困难）
        /// </summary>
        [Display(Name = "难度级别")]
        public DifficultyLevel? DifficultyLevel { get; set; }

        /// <summary>
        /// 完成条件（JSON格式存储完成规则）
        /// </summary>
        [Display(Name = "完成条件")]
        public string? CompletionCriteria { get; set; }

        /// <summary>
        /// 总分（适用于实训任务、测验等）
        /// </summary>
        [Display(Name = "总分")]
        [Range(0, 100, ErrorMessage = "总分必须大于等于0")]
        public decimal? TotalScore { get; set; }

        /// <summary>
        /// 及格分数
        /// </summary>
        [Display(Name = "及格分数")]
        [Range(0, 100, ErrorMessage = "及格分数必须大于等于0")]
        public decimal? PassScore { get; set; }

        /// <summary>
        /// 得分点配置（JSON格式存储得分点详情）
        /// </summary>
        [Display(Name = "得分点配置")]
        public string? ScorePoints { get; set; }

        /// <summary>
        /// 关联的内容ID（用于管理具体内容）
        /// </summary>
        [Display(Name = "关联内容ID")]
        public long? ContentId { get; set; }

        /// <summary>
        /// 任务类型（1=练习 2=操作 3=练习+操作）
        /// </summary>
        [Display(Name = "任务类型")]
        public TaskType? TaskType { get; set; }
    }

    /// <summary>
    /// 章节内容查询参数（对象化）
    /// </summary>
    public class ContentParameter : BaseParameter
    {
        /// <summary>
        /// 限制数量
        /// </summary>
        public int Limit { get; set; } = 20;

        /// <summary>
        /// 所属章节ID（可选）。当 IncludeChildren=true 时，表示过滤该节点及其子孙节点。
        /// </summary>
        public long? ChapterId { get; set; }

        /// <summary>
        /// 是否包含子孙章节（用于章节筛选）。true=包含；false=仅当前章节。
        /// </summary>
        public bool IncludeChildren { get; set; } = false;

        /// <summary>
        /// 课程ID（可选，用于限定章节范围与内容归属）
        /// </summary>
        public long? CourseId { get; set; }

        /// <summary>
        /// 内容类型（可空）
        /// </summary>
        public ContentType? ContentType { get; set; }

        /// <summary>
        /// 难度级别（可空）
        /// </summary>
        public DifficultyLevel? DifficultyLevel { get; set; }

        /// <summary>
        /// 启用状态筛选（true=启用，false=禁用，null=全部）
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// 是否可选筛选（true=可选，false=必选，null=全部）
        /// </summary>
        public bool? IsOptional { get; set; }
    }
}
