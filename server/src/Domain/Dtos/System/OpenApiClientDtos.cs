using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 开放平台客户端（显示）DTO
    /// 说明：面向管理端返回的客户端凭据信息（不包含敏感字段）。
    /// </summary>
    public class OpenApiClientDto : OpenApiClientReqDto
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [Display(Name = "应用ID")]
        public long Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }
    }

    /// <summary>
    /// 开放平台客户端（新增/修改）DTO
    /// 说明：用于新增、修改与Patch操作；不包含只读字段。
    /// </summary>
    public class OpenApiClientReqDto
    {
        [Display(Name = "应用名称")]
        [Required]
        [StringLength(200, ErrorMessage = "名称长度不能超过200个字符")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "应用Key")]
        [Required]
        [StringLength(100, ErrorMessage = "AppKey 长度不能超过100个字符")]
        public string AppKey { get; set; } = string.Empty;

        [Display(Name = "应用密钥")]
        [Required]
        [StringLength(512, ErrorMessage = "AppSecret 长度不能超过512个字符")]
        public string AppSecret { get; set; } = string.Empty;

        [Display(Name = "权限范围")]
        [StringLength(500, ErrorMessage = "权限范围长度不能超过500个字符")]
        public string? Permissions { get; set; }

        [Display(Name = "拥有者用户ID")]
        public int? OwnerUserId { get; set; }

        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "每分钟限流次数")]
        public int? RateLimitPerMinute { get; set; }

        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        [Display(Name = "备注")]
        [StringLength(500, ErrorMessage = "备注长度不能超过500个字符")]
        public string? Remark { get; set; }
    }

    /// <summary>
    /// 开放平台客户端查询参数
    /// 说明：对象化查询参数，支持与分页参数组合使用。
    /// </summary>
    public class OpenApiClientParameter : BaseParameter
    {
        /// <summary>
        /// 是否启用（筛选）
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// 拥有者用户ID（筛选）
        /// </summary>
        public int? OwnerUserId { get; set; }

        /// <summary>
        /// 选项数量上限（仅 Options 接口使用）
        /// </summary>
        public int Limit { get; set; } = 1000;
    }
}