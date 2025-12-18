using Common.Emums;
using DBFactory.Database;
using IServices;
using Microsoft.EntityFrameworkCore;
using Model.Models.System;

namespace Services
{
    /// <summary>
    /// 文件资产服务实现
    /// </summary>
    public class FileAssetService(IDbContextFactory contextFactory, ICacheService cacheService)
        : BaseService(contextFactory, cacheService), IFileAssetService
    {
        /// <summary>
        /// 按ID集合获取当前用户的文件资产
        /// </summary>
        public async Task<List<FileAsset>> GetByIdsAsync(IEnumerable<long> ids, int ownerUserId)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            var set = _context.Set<FileAsset>();
            var list = await set.Where(x => ids.Contains(x.Id) && x.OwnerUserId == ownerUserId).ToListAsync();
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
    }
}

