using Common.Emums;
using Model.Models.Testing;
using Model.ViewModels.Common;
using Model.ViewModels.Testing;
using Model.ViewModels;
using System.Linq.Expressions;
using Common.Helpers;

namespace IServices.Testing
{
    /// <summary>
    /// 试卷题目服务接口
    /// 参考 ICourseService 风格：Options + 分页 + 新增 + 更新 + 删除
    /// </summary>
    public interface ITestPaperQuestionService : IBaseService
    {
        /// <summary>
        /// 试卷题目下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(TestPaperQuestionParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取试卷题目列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<TestPaperQuestionDto>> GetPageAsync(PageParamater pageParam, TestPaperQuestionParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 新增试卷题目
        /// </summary>
        Task<TestPaperQuestion> AddAsync(TestPaperQuestionReqDto reqDto);

        /// <summary>
        /// 更新试卷题目（按ID）
        /// </summary>
        Task<bool> UpdateAsync(long id, TestPaperQuestionReqDto reqDto);

        /// <summary>
        /// 根据条件删除试卷题目（软删）
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<TestPaperQuestion, bool>> funcWhere);
    }
}

