using System.Linq.Expressions;
using Core.Models;

namespace Contracts.Modules.Identity
{
    /// <summary>
    /// 管理员角色接口
    /// </summary>
    public interface IRoleService : IBaseService
    {
        /// <summary>
        /// 查询一条记录
        /// </summary>
        Task<RolesDto> QueryAsync(Expression<Func<ApplicationRole, bool>> funcWhere);

        /// <summary>
        /// 获取角色列表（可筛选）
        /// </summary>
        Task<IEnumerable<RolesDto>> GetListAsync(RoleParameter searchParam);

        /// <summary>
        /// 查询分页列表
        /// </summary>
        Task<PaginationList<RolesDto>> GetPageAsync(PageParameter pageParam, RoleParameter searchParam);

        /// <summary>
        /// 添加一条记录
        /// </summary>
        Task<int> AddAsync(RolesEditDto modelDto);

        /// <summary>
        /// 修改一条记录
        /// </summary>
        Task<bool> UpdateAsync(int id, RolesEditDto modelDto);

        /// <summary>
        /// 局部更新记录
        /// </summary>
        Task<bool> PatchAsync(int id, Microsoft.AspNetCore.JsonPatch.JsonPatchDocument<RolesEditDto> patchDoc);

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
