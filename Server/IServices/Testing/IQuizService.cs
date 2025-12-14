using Common.Emums;
using Model.Models.Testing;
using Model.ViewModels.Common;
using Model.ViewModels.Testing;
using System.Linq.Expressions;
using Common.Helpers;
using Model.ViewModels;

namespace IServices.Testing
{
    /// <summary>
    /// 测验服务接口
    /// 参考 ICourseService 风格：Options + 分页 + 更新 + 删除
    /// </summary>
    public interface IQuizService : IBaseService
    {
        /// <summary>
        /// 测验下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(QuizParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取测验列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<QuizDto>> GetPageAsync(PageParamater pageParam, QuizParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 新增测验
        /// </summary>
        Task<Quiz> AddAsync(QuizReqDto reqDto);

        /// <summary>
        /// 更新测验（按ID）
        /// </summary>
        Task<bool> UpdateAsync(long id, QuizReqDto reqDto);

        /// <summary>
        /// 根据条件删除测验（软删）
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<Quiz, bool>> funcWhere);
    }
}

