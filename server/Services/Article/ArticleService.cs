using AutoMapper;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Core.Enums;
using Core.Extensions;
using Core.Helpers;
using DataAccess.Database;
using Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

using Services.System;

namespace Services.Article
{
    /// <summary>
    /// 文章接口实现
    /// </summary>
    public class ArticleService(AppDbContext context, ICacheService cacheService, IMapper mapper)
        : BaseService(context, cacheService), IArticleService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 根据ID返回上一条下一条(缓存)
        /// </summary>
        public async Task<IEnumerable<Articles>> QueryNextByCacheAsync(string cacheKey, long id, Expression<Func<Articles, bool>> funcWhere)
        {
            string className = typeof(Articles).Name; //获取类名的字符串
            string classKey = $"{className}:List:{cacheKey}";

            return await _cacheService.GetOrSetAsync(classKey, async () =>
            {
                var result = new List<Articles>(); //准备一个空的列表

                //查找当前的文章
                var model = await _context.Set<Articles>().FirstOrDefaultAsync(x => x.Id == id)
                    ?? throw new ResponseException("记录不存在或已删除");

                //查找上一条文章
                var preModel = await _context.Set<Articles>()
                    .Include(x=>x.ArticleGroups)
                    .Where(x => x.SiteId == model.SiteId && x.ChannelId == model.ChannelId && x.Id < model.Id)
                    .Where(funcWhere)
                    .OrderByDescending(x => x.SortId)
                    .ThenByDescending(x => x.Id)
                    .FirstOrDefaultAsync();
                if (preModel != null)
                {
                    result.Add(preModel);
                }
                //查找下一条文章
                var nextModel = await _context.Set<Articles>()
                    .Include(x => x.ArticleGroups)
                    .Where(x => x.SiteId == model.SiteId && x.ChannelId == model.ChannelId && x.Id > model.Id)
                    .Where(funcWhere)
                    .OrderBy(x => x.SortId)
                    .ThenBy(x => x.Id)
                    .FirstOrDefaultAsync();
                if (nextModel != null)
                {
                    result.Add(nextModel);
                }

                return result;
            }) ?? [];
        }

        /// <summary>
        /// 更新浏览量(局部更新)
        /// </summary>
        public async Task<int> UpdateClickAsync(string? cacheKey, long articleId, int clickCount)
        {
            //检查本地是否已追踪该实体
            var local = _context.Set<Articles>().Local.FirstOrDefault(x => x.Id == articleId);
            if (local != null)
            {
                //如果已追踪，直接修改属性
                local.Click = clickCount;
            }
            else
            {
                //未追踪，Attach新实体
                Articles model = new()
                {
                    Id = articleId,
                    Click = clickCount
                };
                var entry = _context.Entry<Articles>(model);
                // 只更新 Click 列：先把实体整体标记为 Unchanged，再单独把 Click 置为 IsModified，
                // 这样生成的 UPDATE 只含 Click 字段——既避免为改一个浏览量而加载整行，也不会覆盖其他列。
                entry.State = EntityState.Unchanged;
                entry.Property(p => p.Click).IsModified = true;
            }

            //提交保存
            var result = await this.SaveAsync();

            //删除缓存
            if (result)
            {
                if (cacheKey != null)
                {
                    await _cacheService.RemoveAsync($"{typeof(Articles).Name}:Show:{cacheKey}"); //删除缓存
                }
                await _cacheService.RemoveAsync($"{typeof(Articles).Name}:Show:{articleId.ToString()}"); //删除缓存
                return clickCount;
            }
            return 0;
        }

        /// <summary>
        /// 根据条件删除一条记录
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<Articles, bool>> funcWhere)
        {
            //删除文章主从表
            var list = await _context.Set<Articles>()
                .Include(x => x.ArticleFields)
                .Include(x => x.CategoryRelations)
                .Include(x => x.LabelRelations)
                .Include(x => x.ArticleAlbums)
                .Include(x => x.ArticleAttachs)
                .Include(x => x.ArticleComments).ThenInclude(x => x.CommentLikes)
                .Where(funcWhere).ToListAsync();
            if (list == null) return false;
            _context.Set<Articles>().RemoveRange(list);
            //提交执行删除
            var result = await this.SaveAsync();

            //删除缓存
            if (result)
            {
                await this.RemoveCacheAsync<Articles>(true);
            }

            return result;
        }
    }
}
