using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Identity
{
    /// <summary>
    /// 岗位表（基础数据：企业内岗位/职位，如 开发工程师、HR 专员）
    /// </summary>
    /// <remarks>
    /// 独立底层数据，无业务关联外键；由代码生成器验证用（保留实体，周边代码为生成产物）。
    /// </remarks>
    [Comment("岗位表")]
    public class Position : FullAuditableEntity<long>
    {
        /// <summary>
        /// 岗位名称
        /// </summary>
        [Display(Name = "岗位名称")]
        [Comment("岗位名称")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 岗位编码（唯一）
        /// </summary>
        [Display(Name = "岗位编码")]
        [Comment("岗位编码")]
        [MaxLength(50)]
        public string? Code { get; set; }

        /// <summary>
        /// 岗位描述/职责说明
        /// </summary>
        [Display(Name = "岗位描述")]
        [Comment("岗位描述")]
        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// 显示排序（越小越靠前）
        /// </summary>
        [Display(Name = "显示排序")]
        [Comment("显示排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 状态（true 启用 / false 停用）
        /// </summary>
        [Display(Name = "状态")]
        [Comment("状态")]
        public bool IsActive { get; set; } = true;
    }
}
