using Common.Helpers;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using DBFactory.Database;
using IServices;
using Model.Abstractions.Entities;
using Services;

namespace Services.System
{
    /// <summary>
    /// 数据权限守卫服务实现
    /// </summary>
    /// <remarks>
    /// 提供数据权限验证和所有权设置功能
    /// </remarks>
    public class DataPermissionGuard(IDbContextFactory contextFactory, ICacheService cacheService) 
        : BaseService(contextFactory, cacheService), IDataPermissionGuard
    {
        /// <summary>
        /// 在写操作前验证数据所有权
        /// </summary>
        /// <typeparam name="T">实现 IDataScoped 的实体类型</typeparam>
        /// <param name="entity">要操作的实体</param>
        /// <param name="currentUserId">当前用户ID</param>
        /// <param name="isSuperAdmin">是否为超级管理员</param>
        /// <exception cref="ResponseException">当用户无权限操作该资源时抛出</exception>
        public void GuardOwnershipBeforeWrite<T>(T entity, int currentUserId, bool isSuperAdmin) where T : class, IDataScoped
        {
            // 超级管理员直接放行
            if (isSuperAdmin)
            {
                return;
            }

            // 验证数据所有权
            if (entity.CreateId != currentUserId)
            {
                throw new ResponseException("无权限操作该资源");
            }
        }

        /// <summary>
        /// 为新增的实体自动设置所有权信息
        /// </summary>
        /// <typeparam name="T">实现 IDataScoped 的实体类型</typeparam>
        /// <param name="entity">要新增的实体</param>
        /// <param name="currentUserId">当前用户ID</param>
        /// <param name="currentUserName">当前用户名（可选）</param>
        /// <param name="isSuperAdmin">是否为超级管理员</param>
        public void SetOwnershipOnCreate<T>(T entity, int currentUserId, string? currentUserName, bool isSuperAdmin) where T : class, IDataScoped
        {
            // 如果 CreateId 未设置（为0），则自动设置为当前用户ID
            if (entity.CreateId == 0)
            {
                entity.CreateId = currentUserId;
            }

            // 如果实体同时实现了 IAuditableEntity，则设置 CreatedBy
            if (entity is IAuditableEntity auditableEntity && string.IsNullOrEmpty(auditableEntity.CreatedBy))
            {
                auditableEntity.CreatedBy = currentUserName;
            }
        }
    }
}

