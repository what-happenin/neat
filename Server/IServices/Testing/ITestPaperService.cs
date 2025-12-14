using Common.Emums;
using Model.Models.Testing;
using Model.ViewModels.Common;
using Model.ViewModels.Testing;
using Model.ViewModels;
using System.Linq.Expressions;
using Common.Helpers;
using Model.ViewModels;

namespace IServices.Testing
{
    /// <summary>
    /// 试卷服务接口
    /// 严格参考课程服务接口风格：Options + 分页 + 更新 + 删除
    /// </summary>
    public interface ITestPaperService : IBaseService
    {
        /// <summary>
        /// 试卷下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(TestPaperParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取试卷列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<TestPaperDto>> GetPageAsync(PageParamater pageParam, TestPaperParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 新增试卷
        /// </summary>
        Task<TestPaper> AddAsync(TestPaperReqDto reqDto);

        /// <summary>
        /// 更新试卷（按ID）
        /// </summary>
        Task<bool> UpdateAsync(long id, TestPaperReqDto reqDto);

        /// <summary>
        /// 根据条件删除试卷（软删）
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<TestPaper, bool>> funcWhere);
    }
}

