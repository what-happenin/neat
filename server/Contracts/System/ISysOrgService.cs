using DataAccess.Database;
using Core.Enums;
using Contracts.System;
using Domain.Dtos.System;
using Domain.Entities.System;

namespace Contracts.System
{
    /// <summary>
    /// 组织架构服务接口
    /// </summary>
    public interface ISysOrgService : IBaseService
    {
        /// <summary>
        /// 获取组织树列表
        /// </summary>
        /// <param name="keyword">关键字 (名称/编码)</param>
        /// <param name="isActive">状态过滤</param>
        /// <param name="parentId">父节点ID</param>
        /// <param name="writeAndRead">读写分离策略</param>
        /// <returns>树形结构列表</returns>
        Task<IEnumerable<SysOrgDto>> GetTreeAsync(string? keyword = null, bool? isActive = null, long? parentId = null, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 获取单个组织详情
        /// </summary>
        Task<SysOrgDto?> GetAsync(long id);

        /// <summary>
        /// 创建组织
        /// </summary>
        Task<SysOrg> AddAsync(SysOrgReqDto reqDto);

        /// <summary>
        /// 更新组织
        /// </summary>
        Task<bool> UpdateAsync(long id, SysOrgReqDto reqDto);

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// </summary>
        Task<OptionsResult<OptionTreeDto>> GetOptionsAsync(string? keyword = null, long? parentId = null, bool? isActive = null, int limit = 500);

        /// <summary>
        /// 删除组织
        /// </summary>
        Task<bool> DeleteAsync(long id);
    }
}
