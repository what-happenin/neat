using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 登录审计日志（每次登录尝试成功/失败各落一条）
    /// </summary>
    /// <remarks>
    /// 与审计日志（AuditLogs）同属 System 模块，作为系统级审计数据统一收口
    /// </remarks>
    [Comment("登录审计日志")]
    [Index(nameof(UserId), nameof(LoginTime), Name = "IX_LoginLog_User_Time")]
    [Index(nameof(LoginTime), Name = "IX_LoginLog_Time")]
    public class LoginLog : Entity<long>
    {
        /// <summary>
        /// 用户ID（登录失败且账号不存在时为 0）
        /// </summary>
        [Display(Name = "用户ID")]
        [Comment("用户ID")]
        public int UserId { get; set; }

        /// <summary>
        /// 登录标识（用户名/手机号/邮箱等输入值）
        /// </summary>
        [Display(Name = "登录标识")]
        [Comment("登录标识")]
        [StringLength(128)]
        public string? UserName { get; set; }

        /// <summary>
        /// 登录方式：1 密码 2 短信 3 三方授权 4 令牌刷新
        /// </summary>
        [Display(Name = "登录方式")]
        [Comment("登录方式：1密码 2短信 3三方 4刷新")]
        public int LoginType { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        [Display(Name = "是否成功")]
        [Comment("是否成功")]
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        [Display(Name = "失败原因")]
        [Comment("失败原因")]
        [StringLength(256)]
        public string? FailReason { get; set; }

        /// <summary>
        /// 登录 IP
        /// </summary>
        [Display(Name = "登录IP")]
        [Comment("登录IP")]
        [StringLength(64)]
        public string? Ip { get; set; }

        /// <summary>
        /// 登录设备（User-Agent）
        /// </summary>
        [Display(Name = "登录设备")]
        [Comment("登录设备")]
        [StringLength(512)]
        public string? UserAgent { get; set; }

        /// <summary>
        /// 操作系统（写入时从 User-Agent 解析落库，历史数据不回填）
        /// </summary>
        [Display(Name = "操作系统")]
        [Comment("操作系统")]
        [StringLength(128)]
        public string? OperatingSystem { get; set; }

        /// <summary>
        /// 浏览器（与首页"浏览器分布"统计同口径，写入时解析落库）
        /// </summary>
        [Display(Name = "浏览器")]
        [Comment("浏览器")]
        [StringLength(64)]
        public string? Browser { get; set; }

        /// <summary>
        /// 登录时间
        /// </summary>
        [Display(Name = "登录时间")]
        [Comment("登录时间")]
        public DateTime LoginTime { get; set; } = DateTime.Now;
    }
}
