using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Identity
{
    /// <summary>
    /// 管理员导入 DTO
    /// </summary>
    public class ManagerImportDto
    {
        /// <summary>
        /// 用户名 (必填)
        /// </summary>
        [Required(ErrorMessage = "用户名不能为空")]
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// 真实姓名
        /// </summary>
        public string? RealName { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// 角色名称 (必填)
        /// </summary>
        [Required(ErrorMessage = "角色名称不能为空")]
        public string RoleName { get; set; } = string.Empty;

        /// <summary>
        /// 密码 (仅新增有效)
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// 状态 (正常, 待验证, 待审核, 锁定)
        /// </summary>
        public string Status { get; set; } = "正常";
    }

    /// <summary>
    /// 管理员导出配置
    /// </summary>
    public static class ManagerExportConfig
    {
        public static Dictionary<string, string> GetColumns()
        {
            return new Dictionary<string, string>
            {
                { nameof(IdentityUsersDto.Id), "ID" },
                { nameof(IdentityUsersDto.UserName), "用户名" },
                { nameof(IdentityUsersDto.RealName), "真实姓名" },
                { "RoleTitle", "角色" }, // 特殊处理
                { nameof(IdentityUsersDto.Phone), "手机号" },
                { nameof(IdentityUsersDto.Email), "邮箱" },
                { "StatusLabel", "状态" }, // 特殊处理
                { nameof(IdentityUsersDto.LastLoginIp), "最后登录IP" },
                { nameof(IdentityUsersDto.LastLoginTime), "最后登录时间" },
                { nameof(IdentityUsersDto.CreatedTime), "创建时间" }
            };
        }
    }

    /// <summary>
    /// 管理员导入配置
    /// </summary>
    public static class ManagerImportConfig
    {
        public static Dictionary<string, string> GetColumns()
        {
            return new Dictionary<string, string>
            {
                { "用户名", nameof(ManagerImportDto.UserName) },
                { "真实姓名", nameof(ManagerImportDto.RealName) },
                { "角色", nameof(ManagerImportDto.RoleName) },
                { "手机号", nameof(ManagerImportDto.Phone) },
                { "邮箱", nameof(ManagerImportDto.Email) },
                { "密码", nameof(ManagerImportDto.Password) },
                { "状态", nameof(ManagerImportDto.Status) }
            };
        }

        /// <summary>
        /// 获取字段说明（用于生成模板批注）
        /// </summary>
        public static string GetFieldDescription(string propertyName)
        {
            return propertyName switch
            {
                nameof(ManagerImportDto.UserName) => "必填，登录账号",
                nameof(ManagerImportDto.RoleName) => "必填，系统已存在的角色名称",
                nameof(ManagerImportDto.Status) => "选填，默认为“正常”。可选值：正常、待验证、待审核、锁定",
                nameof(ManagerImportDto.Password) => "选填，仅新增用户时有效，若为空则使用系统默认密码",
                _ => string.Empty
            };
        }
    }
}
