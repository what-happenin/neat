using Core.Enums;
using Core.Extensions;
using Core.Helpers;
using DataAccess.Database;
using DataAccess.Extensions;
using Contracts;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.System;
using Domain.Abstractions.Dtos;
using Domain.Dtos.System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using Services;

namespace Services.System
{
    /// <summary>
    /// 文件资产服务实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 负责文件元数据管理
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class FileAssetService(IDbContextFactory contextFactory, ICacheService cacheService)
        : BaseService(contextFactory, cacheService), IFileAssetService
    {
        private static readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();
        private const string DefaultSortOrder = "-Id";

        /// <summary>
        /// 按ID集合获取当前用户的文件资产
        /// </summary>
        public async Task<List<FileAsset>> GetByIdsAsync(IEnumerable<long> ids, int CreateId)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            var set = _context.Set<FileAsset>();
            var list = await set.Where(x => ids.Contains(x.Id) && x.CreateId == CreateId).ToListAsync();
            return list;
        }

        /// <summary>
        /// 按ID获取文件资产（无需校验所有者，后台处理使用）
        /// </summary>
        public async Task<FileAsset?> GetByIdAsync(long id)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            return await _context.Set<FileAsset>().FirstOrDefaultAsync(x => x.Id == id);
        }

        /// <summary>
        /// 创建文件资产记录
        /// </summary>
        public async Task<long> AddAsync(FileAsset fileAsset)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var set = _context.Set<FileAsset>();
            await set.AddAsync(fileAsset);
            await _context.SaveChangesAsync();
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
                _context = _contextFactory.CreateContext(WriteRoRead.Read);
                var setRead = _context.Set<FileAsset>();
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
                _context = _contextFactory.CreateContext(WriteRoRead.Write);
                var setWrite = _context.Set<FileAsset>();
                await setWrite.AddAsync(input);
                await _context.SaveChangesAsync();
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
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var set = _context.Set<FileAsset>();
            var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return true;
            set.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PaginationList<FileAssetDto>> GetPageAsync(PageParameter pageParam, FileAssetParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<FileAsset>().AsQueryable();

            query = query.ApplyFilters(searchParam);

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : DefaultSortOrder;
            query = LinqExtensions.OrderByBatch<FileAsset>(query, orderBy);

            var page = await PaginationList<FileAsset>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = page.Items.Select(x => new FileAssetDto
            {
                Id = x.Id,
                Path = x.Path,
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
