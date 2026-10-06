using System.Linq.Expressions;

namespace Contracts.Modules.System
{
    /// <summary>
    /// 全国省市区接口
    /// </summary>
    public interface IAreaService
    {
        /// <summary>
        /// 从缓存中返回所有地区目录树
        /// </summary>
        Task<IEnumerable<AreasDto>> QueryListAsync(string cacheKey, int parentId);

        /// <summary>
        /// 返回所有地区目录树
        /// </summary>
        Task<IEnumerable<AreasDto>> QueryListAsync(int parentId);

        /// <summary>
        /// 按父级取一级子地区列表（可指定条数与排序）
        /// </summary>
        Task<IEnumerable<Areas>> GetChildrenAsync(int parentId, int top, string? orderBy);

        /// <summary>
        /// 按父级取一级子地区列表（带缓存）
        /// </summary>
        Task<IEnumerable<Areas>> GetChildrenAsync(string cacheKey, int parentId, int top, string? orderBy);

        /// <summary>
        /// 按 ID 取地区实体
        /// </summary>
        Task<Areas?> GetEntityAsync(int id);

        /// <summary>
        /// 按名称精确匹配地区
        /// </summary>
        Task<Areas?> GetByExactNameAsync(string name);

        /// <summary>
        /// 按名称模糊匹配地区
        /// </summary>
        Task<Areas?> GetByKeywordAsync(string keyword);

        /// <summary>
        /// 新增地区（落库并返回带主键的实体）
        /// </summary>
        Task<Areas> CreateAsync(Areas entity);

        /// <summary>
        /// 按父级重算层级与路径
        /// </summary>
        Task ApplyPathAsync(Areas entity);

        /// <summary>
        /// 提交变更并失效地区缓存
        /// </summary>
        Task<bool> SaveWithCacheAsync();

        /// <summary>
        /// 根据条件删除数据(迭代删除)
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<Areas, bool>> funcWhere);

        /// <summary>
        /// 批量导入数据
        /// </summary>
        Task<bool> ImportAsync(List<AreasImportDto> listDto);
    }
}
