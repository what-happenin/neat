using Core.Enums;
using Domain.Entities;
using Domain.Dtos;
using Domain.Dtos.System;
using Domain.Dtos.Common;
using System.Linq.Expressions;

namespace Contracts
{
    /// <summary>
    /// 站点菜单接口
    /// </summary>
    public interface ISiteMenuService : IBaseService
    {
        /// <summary>
        /// 获取菜单树列表
        /// </summary>
        Task<IEnumerable<SiteMenusDto>> GetTreeAsync(string? keyword = null, bool? isActive = null, long? parentId = null, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 根据条件删除数据(迭代删除)
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<SiteMenus, bool>> funcWhere);

        /// <summary>
        /// 从缓存中返回目录树
        /// </summary>
        Task<IEnumerable<SiteMenusDto>> GetTreeAsync(string cacheKey, long? parentId);

        /// <summary>
        /// 添加菜单
        /// </summary>
        Task<SiteMenus> AddAsync(SiteMenusEditDto reqDto);

        /// <summary>
        /// 更新菜单
        /// </summary>
        Task<bool> UpdateAsync(long id, SiteMenusEditDto reqDto);

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// </summary>
        Task<OptionsResult<OptionTreeDto>> GetOptionsAsync(string? keyword = null, long? parentId = null, bool? isActive = null, int limit = 500);
    }
}
