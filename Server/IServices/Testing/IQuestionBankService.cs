using Common.Emums;
using Common.Helpers;
using Model.Models.Testing;
using Model.ViewModels;
using Model.ViewModels.Testing;
using Model.ViewModels.Common;
using System.Linq.Expressions;

namespace IServices.Testing
{
    /// <summary>
    /// 题库服务接口
    /// </summary>
    public interface IQuestionBankService : IBaseService
    {
        /// <summary>
        /// 获取题库列表（可筛选）
        /// </summary>
        /// <param name="courseId">按课程ID过滤（可空）</param>
        /// <param name="isActive">按启用状态过滤（可空）</param>
        /// <param name="keyword">按名称/描述/标签模糊匹配（可空）</param>
        /// <param name="writeAndRead">读写分离（默认只读）</param>
        /// <returns>题库 DTO 集合</returns>
        Task<IEnumerable<QuestionBankDto>> GetListAsync(long? courseId = null, bool? isActive = null, string? keyword = null, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取题库列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<QuestionBankDto>> GetPageAsync(PageParamater pageParam, QuestionBankParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 题库下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(QuestionBankParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 新增题库
        /// </summary>
        Task<QuestionBank> AddAsync(QuestionBankReqDto reqDto);

        /// <summary>
        /// 按ID更新题库
        /// </summary>
        Task<bool> UpdateAsync(long id, QuestionBankReqDto reqDto);

        /// <summary>
        /// 根据条件删除题库（物理删除）
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<QuestionBank, bool>> funcWhere);
    }
}
