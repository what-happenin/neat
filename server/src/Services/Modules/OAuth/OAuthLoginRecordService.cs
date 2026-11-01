using DataAccess.Repositories;
using Core.Infrastructure.Cache;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Services.Modules.OAuth
{
    /// <summary>
    /// 开放平台授权记录接口实现
    /// </summary>
    public class OAuthLoginRecordService(Repository repository, ICacheService cacheService) : BaseService(repository, cacheService), IOAuthLoginRecordService
    {
        /// <inheritdoc />
        public async Task<PaginationList<OAuthLoginRecords>> GetPageAsync(PageParameter pageParam, string? keyword, string? orderBy)
            => await _repository.QueryPageAsync<OAuthLoginRecords>(
                pageParam.PageSize,
                pageParam.PageIndex,
                x => string.IsNullOrWhiteSpace(keyword)
                    || (x.Provider != null && x.Provider.Contains(keyword))
                    || (x.User != null && x.User.UserName != null && x.User.UserName.Contains(keyword)),
                query => query.Include(static o => o.User).Include(static o => o.OAuth),
                orderBy);

        /// <inheritdoc />
        public async Task<OAuthLoginRecords?> GetByOpenIdAsync(string provider, string openId)
            => await _repository.QueryAsync<OAuthLoginRecords>(x => x.Provider == provider && x.OpenId == openId);

        /// <inheritdoc />
        public async Task<IEnumerable<OAuthLoginRecords>> GetByUserIdAsync(int userId)
            => await _repository.QueryListAsync<OAuthLoginRecords>(100, x => x.UserId == userId, null, "CreatedTime");

        /// <inheritdoc />
        public async Task<OAuthLoginRecords> AddAsync(OAuthLoginRecords entity)
            => await _repository.AddAsync(entity);

        /// <inheritdoc />
        public async Task<bool> DeleteAsync(int id)
            => await _repository.DeleteAsync<OAuthLoginRecords>(x => x.Id == id);

        /// <inheritdoc />
        public async Task DeleteByIdsAsync(IEnumerable<int> ids)
            => await _repository.DeleteAsync<OAuthLoginRecords>(x => ids.Contains(x.Id));
    }
}
