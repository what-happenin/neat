using Core.Extensions;
using Core.Infrastructure.Urls;
using DataAccess.Extensions;
using DataAccess.Repositories;
using Contracts;
using Core.Infrastructure.Cache;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using Core.Models;

namespace Services.Modules.System
{
    /// <summary>
    /// 文件资产服务实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 负责文件元数据管理
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class FileAssetService(Repository repository, ICacheService cacheService, IFileUrlProvider urlProvider)
        : BaseService(repository, cacheService), IFileAssetService
    {
        private static readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();
        private const string DefaultSortOrder = "-Id";

        private readonly IFileUrlProvider _urlProvider = urlProvider;

        /// <summary>
        /// 按ID集合获取当前用户的文件资产
        /// </summary>
        public async Task<List<FileAsset>> GetByIdsAsync(IEnumerable<long> ids, int CreateId)
        {
            var set = _repository.Query<FileAsset>();
            var list = await set.Where(x => ids.Contains(x.Id) && x.CreateId == CreateId).ToListAsync();
            return list;
        }

        /// <summary>
        /// 按ID获取文件资产（无需校验所有者，后台处理使用）
        /// </summary>
        public async Task<FileAsset?> GetByIdAsync(long id)
        {
            return await _repository.QueryAsync<FileAsset>(x => x.Id == id);
        }

        /// <summary>
        /// 创建文件资产记录
        /// </summary>
        public async Task<long> AddAsync(FileAsset fileAsset)
        {
            await _repository.AddAsync(fileAsset, autoSave: false);
            await _repository.SaveChangesAsync();
            return fileAsset.Id;
        }

        /// <summary>
        /// 幂等创建文件资产：按 (CreateId + Sha256) 优先匹配，其次按 (CreateId + Path) 匹配。
        /// 使用每键信号量做并发防抖，避免并发重复创建。
        /// </summary>
        public async Task<FileAsset> AddOrGetAsync(FileAsset input)
        {
            var keyBase = $"{input.CreateId}:{(string.IsNullOrWhiteSpace(input.Sha256) ? input.Path : input.Sha256)}".ToLowerInvariant();
            var gate = _locks.GetOrAdd(keyBase, _ => new SemaphoreSlim(1, 1));
            await gate.WaitAsync();
            try
            {
                // 先查：hash 优先
                var setRead = _repository.Query<FileAsset>();
                FileAsset? exists = null;
                if (!string.IsNullOrWhiteSpace(input.Sha256))
                {
                    exists = await setRead.FirstOrDefaultAsync(x => x.CreateId == input.CreateId && x.Sha256 == input.Sha256);
                }
                if (exists == null && !string.IsNullOrWhiteSpace(input.Path))
                {
                    exists = await setRead.FirstOrDefaultAsync(x => x.CreateId == input.CreateId && x.Path == input.Path);
                }
                if (exists != null)
                {
                    return exists;
                }

                // 写：真正创建
                await _repository.AddAsync(input, autoSave: false);
                await _repository.SaveChangesAsync();
                return input;
            }
            finally
            {
                gate.Release();
            }
        }

        /// <summary>
        /// 按ID删除文件资产记录（幂等）。不存在亦返回 true。
        /// </summary>
        public async Task<bool> DeleteAsync(long id)
        {
            var entity = await _repository.QueryAsync<FileAsset>(x => x.Id == id);
            if (entity == null)
            {
                return true;
            }

            await _repository.DeleteAsync(entity, autoSave: false);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<PaginationList<FileAssetDto>> GetPageAsync(PageParameter pageParam, FileAssetParameter searchParam)
        {
            var query = _repository.Query<FileAsset>();

            query = query.ApplyFilters(searchParam);

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : DefaultSortOrder;
            query = LinqExtensions.OrderByBatch(query, orderBy);

            var page = await PaginationList<FileAsset>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = page.Items.Select(x => new FileAssetDto
            {
                Id = x.Id,
                Path = x.Path,
                Url = _urlProvider.ToPublicUrl(x.Path) ?? x.Path,
                Size = x.Size,
                ContentType = x.ContentType,
                OriginalName = x.OriginalName,
                FileExtension = x.FileExtension,
                StorageProvider = x.StorageProvider,
                Sha256 = x.Sha256,
                CreatedTime = x.CreatedTime
            }).ToList();

            return PaginationList<FileAssetDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }
    }
}
