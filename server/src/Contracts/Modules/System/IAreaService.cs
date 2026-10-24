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
        /// 按父级取一级子地区列表（DTO 形态，已计算 HasChildren 供树表展开箭头）
        /// </summary>
        Task<IEnumerable<AreasDto>> GetChildrenDtoAsync(int parentId, int top, string? orderBy);

        /// <summary>
        /// 按父级取一级子地区列表（带缓存；DTO 形态，已计算 HasChildren 供树表展开箭头）
        /// </summary>
        Task<IEnumerable<AreasDto>> GetChildrenDtoAsync(string cacheKey, int parentId, int top, string? orderBy);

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
        /// 取祖先链（从顶级到直接父级，按 Path 顺序；不含自身），供编辑页回显"省 / 市 / 区"完整路径
        /// </summary>
        Task<List<Areas>> GetAncestorsAsync(Areas entity);

        /// <summary>
        /// 提交变更并失效地区缓存
        /// </summary>
        Task<bool> SaveWithCacheAsync();

        /// <summary>
        /// 根据条件删除数据（有子级的节点禁止删除，防止误删整棵子树）
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<Areas, bool>> funcWhere);

        /// <summary>
        /// 移动地区到新父级（改隶属）：级联重算后代 Level/Path，含防环、超层与规模保护
        /// </summary>
        /// <param name="areaId">待移动的地区 ID</param>
        /// <param name="newParentId">目标父级 ID（0 表示移为顶级）</param>
        Task ReparentAsync(int areaId, int newParentId);

        /// <summary>
        /// 按名称/代码/级别/状态/上级组合搜索地区（返回化简树：命中节点 + 祖先链；命中节点标记 IsMatched）
        /// </summary>
        Task<IEnumerable<AreasDto>> SearchAsync(string? keyword, int? level, bool? isActive, int? parentId);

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
