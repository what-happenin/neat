using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 站点菜单(显示)
    /// </summary>
    public class SiteMenusDto : SiteMenusEditDto
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        public long Id { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        [Display(Name = "路径")]
        public string? Path { get; set; }

        /// <summary>
        /// 层级
        /// </summary>
        [Display(Name = "层级")]
        public int Level { get; set; }

        /// <summary>
        /// 子类列表
        /// </summary>
        public List<SiteMenusDto> Children { get; set; } = [];
    }

    /// <summary>
    /// 站点菜单(编辑)
    /// </summary>
    public class SiteMenusEditDto
    {
        /// <summary>
        /// 所属父类ID
        /// </summary>
        [Display(Name = "所属父类")]
        public long? ParentId { get; set; }

        /// <summary>
        /// 菜单标题
        /// </summary>
        [Display(Name = "菜单标题")]
        [Required(ErrorMessage = "{0}不可为空")]
        [MaxLength(128, ErrorMessage = "{0}不可超出{1}字符")]
        [MinLength(1, ErrorMessage = "{0}不可小于{1}字符")]
        public string? Name { get; set; }

        /// <summary>
        /// 菜单副标题
        /// </summary>
        [Display(Name = "菜单副标题")]
        [MaxLength(512, ErrorMessage = "{0}不可超出{1}字符")]
        public string? SubTitle { get; set; }

        /// <summary>
        /// 图标地址
        /// </summary>
        [Display(Name = "图标地址")]
        [MaxLength(512, ErrorMessage = "{0}不可超出{1}字符")]
        public string? IconUrl { get; set; }

        /// <summary>
        /// 链接地址
        /// </summary>
        [Display(Name = "链接地址")]
        [MaxLength(512, ErrorMessage = "{0}不可超出{1}字符")]
        public string? LinkUrl { get; set; }

        /// <summary>
        /// 排序数字
        /// </summary>
        [Display(Name = "排序数字")]
        public int SortOrder { get; set; } = 99;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 备注说明
        /// </summary>
        [Display(Name = "备注说明")]
        [MaxLength(512, ErrorMessage = "{0}不可超出{1}字符")]
        public string? Remark { get; set; }
    }
}
