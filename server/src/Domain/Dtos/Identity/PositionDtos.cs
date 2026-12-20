using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Identity
{
    /// <summary>
    /// 岗位表（显示）DTO
    /// </summary>
    public class PositionDto : PositionReqDto
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [Display(Name = "主键ID")]
        public long Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 最后修改时间（更新时间）
        /// </summary>
        [Display(Name = "最后修改时间")]
        public DateTime? ModifiedTime { get; set; }
    }

    /// <summary>
    /// 岗位（新增/修改）DTO
    /// </summary>
    public class PositionReqDto
    {

        /// <summary>
        /// 岗位名称
        /// </summary>
        [Display(Name = "岗位名称")]
        [Required(ErrorMessage = "岗位名称不能为空")]
        [StringLength(100, ErrorMessage = "岗位名称长度不能超过100个字符")]
        public string? Name { get; set; } = string.Empty;

        /// <summary>
        /// 岗位编码（建议唯一）
        /// </summary>
        [Display(Name = "岗位编码")]
        [StringLength(50, ErrorMessage = "岗位编码长度不能超过50个字符")]
        public string? Code { get; set; } = string.Empty;

        /// <summary>
        /// 岗位描述
        /// </summary>
        [Display(Name = "岗位描述")]
        [StringLength(500, ErrorMessage = "岗位描述长度不能超过500个字符")]
        public string? Description { get; set; } = string.Empty;

        /// <summary>
        /// 显示排序
        /// </summary>
        [Display(Name = "显示排序")]
        [Required]
        // 注：值类型字段默认注值为 default(0/false)。若 0 有业务含义（如 Status=0 表示禁用），请将该字段改为可空类型（int?/bool?）避免新建时误带默认值
        public int SortOrder { get; set; } = default;

        /// <summary>
        /// 状态（新增默认启用）
        /// </summary>
        [Display(Name = "状态")]
        [Required]
        // 新建岗位默认启用；如需默认停用请改为 default(false)（反直觉，不建议）
        public bool IsActive { get; set; } = true;
    }

    /// <summary>
    /// 岗位表查询参数
    /// </summary>
    public class PositionParameter : BaseParameter
    {
        /// <summary>
        /// 选项数量上限（仅 Options 接口使用）
        /// </summary>
        public int Limit { get; set; } = 1000;

        /// <summary>
        /// 岗位名称（string 字段支持精确查询，与 Keyword 模糊搜索互补）
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 岗位编码（string 字段支持精确查询，与 Keyword 模糊搜索互补）
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 岗位描述（string 字段支持精确查询，与 Keyword 模糊搜索互补）
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 显示排序
        /// </summary>
        public int SortOrder { get; set; }
    }
}
