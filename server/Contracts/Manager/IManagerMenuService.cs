using System.Linq.Expressions;

namespace Contracts
{
    /// <summary>
    /// 导航菜单接口
    /// </summary>
    public interface IManagerMenuService : IBaseService
    {
        #region (Site)
        /// <summary>
        /// 通过站点ID查找菜单
        /// </summary>
        Task<ManagerMenus?> QueryBySiteIdAsync(int siteId);
        #endregion

        /// <summary>
        /// 获取菜单详情 (忽略全局过滤器)
        /// </summary>
        Task<ManagerMenus?> GetAsync(int id);

        /// <summary>
        /// 返回所有菜单目录树
        /// </summary>
        Task<IEnumerable<ManagerMenusDto>> QueryListAsync(ManagerMenuParameter param);

        /// <summary>
        /// 返回当前用户所有菜单目录树
        /// </summary>
        Task<IEnumerable<ManagerMenusClientDto>> QueryListAsync();

        /// <summary>
        /// 返回指定角色所有菜单目录树
        /// </summary>
        Task<IEnumerable<ManagerMenuRolesDto>> QueryListByRoleIdAsync(int roleId);

        /// <summary>
        /// 根据条件删除数据(迭代删除)
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<ManagerMenus, bool>> funcWhere);

        /// <summary>
        /// 新增菜单 (自动计算Path/Level)
        /// </summary>
        Task<ManagerMenus> AddAsync(ManagerMenus menu);

        /// <summary>
        /// 更新菜单 (自动处理Path变更)
        /// </summary>
        Task<bool> UpdateAsync(ManagerMenus menu);
    }
}
