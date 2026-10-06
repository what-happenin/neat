using Domain.Entities.OAuth;
using Core.Models;

namespace Contracts.Modules.OAuth
{
    /// <summary>
    /// 第三方开放平台接口
    /// </summary>
    public interface IOAuthProviderService
    {
        /// <summary>
        /// 按关键字取指定条数的配置列表
        /// </summary>
        Task<IEnumerable<OAuthProviders>> GetListAsync(string? keyword, int top, string? orderBy);

        /// <summary>
        /// 分页取配置列表
        /// </summary>
        Task<PaginationList<OAuthProviders>> GetPageAsync(PageParameter pageParam, string? keyword, string? orderBy);

        /// <summary>
        /// 前台：按接口类型取启用中的开放平台（带缓存）
        /// </summary>
        Task<IEnumerable<OAuthProviders>> GetClientListAsync(string cacheKey, int top, IEnumerable<string?>? types, string? keyword, string? orderBy);

        /// <summary>
        /// 按 ID 取配置实体
        /// </summary>
        Task<OAuthProviders?> GetEntityAsync(int id);

        /// <summary>
        /// 取指定渠道下当前启用的平台配置
        /// </summary>
        Task<OAuthProviders?> GetEnabledAsync(string provider, string? type);

        /// <summary>
        /// 新增配置
        /// </summary>
        Task<OAuthProviders> AddAsync(OAuthProviders entity);

        /// <summary>
        /// 按 ID 删除配置
        /// </summary>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// 批量删除配置
        /// </summary>
        Task DeleteByIdsAsync(IEnumerable<int> ids);

        /// <summary>
        /// 提交变更并失效开放平台缓存
        /// </summary>
        Task<bool> SaveWithCacheAsync();
    }
}
