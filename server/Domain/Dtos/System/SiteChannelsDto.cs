using System.ComponentModel.DataAnnotations;
using Domain.Enums.System;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 站点频道(显示)
    /// </summary>
    public class SiteChannelsDto : SiteChannelsEditDto
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        public int Id { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime? CreatedTime { get; set; }
    }

    /// <summary>
    /// 站点频道(编辑)
    /// </summary>
    public class SiteChannelsEditDto
    {
        /// <summary>
        /// 所属站点ID
        /// </summary>
        [Display(Name = "所属站点")]
        public int SiteId { get; set; }

        /// <summary>
        /// 频道名称
        /// </summary>
        [Display(Name = "频道名称")]
        [Required(ErrorMessage = "{0}不可为空")]
        [MaxLength(128, ErrorMessage = "{0}不可超出{1}字符")]
        public string? Name { get; set; }

        /// <summary>
        /// 频道标题
        /// </summary>
        [Display(Name = "频道标题")]
        [Required(ErrorMessage = "{0}不可为空")]
        [MaxLength(128, ErrorMessage = "{0}不可超出{1}字符")]
        public string? Title { get; set; }

        /// <summary>
        /// 是否开启评论
        /// </summary>
        [Display(Name = "是否开启评论")]
        public bool IsComment { get; set; } = false;

        /// <summary>
        /// 是否开启相册
        /// </summary>
        [Display(Name = "是否开启相册")]
        public bool IsAlbum { get; set; } = false;

        /// <summary>
        /// 是否开启附件
        /// </summary>
        [Display(Name = "是否开启附件")]
        public bool IsAttach { get; set; } = false;

        /// <summary>
        /// 是否允许投稿
        /// </summary>
        [Display(Name = "是否允许投稿")]
        public bool IsContribute { get; set; } = false;

        /// <summary>
        /// 排序值 - 数值越小越靠前
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 99;

        /// <summary>
        /// 启用状态
        /// </summary>
        [Display(Name = "状态")]
        public EnableStatus Status { get; set; } = EnableStatus.Enabled;


        /// <summary>
        /// 字段列表
        /// </summary>
        public ICollection<SiteChannelFieldsDto> Fields { get; set; } = new List<SiteChannelFieldsDto>();
    }
}
