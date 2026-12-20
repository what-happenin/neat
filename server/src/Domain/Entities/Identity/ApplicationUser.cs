using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Domain.Enums.System;
using Core.Enums;
using Domain.Abstractions.Entities;

namespace Domain.Entities.Identity
{
    /// <summary>
    /// 1.用户表主健设置为int
    /// </summary>
    [Comment("应用用户")]
    [Index(nameof(Status))]
    [Index(nameof(LoginCount))]
    [Index(nameof(PositionId))]
    public class ApplicationUser : IdentityUser<int>, IDataScoped, IAuditableEntity, ISoftDeletable
    {
        /// <summary>
        /// 数据拥有者用户ID（用于行级权限控制）
        /// </summary>
        [Display(Name = "创建人ID")]
        [Comment("创建人ID（数据拥有者）")]
        public int CreateId { get; set; }

        /// <summary>
        /// 状态(0正常1待验证2待审核3禁用)
        /// </summary>
        [Display(Name = "账户状态")]
        [Comment("账户状态")]
        public UserAccountStatus Status { get; set; } = UserAccountStatus.Normal;

        /// <summary>
        /// 用于登录刷新的Token
        /// </summary>
        [StringLength(512)]
        [Comment("刷新Token")]
        public string? RefreshToken { get; set; }

        /// <summary>
        /// 刷新Token过期时间
        /// </summary>
        [Comment("刷新Token过期时间")]
        public DateTime? RefreshTokenExpiredTime { get; set; }

        /// <summary>
        /// 最后登录IP
        /// </summary>
        [StringLength(30)]
        [Comment("最后登录IP")]
        public string? LastLoginIp { get; set; }

        /// <summary>
        /// 最后登录时间
        /// </summary>
        [Comment("最后登录时间")]
        public DateTime? LastLoginTime { get; set; }

        /// <summary>
        /// 最后登录用户代理
        /// </summary>
        [Display(Name = "最后登录用户代理")]
        [Comment("最后登录用户代理")]
        [StringLength(512)]
        public string? LastUserAgent { get; set; }

        /// <summary>
        /// 登录次数
        /// </summary>
        [Display(Name = "登录次数")]
        [Comment("登录次数")]
        public int LoginCount { get; set; } = 0;

        /// <summary>
        /// [主归属] 组织ID
        /// </summary>
        [Comment("主归属组织ID")]
        public long? OrgId { get; set; }

        /// <summary>
        /// [主归属] 组织
        /// </summary>
        [ForeignKey("OrgId")]
        public virtual OrgUnit? Org { get; set; }

        /// <summary>
        /// [主归属] 岗位ID（选填，一个账号一个主岗位）
        /// </summary>
        [Display(Name = "主归属岗位ID")]
        [Comment("主归属岗位ID")]
        public long? PositionId { get; set; }

        /// <summary>
        /// [主归属] 岗位
        /// </summary>
        [ForeignKey("PositionId")]
        public virtual Position? Position { get; set; }

        /// <summary>
        /// 数据范围策略（为空时继承角色权限，此处作为特定覆盖或缓存）
        /// </summary>
        [Display(Name = "数据范围")]
        [Comment("数据范围")]
        public DataScopeMode DataScope { get; set; } = DataScopeMode.Self;

        /// <summary>
        /// 强制修改密码(0:不强制 1:强制)
        /// </summary>
        [Display(Name = "强制修改密码")]
        [Comment("强制修改密码")]
        public bool ForceChangePassword { get; set; } = false;

        /// <summary>
        /// 是否被管理员手动锁定（与失败次数自动锁定并存；unlock 时一并清除）
        /// </summary>
        [Display(Name = "管理员手动锁定")]
        [Comment("是否被管理员手动锁定")]
        public bool IsManualLocked { get; set; } = false;

        /// <summary>
        /// 手动锁定的原因说明（可选）
        /// </summary>
        [Display(Name = "锁定原因")]
        [Comment("锁定原因(可选)")]
        [StringLength(200)]
        public string? LockReason { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [Display(Name = "姓名")]
        [Comment("姓名")]
        [StringLength(30)]
        public string? RealName { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        [Display(Name = "头像")]
        [Comment("头像")]
        [StringLength(512)]
        public string? Avatar { get; set; }

        /// <summary>
        /// 启用发布审核
        /// </summary>
        [Display(Name = "启用发布审核")]
        [Comment("启用发布审核")]
        public byte IsAudit { get; set; } = 0;

        /// <summary>
        /// 用户编码
        /// </summary>
        [Display(Name = "用户编码")]
        [Comment("用户编码")]
        [StringLength(30)]
        public string UserCode { get; set; } = string.Empty;

        /// <summary>
        /// 是否已注销（逻辑删除）
        /// </summary>
        [Display(Name = "是否注销")]
        [Comment("是否已注销(逻辑删除)")]
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// 注销时间
        /// </summary>
        [Display(Name = "注销时间")]
        [Comment("注销时间")]
        public DateTime? DeletedTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime CreatedTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        [Comment("创建人")]
        [StringLength(64)]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [Display(Name = "最后修改时间")]
        [Comment("最后修改时间")]
        public DateTime? ModifiedTime { get; set; }

        /// <summary>
        /// 最后修改人
        /// </summary>
        [Display(Name = "最后修改人")]
        [Comment("最后修改人")]
        [StringLength(64)]
        public string? ModifiedBy { get; set; }

        //定义导航属性
        public virtual ICollection<ApplicationUserClaim>? Claims { get; set; }
        public virtual ICollection<ApplicationUserLogin>? Logins { get; set; }
        public virtual ICollection<ApplicationUserToken>? Tokens { get; set; }
        public virtual ICollection<ApplicationUserRole>? UserRoles { get; set; }
    }

    /// <summary>
    /// 2.角色表主健设置为int
    /// </summary>
    [Comment("应用角色")]
    [Index(nameof(RoleType))]
    [Index(nameof(IsSystem))]
    public class ApplicationRole : IdentityRole<int>, IAuditableEntity
    {
        /// <summary>
        /// 1普通管理员
        /// 2超级管理员
        /// 3普通用户
        /// </summary>
        [Display(Name = "角色类型")]
        [Comment("角色类型")]
        [Range(0, 9)]
        [Obsolete("Use Role Name 'SuperAdmin' or Claims instead.")]
        public byte RoleType { get; set; } = 0;

        /// <summary>
        /// 角色名
        /// </summary>
        [Display(Name = "角色名")]
        [Comment("角色名")]
        [Required]
        [StringLength(128)]
        public string? Title { get; set; }

        /// <summary>
        /// 0否1是
        /// 系统默认不可删除
        /// </summary>
        [Display(Name = "系统默认")]
        [Comment("系统默认")]
        [Range(0, 9)]
        public byte IsSystem { get; set; } = 0;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Comment("是否启用")]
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
        /// 数据范围策略（预留，当前不参与过滤）
        /// <para>行级数据权限由 <see cref="ApplicationUser.DataScope"/> 决定，中间件 <c>DataScopeMiddleware</c> 只读用户级。
        /// 角色级 DataScope 为未来「角色级统一」或「用户级覆盖角色级」聚合逻辑预留，当前无消费方。</para>
        /// </summary>
        [Display(Name = "数据范围")]
        [Comment("数据范围（预留，当前不参与过滤）")]
        public DataScopeMode DataScope { get; set; } = DataScopeMode.Self;

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime CreatedTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        [Comment("创建人")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [Display(Name = "最后修改时间")]
        [Comment("最后修改时间")]
        public DateTime? ModifiedTime { get; set; }

        /// <summary>
        /// 最后修改人
        /// </summary>
        [Display(Name = "最后修改人")]
        [Comment("最后修改人")]
        public string? ModifiedBy { get; set; }

        //定义导航属性
        public virtual ICollection<ApplicationUserRole>? UserRoles { get; set; }
        public virtual ICollection<ApplicationRoleClaim>? RoleClaims { get; set; }
    }

    /// <summary>
    /// 3.用户和角色关联
    /// </summary>
    public class ApplicationUserRole : IdentityUserRole<int>
    {
        //定义导航属性
        public virtual ApplicationUser? User { get; set; }
        public virtual ApplicationRole? Role { get; set; }
    }

    /// <summary>
    /// 4.用户拥有的权限
    /// </summary>
    public class ApplicationUserClaim : IdentityUserClaim<int>
    {
        //定义导航属性
        public virtual ApplicationUser? User { get; set; }
    }

    /// <summary>
    /// 5.用户与登录相关联
    /// </summary>
    public class ApplicationUserLogin : IdentityUserLogin<int>
    {
        //定义导航属性
        public virtual ApplicationUser? User { get; set; }
    }

    /// <summary>
    /// 6.角色拥有的权限
    /// </summary>
    public class ApplicationRoleClaim : IdentityRoleClaim<int>
    {
        //定义导航属性
        public virtual ApplicationRole? Role { get; set; }
    }

    /// <summary>
    /// 7.用户的身份验证令牌
    /// </summary>
    public class ApplicationUserToken : IdentityUserToken<int>
    {
        //定义导航属性
        public virtual ApplicationUser? User { get; set; }
    }
}

