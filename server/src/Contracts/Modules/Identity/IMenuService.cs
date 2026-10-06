using System.Linq.Expressions;

namespace Contracts.Modules.Identity
{
    /// <summary>
    /// 导航菜单接口
    /// </summary>
    public interface IMenuService
    {

        /// <summary>
        /// 获取菜单详情 (忽略全局过滤器)
        /// </summary>
        Task<Menus?> GetAsync(int id);

        /// <summary>
        /// 返回所有菜单目录树
        /// </summary>
        Task<IEnumerable<MenusDto>> QueryListAsync(MenuParameter param);

        /// <summary>
        /// 返回当前用户所有菜单目录树
        /// </summary>
        Task<IEnumerable<MenusClientDto>> QueryListAsync();

        /// <summary>
        /// 返回指定角色所有菜单目录树
        /// </summary>
        Task<IEnumerable<MenuRolesDto>> QueryListByRoleIdAsync(int roleId);

        /// <summary>
        /// 根据条件删除数据(迭代删除)
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<Menus, bool>> funcWhere);

        /// <summary>
        /// 新增菜单 (自动计算Path/Level)
        /// </summary>
        Task<Menus> AddAsync(Menus menu);

        /// <summary>
        /// 更新菜单 (自动处理Path变更)
        /// </summary>
        Task<bool> UpdateAsync(Menus menu);

        /// <summary>
        /// 判断菜单标识(Code)是否已存在（忽略大小写）
        /// </summary>
        Task<bool> ExistsByCodeAsync(string code);
    }
}
