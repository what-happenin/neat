using Domain.Abstractions.Entities;

namespace Contracts.Foundation
{
    /// <summary>
    /// 数据权限守卫接口
    /// </summary>
    /// <remarks>
    /// 用于在写操作（新增/修改/删除）时验证用户对数据的所有权
    /// </remarks>
    public interface IDataPermissionGuard : IBaseService
    {
        /// <summary>
        /// 在写操作前验证数据所有权
        /// </summary>
        /// <typeparam name="T">实现 IDataScoped 的实体类型</typeparam>
        /// <param name="entity">要操作的实体</param>
        /// <param name="currentUserId">当前用户ID</param>
        /// <param name="isSuperAdmin">是否为超级管理员</param>
        /// <exception cref="Core.Exceptions.ResponseException">当用户无权限操作该资源时抛出</exception>
        /// <remarks>
        /// 超级管理员直接放行，普通用户必须是数据拥有者才能操作
        /// </remarks>
        void GuardOwnershipBeforeWrite<T>(T entity, int currentUserId, bool isSuperAdmin) where T : class, IDataScoped;

        /// <summary>
        /// 为新增的实体自动设置所有权信息
        /// </summary>
        /// <typeparam name="T">实现 IDataScoped 的实体类型</typeparam>
        /// <param name="entity">要新增的实体</param>
        /// <param name="currentUserId">当前用户ID</param>
        /// <param name="currentUserName">当前用户名（可选）</param>
        /// <param name="isSuperAdmin">是否为超级管理员</param>
        /// <remarks>
        /// 非超管新增时自动设置 CreateId 和 CreatedBy
        /// 超管新增时如果未设置 CreateId，也会自动设置为当前用户ID
        /// </remarks>
        void SetOwnershipOnCreate<T>(T entity, int currentUserId, string? currentUserName, bool isSuperAdmin) where T : class, IDataScoped;
    }
}
