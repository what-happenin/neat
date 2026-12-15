using Domain.Enums.System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Identity
{
    /// <summary>
    /// 用户信息(显示)
    /// </summary>
    public class IdentityUsersDto : IdentityUsersEditDto
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        public int Id { get; set; }

        /// <summary>
        /// 所属用户ID
        /// </summary>
        [Display(Name = "所属用户")]
        public int UserId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 最后登录IP
        /// </summary>
        [Display(Name = "最后登录IP")]
        [MaxLength(128)]
        public string? LastLoginIp { get; set; }

        /// <summary>
        /// 最后登录时间
        /// </summary>
        [Display(Name = "最后登录时间")]
        public DateTime? LastLoginTime { get; set; }

        /// <summary>
        /// 角色名称 (显示)
        /// </summary>
        [Display(Name = "角色")]
        public string? RoleTitle { get; set; }

        /// <summary>
        /// [主归属] 岗位ID（选填）
        /// </summary>
        [Display(Name = "主归属岗位")]
        public long? PositionId { get; set; }

        /// <summary>
        /// 岗位名称 (显示)
        /// </summary>
        [Display(Name = "岗位")]
        public string? PositionTitle { get; set; }

        /// <summary>
        /// 归属组织名称
        /// </summary>
        [Display(Name = "归属组织")]
        public string? OrgName { get; set; }

        /// <summary>
        /// 用户编码
        /// </summary>
        [Display(Name = "用户编码")]
        public string? UserCode { get; set; }

        /// <summary>
        /// 最后登录用户代理
        /// </summary>
        [Display(Name = "最后登录用户代理")]
        public string? LastUserAgent { get; set; }

        /// <summary>
        /// 登录次数
        /// </summary>
        [Display(Name = "登录次数")]
        public int LoginCount { get; set; }

        /// <summary>
        /// 登录失败次数
        /// </summary>
        [Display(Name = "登录失败次数")]
        public int AccessFailedCount { get; set; }

        /// <summary>
        /// 锁定结束时间
        /// </summary>
        [Display(Name = "锁定结束时间")]
        public DateTimeOffset? LockoutEnd { get; set; }

        /// <summary>
        /// 是否允许锁定
        /// </summary>
        [Display(Name = "是否允许锁定")]
        public bool LockoutEnabled { get; set; }

        /// <summary>
        /// 状态文本
        /// </summary>
        [Display(Name = "状态")]
        public string StatusLabel => Status switch
        {
            UserAccountStatus.Normal => "正常",
            UserAccountStatus.PendingVerification => "待验证",
            UserAccountStatus.PendingReview => "待审核",
            UserAccountStatus.Disable => "禁用",
            _ => "未知"
        };

        /// <summary>
        /// 手机号码是否验证
        /// </summary>
        public bool PhoneNumberConfirmed { get; set; }

        /// <summary>
        /// 邮箱是否验证
        /// </summary>
        public bool EmailConfirmed { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? ModifiedTime { get; set; }

        /// <summary>
        /// 是否被管理员手动锁定
        /// </summary>
        public bool IsManualLocked { get; set; }
    }

    /// <summary>
    /// 用户信息(编辑)
    /// </summary>
    public class IdentityUsersEditDto
    {
        /// <summary>
        /// 用户名
        /// </summary>
        [Display(Name = "用户名")]
        [MaxLength(128)]
        public string? UserName { get; set; }

        /// <summary>
        /// 邮箱地址
        /// </summary>
        [Display(Name = "邮箱地址")]
        [EmailAddress]
        public string? Email { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        [Display(Name = "手机号码")]
        [RegularExpression(@"^(13|14|15|16|17|18|19)\d{9}$")]
        public string? Phone { get; set; }

        /// <summary>
        /// 登录密码
        /// </summary>
        [Display(Name = "登录密码")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "密码长度不能少于8位")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$", ErrorMessage = "密码需包含大写、小写、数字和符号，且长度≥8")]
        public string? Password { get; set; }

        /// <summary>
        /// 用户角色ID
        /// </summary>
        [Display(Name = "用户角色")]
        public int RoleId { get; set; }

        /// <summary>
        /// 归属组织ID
        /// </summary>
        [Display(Name = "归属组织")]
        public long? OrgId { get; set; }

        /// <summary>
        /// [主归属] 岗位ID（选填，兼容存量账号）
        /// </summary>
        [Display(Name = "主归属岗位")]
        public long? PositionId { get; set; }

        /// <summary>
        /// 状态(0正常1待验证2待审核3禁用)
        /// </summary>
        [Display(Name = "账户状态")]
        public UserAccountStatus Status { get; set; } = UserAccountStatus.Normal;

        /// <summary>
        /// 会员头像
        /// </summary>
        [Display(Name = "会员头像")]
        [MaxLength(512)]
        public string? Avatar { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [Display(Name = "姓名")]
        [MaxLength(30)]
        public string? RealName { get; set; }

        /// <summary>
        /// 启用发布审核
        /// </summary>
        [Display(Name = "启用发布审核")]
        public byte IsAudit { get; set; } = 0;
    }
}