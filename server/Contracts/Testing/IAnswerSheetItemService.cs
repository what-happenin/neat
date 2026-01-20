using Core.Enums;
using Domain.Entities.Testing;
using Domain.Dtos.Common;
using Domain.Dtos.Testing;
using Domain.Dtos;
using System.Linq.Expressions;
using Core.Helpers;

namespace Contracts.Testing
{
    /// <summary>
    /// 答卷明细服务接口
    /// 严格参考 ICourseService 风格：Options + 分页 + 新增 + 更新 + 删除
    /// </summary>
    public interface IAnswerSheetItemService : IBaseService
    {
        /// <summary>
        /// 答卷明细下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(AnswerSheetItemParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取答卷明细列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<AnswerSheetItemDto>> GetPageAsync(PageParameter pageParam, AnswerSheetItemParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 新增答卷明细
        /// </summary>
        Task<AnswerSheetItem> AddAsync(AnswerSheetItemReqDto reqDto);

        /// <summary>
        /// 更新答卷明细（按ID）
        /// </summary>
        Task<bool> UpdateAsync(long id, AnswerSheetItemReqDto reqDto);

        /// <summary>
        /// 根据条件删除答卷明细（软删）
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<AnswerSheetItem, bool>> funcWhere);
    }
}


