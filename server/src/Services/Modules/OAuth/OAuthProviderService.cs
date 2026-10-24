using DataAccess.Repositories;
using Core.Infrastructure.Cache;
using Core.Models;
using Domain.Enums.System;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Services.Modules.OAuth
{
    /// <summary>
    /// 第三方开放平台接口实现
    /// </summary>
    public class OAuthProviderService(Repository repository, ICacheService cacheService) : BaseService(repository, cacheService), IOAuthProviderService
    {
        /// <inheritdoc />
        public async Task<IEnumerable<OAuthProviders>> GetListAsync(string? keyword, int top, string? orderBy)
            => await _repository.QueryListAsync<OAuthProviders>(top, KeywordFilter(keyword), null, orderBy);

        /// <inheritdoc />
        public async Task<PaginationList<OAuthProviders>> GetPageAsync(PageParameter pageParam, string? keyword, string? orderBy)
            => await _repository.QueryPageAsync<OAuthProviders>(pageParam.PageSize, pageParam.PageIndex, KeywordFilter(keyword), null, orderBy);

        /// <inheritdoc />
        public async Task<IEnumerable<OAuthProviders>> GetClientListAsync(string cacheKey, int top, IEnumerable<string?>? types, string? keyword, string? orderBy)
            => await _repository.QueryListAsync<OAuthProviders>(cacheKey, top,
                x => x.Status == EnableStatus.Enabled
                     && (types == null || types.Contains(x.Type))
                     && (string.IsNullOrWhiteSpace(keyword) || (x.Title != null && x.Title.Contains(keyword))),
                null, orderBy);

        /// <inheritdoc />
        public async Task<OAuthProviders?> GetEntityAsync(int id)
            => await _repository.QueryAsync<OAuthProviders>(x => x.Id == id);

        /// <inheritdoc />
        public async Task<OAuthProviders?> GetEnabledAsync(string provider, string? type)
            => await _repository.QueryAsync<OAuthProviders>(
                x => x.Provider == provider && x.Type == type && x.Status == EnableStatus.Enabled);

        /// <inheritdoc />
        public async Task<OAuthProviders> AddAsync(OAuthProviders entity)
            => await _repository.AddAsync(entity);

        /// <inheritdoc />
        public async Task<bool> DeleteAsync(int id)
            => await _repository.DeleteAsync<OAuthProviders>(x => x.Id == id);

        /// <inheritdoc />
        public async Task DeleteByIdsAsync(IEnumerable<int> ids)
            => await _repository.DeleteAsync<OAuthProviders>(x => ids.Contains(x.Id));

        /// <inheritdoc />
        public async Task<bool> SaveWithCacheAsync()
        {
            var saved = await _repository.SaveAsync();
            if (saved)
            {
                await _repository.RemoveCacheAsync<OAuthProviders>(true);
            }
            return saved;
        }

        private static Expression<Func<OAuthProviders, bool>> KeywordFilter(string? keyword)
            => x => string.IsNullOrWhiteSpace(keyword) || (x.Title != null && x.Title.Contains(keyword));
    }
}
