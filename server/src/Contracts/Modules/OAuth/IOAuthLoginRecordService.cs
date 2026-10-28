using Domain.Entities.OAuth;
using Core.Models;

namespace Contracts.Modules.OAuth
{
    /// <summary>
    /// 开放平台授权记录接口
    /// </summary>
    public interface IOAuthLoginRecordService
    {
        /// <summary>
        /// 分页查询授权记录（关键字匹配平台标识或用户名）
        /// </summary>
        Task<PaginationList<OAuthLoginRecords>> GetPageAsync(PageParameter pageParam, string? keyword, string? orderBy);

        /// <summary>
        /// 按渠道与 OpenId 取授权记录
        /// </summary>
        Task<OAuthLoginRecords?> GetByOpenIdAsync(string provider, string openId);

        /// <summary>
        /// 取指定用户已绑定的全部第三方账号
        /// </summary>
        Task<IEnumerable<OAuthLoginRecords>> GetByUserIdAsync(int userId);

        /// <summary>
        /// 新增授权记录
        /// </summary>
        Task<OAuthLoginRecords> AddAsync(OAuthLoginRecords entity);

        /// <summary>
        /// 按 ID 删除授权记录
        /// </summary>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// 批量删除授权记录
        /// </summary>
        Task DeleteByIdsAsync(IEnumerable<int> ids);
    }
}
