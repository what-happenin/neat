using Common.Enums;
using Common.Helpers;
using Model.Entities;
using Model.Dtos;
using Model.Dtos.Manager;
using System.Linq.Expressions;

namespace IServices.Manager
{
    /// <summary>
    /// 管理员角色接口
    /// </summary>
    public interface IManagerRoleService : IBaseService
    {
        /// <summary>
        /// 查询一条记录
        /// </summary>
        Task<ManagerRolesDto> QueryAsync(Expression<Func<ApplicationRole, bool>> funcWhere, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 获取角色列表（可筛选）
        /// </summary>
        Task<IEnumerable<ManagerRolesDto>> GetListAsync(ManagerRoleParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 查询分页列表
        /// </summary>
        Task<PaginationList<ManagerRolesDto>> GetPageAsync(PageParameter pageParam, ManagerRoleParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 添加一条记录
        /// </summary>
        Task<int> AddAsync(ManagerRolesEditDto modelDto);

        /// <summary>
        /// 修改一条记录
        /// </summary>
        Task<bool> UpdateAsync(int id, ManagerRolesEditDto modelDto);

        /// <summary>
        /// 局部更新记录
        /// </summary>
        Task<bool> PatchAsync(int id, Microsoft.AspNetCore.JsonPatch.JsonPatchDocument<ManagerRolesEditDto> patchDoc);

        /// <summary>
        /// 根据条件删除记录
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<ApplicationRole, bool>> funcWhere);

        /// <summary>
        /// 获取角色授权信息
        /// </summary>
        Task<RoleAuthorizeDto> GetAuthorizeAsync(int roleId);

        /// <summary>
        /// 保存角色授权信息
        /// </summary>
        Task SaveAuthorizeAsync(RoleAuthorizeDto dto);
    }
}
