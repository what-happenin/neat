using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Config
{
    /// <summary>
    /// 账号设置聚合配置（后台「系统设置-账号设置」编辑视图）
    /// </summary>
    /// <remarks>
    /// 组合注册设置 + 安全策略两组配置，供一个接口承载"账号设置"Tab：
    /// 读取时分两组 GetAsync 合并返回；保存时按子对象分别落库（Config 表 AccountRegister / SecurityPolicy 两行不变），
    /// 不改变既有配置存储结构，仅收敛管理端写入通道。
    /// </remarks>
    public class AccountSettingConfigDto
    {
        /// <summary>
        /// 注册设置（开放注册/审核/验证码/欢迎消息/注册协议等）
        /// </summary>
        [Required(ErrorMessage = "注册设置不可为空")]
        public AccountRegisterConfig Register { get; set; } = new();

        /// <summary>
        /// 安全策略（密码复杂度档位/登录锁定/最大会话数）
        /// </summary>
        [Required(ErrorMessage = "安全策略不可为空")]
        public SecurityPolicyConfig SecurityPolicy { get; set; } = new();
    }
}