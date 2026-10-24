using Domain.Dtos.System;

namespace DataAccess.Extensions
{
    public static class SystemModuleExtensions
    {
        /// <summary>
        /// 应用 OpenApiClient 查询过滤条件
        /// </summary>
        public static IQueryable<OpenApiClient> ApplyFilters(this IQueryable<OpenApiClient> query, OpenApiClientParameter? searchParam)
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
                                      || (x.AppKey != null && x.AppKey.Contains(kw)));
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

            // 上传时间范围
            if (searchParam.CreatedFrom.HasValue)
            {
                var from = searchParam.CreatedFrom.Value;
                query = query.Where(x => x.CreatedTime >= from);
            }

            if (searchParam.CreatedTo.HasValue)
            {
                var to = searchParam.CreatedTo.Value;
                // 时间范围止按当天末尾取，避免 23:59:59 之后的记录被漏掉
                var toEnd = to.Date.AddDays(1);
                query = query.Where(x => x.CreatedTime < toEnd);
            }

            // 文件扩展名列表（逗号分隔，大小写不敏感）
            // 前端按「图片/文档/压缩包/音频/视频」分组传值，如 jpg,jpeg,png → 转 IN 匹配
            if (!string.IsNullOrWhiteSpace(searchParam.FileExtension))
            {
                var exts = searchParam.FileExtension
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(static e => e.TrimStart('.').ToLower())
                    .Where(static e => e.Length > 0)
                    .ToList();
                if (exts.Count > 0)
                {
                    query = query.Where(x => x.FileExtension != null && exts.Contains(x.FileExtension.ToLower()));
                }
            }

            // 大小范围（字节）
            if (searchParam.SizeFrom.HasValue)
            {
                var from = searchParam.SizeFrom.Value;
                query = query.Where(x => x.Size >= from);
            }

            if (searchParam.SizeTo.HasValue)
            {
                var to = searchParam.SizeTo.Value;
                query = query.Where(x => x.Size <= to);
            }

            return query;
        }
    }
}
