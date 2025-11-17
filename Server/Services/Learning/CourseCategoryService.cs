using AutoMapper;
using Common.Emums;
using DBFactory.Database;
using IServices;
using IServices.Learning;
using Model.Models.Learning;
using Common.Extensions;
using Model.ViewModels.Learning;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Common.Helpers;

namespace Services.Learning
{
    /// <summary>
    /// 课程分类服务实现
    /// </summary>
    public class CourseCategoryService(IDbContextFactory contentFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contentFactory, cacheService), ICourseCategoryService
    {
        private readonly IMapper _mapper = mapper;

        public async Task<IEnumerable<CourseCategoryDto>> GetTreeListAsync(long? parentId, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var listData = await _context.Set<CourseCategory>().ToListAsync();
            var tree = BuildTree(listData, parentId);
            return _mapper.Map<IEnumerable<CourseCategoryDto>>(tree);
        }

        public async Task<bool> UpdateAsync(long id, CourseCategoryReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var model = await _context.Set<CourseCategory>().FindAsync(id) 
                        ?? throw new ResponseException($"分类[{id}]不存在或已删除");

            _mapper.Map(reqDto, model);

            if (model.ParentId != reqDto.ParentId)
            {
                var parent = await _context.Set<CourseCategory>().FindAsync(reqDto.ParentId);
                model.Level = (parent?.Level ?? 0) + 1;
                model.Path = parent != null ? $"{parent.Path}{model.Id}," : $",{model.Id},";

                // 递归更新所有子节点的Level和Path
                await UpdateChildrenPathAsync(model);
            }

            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<CourseCategory>(true);
            }
            return result;
        }

        public async Task<bool> DeleteCascadeAsync(Expression<Func<CourseCategory, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var categoriesToDelete = await _context.Set<CourseCategory>().Where(funcWhere).ToListAsync();

            if (!categoriesToDelete.Any())
            {
                return false;
            }

            var allCategories = await _context.Set<CourseCategory>().ToListAsync();
            var fullDeleteList = new List<CourseCategory>();

            foreach (var category in categoriesToDelete)
            {
                fullDeleteList.Add(category);
                var children = GetChildren(allCategories, category.Id);
                fullDeleteList.AddRange(children);
            }

            _context.RemoveRange(fullDeleteList.Distinct());
            var result = await SaveAsync();

            if (result)
            {
                await RemoveCacheAsync<CourseCategory>(true);
            }

            return result;
        }

        public async Task<IEnumerable<CourseCategoryDto>> GetTreeListByCacheAsync(string cacheKey, long? parentId)
        {
            string className = typeof(CourseCategory).Name;
            string classKey = $"{className}:Tree:{cacheKey}";

            return await _cacheService.GetOrSetAsync(classKey, async () =>
            {
                var list = await GetTreeListAsync(parentId);
                return list;
            }) ?? [];
        }

        public async Task<IEnumerable<CourseCategoryClientDto>> GetClientTreeListByCacheAsync(string cacheKey, long? parentId)
        {
            string className = typeof(CourseCategory).Name;
            string classKey = $"{className}:ClientTree:{cacheKey}";

            return await _cacheService.GetOrSetAsync(classKey, async () =>
            {
                _context = _contextFactory.CreateContext(WriteRoRead.Read);
                var listData = await _context.Set<CourseCategory>().Where(c => c.Enable).ToListAsync();
                var tree = BuildTree(listData, parentId);
                return _mapper.Map<IEnumerable<CourseCategoryClientDto>>(tree);
            }) ?? [];
        }

        #region 辅助私有方法

        private List<CourseCategory> BuildTree(List<CourseCategory> allCategories, long? parentId)
        {
            var lookup = allCategories.ToLookup(c => c.ParentId);

            List<CourseCategory> Build(long? pid)
            {
                return lookup[pid]
                    .OrderBy(c => c.SortOrder)
                    .Select(c =>
                    {
                        c.Children = Build(c.Id);
                        return c;
                    })
                    .ToList();
            }

            return Build(parentId);
        }

        private List<CourseCategory> GetChildren(List<CourseCategory> allCategories, long parentId)
        {
            var children = allCategories.Where(c => c.ParentId == parentId).ToList();
            var grandChildren = new List<CourseCategory>();
            foreach (var child in children)
            {
                grandChildren.AddRange(GetChildren(allCategories, child.Id));
            }
            children.AddRange(grandChildren);
            return children;
        }

        private async Task UpdateChildrenPathAsync(CourseCategory parentCategory)
        {
            var children = await _context.Set<CourseCategory>().Where(c => c.ParentId == parentCategory.Id).ToListAsync();
            foreach (var child in children)
            {
                child.Level = parentCategory.Level + 1;
                child.Path = $"{parentCategory.Path}{child.Id},";
                await UpdateChildrenPathAsync(child);
            }
        }

        #endregion
    }
}

