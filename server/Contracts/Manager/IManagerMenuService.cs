using Core.Enums;
using Domain.Entities;
using Domain.Dtos;
using Domain.Dtos.Manager;
using System.Linq.Expressions;

namespace Contracts
{
    /// <summary>
    /// 导航菜单接口
    /// </summary>
    public interface IManagerMenuService : IBaseService
    {
        /// <summary>
        /// 通过站点ID查找菜单
        /// </summary>
        Task<ManagerMenus?> QueryBySiteIdAsync(int siteId, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 获取菜单详情 (忽略全局过滤器)
        /// </summary>
        Task<ManagerMenus?> GetAsync(int id);

        /// <summary>
        /// 返回所有菜单目录树
        /// </summary>
        Task<IEnumerable<ManagerMenusDto>> QueryListAsync(ManagerMenuParameter param, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 返回当前用户所有菜单目录树
        /// </summary>
        Task<IEnumerable<ManagerMenusClientDto>> QueryListAsync(WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 返回指定角色所有菜单目录树
        /// </summary>
        Task<IEnumerable<ManagerMenuRolesDto>> QueryListByRoleIdAsync(int roleId, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 根据导航类别查询模型列表
        /// </summary>
        Task<IEnumerable<ManagerMenuModels>> QueryModelAsync(NavType navType, WriteRoRead writeAndRead = WriteRoRead.Read);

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
