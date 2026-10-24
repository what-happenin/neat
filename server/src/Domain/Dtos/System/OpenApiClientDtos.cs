using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 开放平台客户端（显示）DTO
    /// 说明：面向管理端返回的客户端凭据信息。独立于 ReqDto 声明，**故意不包含 AppSecret**，
    /// 保证列表/详情任意时刻响应体中无明文密钥；唯一例外是创建/重置接口的短暂回显字段 <see cref="CreatedSecret"/>。
    /// </summary>
    public class OpenApiClientDto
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

        [Display(Name = "应用名称")]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "应用Key")]
        [StringLength(100)]
        public string AppKey { get; set; } = string.Empty;

        [Display(Name = "权限范围")]
        [StringLength(500)]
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
        [StringLength(500)]
        public string? Remark { get; set; }

        /// <summary>
        /// 创建/重置时仅返回一次的明文密钥；其余场景恒为 null
        /// </summary>
        [Display(Name = "一次性明文密钥")]
        public string? CreatedSecret { get; set; }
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
        [StringLength(512, ErrorMessage = "AppSecret 长度不能超过512个字符")]
        public string? AppSecret { get; set; }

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

    /// <summary>
    /// 开放接口 V3 签名验签所需的客户端身份结果
    /// 说明：仅服务端内部使用，用于取启用客户端并解出其明文密钥参与 HMAC 计算，不对外暴露。
    /// </summary>
    public class OpenApiClientSecretResult
    {
        /// <summary>
        /// 客户端主键ID（用于 app_id 声明）
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 解密后的明文密钥；客户端不存在/未启用/无法解密时为 null
        /// </summary>
        public string? AppSecret { get; set; }

        /// <summary>
        /// 权限范围声明（仅记录，不参与授权）
        /// </summary>
        public string? Scope { get; set; }
    }
}
