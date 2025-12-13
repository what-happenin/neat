using Common.Emums;
using Model.Models.Learning;
using Model.ViewModels.Learning;
using System.Linq.Expressions;
using Model.ViewModels.Common;

namespace IServices.Learning
{
    /// <summary>
    /// 课程章节服务接口
    /// </summary>
    public interface IChapterService : IBaseService
    {
        /// <summary>
        /// 获取树形章节列表（用于后台管理表格）
        /// 支持关键字、启用状态筛选，命中子节点时自动补全祖先节点
        /// </summary>
        /// <param name="query">对象化查询参数</param>
        /// <param name="writeAndRead">读写分离标识，默认 Read</param>
        /// <returns>完整的树形 DTO 集合</returns>
        Task<IEnumerable<ChapterDto>> GetTreeListAsync(ChapterParameter query, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// 仅返回必要字段（Id、Name、ParentId、Children），性能优化
        /// </summary>
        /// <param name="query">对象化查询参数（包含课程、父级、关键字、limit、includeNone 等）</param>
        /// <param name="writeAndRead">读写分离标识，默认 Read</param>
        /// <returns>轻量级树形 DTO 结果（Items + HasMore）</returns>
        Task<OptionsResult<OptionTreeDto>> GetOptionsAsync(ChapterParameter query, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 新增章节
        /// 自动初始化 Level 和 Path 字段，并校验课程一致性
        /// </summary>
        /// <param name="chapter">章节实体</param>
        /// <returns>新增后的章节实体</returns>
        Task<Chapter> AddAsync(Chapter chapter);

        /// <summary>
        /// 更新一条章节记录
        /// 若父级变更，自动重算 Level/Path 并递归更新所有子节点。
        /// 若课程变更，按规则进行一致性校验/级联维护。
        /// </summary>
        /// <param name="id">章节主键ID</param>
        /// <param name="reqDto">请求 DTO</param>
        /// <returns>是否保存成功</returns>
        Task<bool> UpdateAsync(long id, ChapterReqDto reqDto);

        /// <summary>
        /// 删除章节（非级联）
        /// 规则：若存在子章节或已关联内容（Content），则不允许删除
        /// </summary>
        /// <param name="funcWhere">删除条件表达式（仅匹配要删除的当前节点）</param>
        /// <returns>是否删除成功</returns>
        Task<bool> DeleteAsync(Expression<Func<Chapter, bool>> funcWhere);
    }
}
