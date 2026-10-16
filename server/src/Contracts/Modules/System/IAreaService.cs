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
        /// 按行政区划代码精确匹配地区
        /// </summary>
        Task<Areas?> GetByCodeAsync(string code);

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
        /// 按名称或行政区划代码模糊搜索地区（返回命中节点及其上级名称链）
        /// </summary>
        Task<IEnumerable<AreaSearchDto>> SearchAsync(string keyword);

        /// <summary>
        /// 按父级行政区划代码取一级子地区（级联选项；parentCode 为空取省级；带缓存）
        /// </summary>
        Task<IEnumerable<AreaOptionDto>> GetOptionsByParentCodeAsync(string? parentCode);

        /// <summary>
        /// 批量导入数据（幂等 upsert：按 Code 判重，不存在则新增，存在则更新；无 Code 的自定义区划不参与）
        /// </summary>
        Task<bool> ImportAsync(List<AreasImportDto> listDto);

        /// <summary>
        /// 批量导入并统计（供后台作业使用：批量落库 + 返回新增/更新计数）
        /// </summary>
        Task<AreaImportResultDto> ImportWithSummaryAsync(List<AreasImportDto> listDto);

        /// <summary>
        /// 记录文件导入作业进度（由后台作业写入缓存，供前端轮询）
        /// </summary>
        Task SetImportStatusAsync(string jobId, AreaImportStatusDto status);

        /// <summary>
        /// 读取文件导入作业进度（前端轮询）
        /// </summary>
        Task<AreaImportStatusDto?> GetImportStatusAsync(string jobId);
    }
}
