using Common.Emums;
using Model.Models.Testing;
using Model.ViewModels.Common;
using Model.ViewModels.Testing;
using System.Linq.Expressions;

namespace IServices.Testing
{
    /// <summary>
    /// 题目分类服务接口（Testing）
    /// 严格参考 ICourseCategoryService：树形查询 + 选项树 + 新增/更新/删除
    /// </summary>
    public interface IQuestionCategoryService : IBaseService
    {
        /// <summary>
        /// 获取树形目录列表（用于后台管理表格）
        /// 支持关键字、启用状态筛选，命中子节点时自动补全祖先节点
        /// </summary>
        /// <param name="query">对象化查询参数</param>
        /// <param name="writeAndRead">读写分离标识，默认 Read</param>
        /// <returns>完整的树形 DTO 集合</returns>
        Task<IEnumerable<QuestionCategoryDto>> GetTreeListAsync(QuestionCategoryParameter query, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// 仅返回必要字段（Id、Name、ParentId、Children），性能优化
        /// </summary>
        /// <param name="query">对象化查询参数（包含父级、关键字、limit、includeNone 等）</param>
        /// <param name="writeAndRead">读写分离标识，默认 Read</param>
        /// <returns>轻量级树形 DTO 结果（Items + HasMore）</returns>
        Task<OptionsResult<OptionTreeDto>> GetOptionsAsync(QuestionCategoryParameter query, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 新增分类
        /// 自动初始化 Level 和 Path 字段
        /// </summary>
        /// <param name="reqDto">新增分类请求</param>
        /// <returns>新增后的分类实体</returns>
        Task<QuestionCategory> AddAsync(QuestionCategoryReqDto reqDto);

        /// <summary>
        /// 更新一条分类记录
        /// 若父级变更，自动重算 Level/Path 并递归更新所有子节点
        /// </summary>
        /// <param name="id">分类主键ID</param>
        /// <param name="reqDto">请求 DTO</param>
        /// <returns>是否保存成功</returns>
        Task<bool> UpdateAsync(long id, QuestionCategoryReqDto reqDto);

        /// <summary>
        /// 删除分类（非级联）
        /// 规则：若存在子分类或已被题目关联，则不允许删除并给出提示
        /// </summary>
        /// <param name="funcWhere">删除条件表达式（仅匹配要删除的当前节点）</param>
        /// <returns>是否删除成功</returns>
        Task<bool> DeleteAsync(Expression<Func<QuestionCategory, bool>> funcWhere);
    }
}

