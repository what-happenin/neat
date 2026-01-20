using System.Linq;
using Domain.Entities.System;
using Domain.Dtos.System;

namespace DataAccess.Extensions
{
    public static class SystemModuleExtensions
    {
        /// <summary>
        /// 应用 SysApp 查询过滤条件
        /// </summary>
        public static IQueryable<SysApp> ApplyFilters(this IQueryable<SysApp> query, SysAppParameter? searchParam)
        {
            if (searchParam == null)
            {
                return query;
            }

            if (searchParam.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == searchParam.IsActive.Value);
            }

            if (searchParam.OwnerUserId.HasValue)
            {
                query = query.Where(x => x.OwnerUserId == searchParam.OwnerUserId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim();
                query = query.Where(x => (x.Name != null && x.Name.Contains(kw))
                                      || (x.AppKey != null && x.AppKey.Contains(kw))
                                      || (x.Permissions != null && x.Permissions.Contains(kw)));
            }

            return query;
        }

        public static IQueryable<FileAsset> ApplyFilters(this IQueryable<FileAsset> query, FileAssetParameter? searchParam)
        {
            if (searchParam == null)
            {
                return query;
            }

            if (!string.IsNullOrWhiteSpace(searchParam.StorageProvider))
            {
                query = query.Where(x => x.StorageProvider == searchParam.StorageProvider);
            }

            if (!string.IsNullOrWhiteSpace(searchParam.Sha256))
            {
                query = query.Where(x => x.Sha256 == searchParam.Sha256);
            }

            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim();
                query = query.Where(x => (x.OriginalName != null && x.OriginalName.Contains(kw))
                                      || x.Path.Contains(kw));
            }

            return query;
        }
    }
}
