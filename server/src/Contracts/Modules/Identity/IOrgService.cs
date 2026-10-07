namespace Contracts.Modules.Identity
{
    /// <summary>
    /// 组织架构服务接口
    /// </summary>
    public interface IOrgService
    {
        /// <summary>
        /// 获取组织树列表
        /// </summary>
        /// <param name="keyword">关键字 (名称/编码)</param>
        /// <param name="isActive">状态过滤</param>
        /// <param name="parentId">父节点ID</param>
        /// <param name="writeAndRead">读写分离策略</param>
        /// <returns>树形结构列表</returns>
        Task<IEnumerable<OrgDto>> GetTreeAsync(string? keyword = null, bool? isActive = null, long? parentId = null);

        /// <summary>
        /// 获取单个组织详情
        /// </summary>
        Task<OrgDto?> GetAsync(long id);

        /// <summary>
        /// 创建组织
        /// </summary>
        Task<OrgUnit> AddAsync(OrgReqDto reqDto);

        /// <summary>
        /// 更新组织
        /// </summary>
        Task<bool> UpdateAsync(long id, OrgReqDto reqDto);

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// </summary>
        Task<OptionsResult<OptionTreeDto>> GetOptionsAsync(string? keyword = null, long? parentId = null, bool? isActive = null, int limit = 500);

        /// <summary>
        /// 删除组织
        /// </summary>
        Task<bool> DeleteAsync(long id);

        /// <summary>
        /// 按 ID 取组织实体
        /// </summary>
        Task<OrgUnit?> GetEntityAsync(long id);

        /// <summary>
        /// 覆盖式写入用户的附属组织归属（多对多，含主组织之外的 SecondaryOrgIds）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="orgIds">组织ID集合（覆盖式替换全部附属组织）</param>
        Task SetUserOrgsAsync(int userId, List<long>? orgIds);

        /// <summary>
        /// 获取用户当前所有的组织归属（附属组织ID集合）
        /// </summary>
        /// <param name="userId">用户ID</param>
        Task<List<long>> GetUserOrgsAsync(int userId);
    }
}

