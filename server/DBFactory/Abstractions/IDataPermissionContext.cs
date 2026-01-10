using Common.Enums;
using System.Collections.Generic;

namespace DBFactory.Abstractions
{
    /// <summary>
    /// 数据权限上下文接口
    /// </summary>
    /// <remarks>
    /// 定义数据库上下文必须实现的数据权限属性，
    /// 以便 DbContextFactory 能够统一注入当前用户信息和数据范围设置。
    /// </remarks>
    public interface IDataPermissionContext
    {
        /// <summary>
        /// 当前登录用户ID
        /// </summary>
        int CurrentUserId { get; set; }

        /// <summary>
        /// 是否超级管理员
        /// </summary>
        bool IsSuperAdmin { get; set; }

        /// <summary>
        /// 当前用户名
        /// </summary>
        string? CurrentUserName { get; set; }

        /// <summary>
        /// 当前角色列表
        /// </summary>
        List<string>? CurrentRoles { get; set; }

        /// <summary>
        /// 当前角色声明
        /// </summary>
        List<string>? CurrentRoleClaims { get; set; }

        /// <summary>
        /// 当前组织ID
        /// </summary>
        long? CurrentOrgId { get; set; }

        /// <summary>
        /// 允许访问的组织ID列表
        /// </summary>
        List<long> AllowedOrgIds { get; set; }

        /// <summary>
        /// 数据范围模式
        /// </summary>
        DataScopeMode ScopeMode { get; set; }

        /// <summary>
        /// 是否绕过查询过滤器
        /// </summary>
        bool BypassQueryFilters { get; set; }
    }
}
