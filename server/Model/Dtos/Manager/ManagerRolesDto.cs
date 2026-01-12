using Model.Abstractions.Dtos;
using System.ComponentModel.DataAnnotations;
using Common.Enums;

namespace Model.Dtos.Manager
{
    /// <summary>
    /// 管理员角色(显示)
    /// </summary>
    public class ManagerRolesDto : ManagerRolesEditDto
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        public int Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [Display(Name = "最后修改时间")]
        public DateTime? ModifiedTime { get; set; }
    }

    /// <summary>
    /// 管理员角色(编辑)
    /// </summary>
    public class ManagerRolesEditDto
    {
        /// <summary>
        /// 角色标识
        /// </summary>
        [Display(Name = "角色标识")]
        [Required(ErrorMessage = "{0}不可为空")]
        [MaxLength(128, ErrorMessage = "{0}不可超出{1}字符")]
        public string? Name { get; set; }

        /// <summary>
        /// 角色备注名
        /// </summary>
        [Display(Name = "备注名")]
        [Required(ErrorMessage = "{0}不可为空")]
        [MaxLength(128, ErrorMessage = "{0}不可超出{1}字符")]
        public string? Title { get; set; }

        /// <summary>
        /// 0否1是
        /// 系统默认不可删除
        /// </summary>
        [Display(Name = "系统默认")]
        [Range(0, 9)]
        public byte IsSystem { get; set; } = 0;
        
        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// 排序数字
        /// </summary>
        [Display(Name = "排序数字")]
        public int SortOrder { get; set; } = 99;
        
        /// <summary>
        /// 描述
        /// </summary>
        [Display(Name = "描述")]
        [MaxLength(256, ErrorMessage = "{0}不可超出{1}字符")]
        public string? Description { get; set; }

        /// <summary>
        /// 数据范围
        /// </summary>
        [Display(Name = "数据范围")]
        public DataScopeMode DataScope { get; set; } = DataScopeMode.Self;
    }

    /// <summary>
    /// 角色授权信息
    /// </summary>
    public class RoleAuthorizeDto
    {
        /// <summary>
        /// 角色ID
        /// </summary>
        public int RoleId { get; set; }
        
        /// <summary>
        /// 数据范围
        /// </summary>
        [Display(Name = "数据范围")]
        public DataScopeMode DataScope { get; set; }

        /// <summary>
        /// 菜单权限列表 (Menu IDs or Identifiers)
        /// </summary>
        [Display(Name = "菜单权限")]
        public List<string> MenuIds { get; set; } = new();
    }

    /// <summary>
    /// 管理员角色查询参数
    /// </summary>
    public class ManagerRoleParameter : BaseParameter
    {
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool? IsActive { get; set; }

        public int Limit { get; set; } = 1000;
    }
}
