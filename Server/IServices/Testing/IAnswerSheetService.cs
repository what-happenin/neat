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
    /// 答卷服务接口
    /// 参考 ICourseService 风格：Options + 分页 + 新增 + 更新 + 删除
    /// </summary>
    public interface IAnswerSheetService : IBaseService
    {
        /// <summary>
        /// 答卷下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(AnswerSheetParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取答卷列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<AnswerSheetDto>> GetPageAsync(PageParamater pageParam, AnswerSheetParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 新增答卷
        /// </summary>
        Task<AnswerSheet> AddAsync(AnswerSheetReqDto reqDto);

        /// <summary>
        /// 更新答卷（按ID）
        /// </summary>
        Task<bool> UpdateAsync(long id, AnswerSheetReqDto reqDto);

        /// <summary>
        /// 根据条件删除答卷（软删）
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<AnswerSheet, bool>> funcWhere);
    }
}

