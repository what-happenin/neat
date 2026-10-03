using Core.Extensions;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using DataAccess.Database;
using Contracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Services.System
{
    /// <summary>
    /// 全国省市区接口实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 负责行政区划数据
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class AreaService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), IAreaService
    {
        /// <summary>
        /// 从缓存中返回所有地区目录树
        /// </summary>
        public async Task<IEnumerable<AreasDto>> QueryListAsync(string cacheKey, int parentId)
        {
            string className = nameof(Areas); //获取类名的字符串
            string classKey = $"{className}:List:{cacheKey}";

            return await _cacheService.GetOrSetAsync(classKey, async () =>
            {
                //连接数据库
                var listData = await _context.Set<Areas>().ToListAsync();
                //调用递归重新生成目录树
                return await GetChilds(listData, parentId);
            }) ?? [];
        }

        /// <summary>
        /// 返回所有地区目录树
        /// </summary>
        public async Task<IEnumerable<AreasDto>> QueryListAsync(int parentId)
        {
            //连接数据库
            var listData = await _context.Set<Areas>().ToListAsync();
            //调用递归重新生成目录树
            List<AreasDto> result = await GetChilds(listData, parentId);
            return result;
        }

        /// <summary>
        /// 根据条件删除数据(迭代删除)
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<Areas, bool>> funcWhere)
        {
            //连接数据库
            var listData = await _context.Set<Areas>().ToListAsync();//查询所有数据
            var list = await _context.Set<Areas>().Where(funcWhere).ToListAsync();
            if (list == null)
            {
                return false;
            }
            foreach (var modelt in list)
            {
                await DeleteChilds(listData, modelt.Id);//删除子节点
                _context.RemoveRange(modelt);//删除当前节点
            }
            var result = await SaveAsync();
            //删除缓存
            if (result)
            {
                await RemoveCacheAsync<Areas>();
            }
            return result;
        }

        /// <summary>
        /// 批量导入数据
        /// </summary>
        public async Task<bool> ImportAsync(List<AreasImportDto> listDto)
        {
            //连接数据库
            await ImportChilds(listDto, 0, 0, "/");
            //删除缓存
            await RemoveCacheAsync<Areas>();
            return true;
        }

        #region 辅助私有方法
        /// <summary>
        /// 迭代循环删除
        /// </summary>
        private async Task DeleteChilds(IEnumerable<Areas> listData, int parentId)
        {
            if (_context == null)
            {
                throw new ResponseException("请先连接到数据库");
            }
            IEnumerable<Areas> models = listData.Where(x => x.ParentId == parentId);
            foreach (var modelt in models)
            {
                await DeleteChilds(listData, modelt.Id);//迭代
                _context.RemoveRange(modelt);
            }
        }

        /// <summary>
        /// 迭代循环返回目录树(私有方法)
        /// </summary>
        private async Task<List<AreasDto>> GetChilds(IEnumerable<Areas> listData, int parentId)
        {
            List<AreasDto> listDto = new();
            IEnumerable<Areas> models = listData.Where(x => x.ParentId == parentId).OrderByBatch("SortOrder");//查找并排序
            foreach (Areas modelt in models)
            {
                AreasDto modelDto = new()
                {
                    Id = modelt.Id,
                    ParentId = modelt.ParentId ?? 0,
                    Name = modelt.Name,
                    Level = modelt.Level,
                    SortOrder = modelt.SortOrder
                };
                modelDto.Children.AddRange(
                    await GetChilds(listData, modelt.Id)
                );
                listDto.Add(modelDto);
            }
            return listDto;
        }

        /// <summary>
        /// 批量插入数据
        /// </summary>
        private async Task ImportChilds(List<AreasImportDto> listData, int parentId, int parentLevel, string parentPath)
        {
            if (_context == null)
            {
                throw new ResponseException("请先连接到数据库");
            }
            foreach (AreasImportDto modelDto in listData)
            {
                Areas model = new()
                {
                    ParentId = parentId,
                    Name = modelDto.Name ?? string.Empty,
                    Level = parentLevel + 1,
                    Path = parentPath
                };
                await _context.Set<Areas>().AddAsync(model);
                await SaveAsync();
                // Path 依赖自增主键，落库拿到 Id 后回填 /1/2/3/ 形式的分类路径
                model.Path = $"{parentPath}{model.Id}/";
                await SaveAsync();
                if (modelDto.Children != null && modelDto.Children.Count > 0)
                {
                    await ImportChilds(modelDto.Children, model.Id, model.Level, model.Path);
                }
            }
        }
        #endregion
    }
}
