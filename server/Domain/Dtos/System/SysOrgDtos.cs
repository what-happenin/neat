using System.ComponentModel.DataAnnotations;
using Domain.Enums.System;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 组织架构列表/树形展示 DTO
    /// </summary>
    public class SysOrgDto
    {
        public long Id { get; set; }

        /// <summary>
        /// 组织名称
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        /// 组织编码
        /// </summary>
        public string Code { get; set; } = null!;

        /// <summary>
        /// 组织类型
        /// </summary>
        public OrgType Type { get; set; }

        /// <summary>
        /// 父级ID
        /// </summary>
        public long? ParentId { get; set; }

        /// <summary>
        /// 层级路径 (用于快速查找子孙)
        /// </summary>
        public string? Path { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public string? Leader { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 子节点集合
        /// </summary>
        public List<SysOrgDto> Children { get; set; } = new();
    }

    /// <summary>
    /// 组织架构创建/更新请求 DTO
    /// </summary>
    public class SysOrgReqDto
    {
        /// <summary>
        /// 组织名称
        /// </summary>
        [Required(ErrorMessage = "组织名称不能为空")]
        [StringLength(50, ErrorMessage = "组织名称不能超过50个字符")]
        public string Name { get; set; } = null!;

        /// <summary>
        /// 组织编码 (可选，不填自动生成)
        /// </summary>
        [StringLength(50, ErrorMessage = "组织编码不能超过50个字符")]
        [RegularExpression(@"^[a-zA-Z0-9_-]*$", ErrorMessage = "编码只能包含字母、数字、下划线和连字符")]
        public string? Code { get; set; }

        /// <summary>
        /// 组织类型
        /// </summary>
        [Required(ErrorMessage = "组织类型不能为空")]
        public OrgType Type { get; set; }

        /// <summary>
        /// 父级ID (0或null表示根节点)
        /// </summary>
        public long? ParentId { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 负责人
        /// </summary>
        [StringLength(50)]
        public string? Leader { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [StringLength(20)]
        public string? Phone { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [StringLength(200)]
        public string? Address { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
    }

    /// <summary>
    /// 用户组织配置 DTO
    /// </summary>
    public class UserOrgSetDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [Required]
        public int UserId { get; set; }

        /// <summary>
        /// 主归属组织ID (可为空)
        /// </summary>
        public long? OrgId { get; set; }

        /// <summary>
        /// 附属组织ID集合 (多对多)
        /// </summary>
        public List<long>? SecondaryOrgIds { get; set; }
    }
}
