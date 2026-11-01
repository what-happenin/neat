using System.Linq.Expressions;
using Microsoft.AspNetCore.JsonPatch;
using Domain.Abstractions.Dtos;
using Domain.Dtos.Identity;
using Domain.Dtos.Common;
using Domain.Entities.Identity;
using Core.Models;

namespace Contracts.Modules.Identity
{
    /// <summary>
    /// 岗位表服务接口
    /// </summary>
    public interface IPositionService
    {
        /// <summary>
        /// 下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(PositionParameter searchParam);

        /// <summary>
        /// 分页查询岗位表
        /// </summary>
        Task<PaginationList<PositionDto>> GetPageAsync(PageParameter pageParam, PositionParameter searchParam);

        /// <summary>
        /// 按 ID 查询岗位表详情
        /// </summary>
        Task<PositionDto> GetByIdAsync(long id);

        /// <summary>
        /// 新增岗位表
        /// </summary>
        Task<PositionDto> AddAsync(PositionReqDto reqDto);

        /// <summary>
        /// 按 ID 更新岗位表（失败抛异常，成功无返回）
        /// </summary>
        Task UpdateAsync(long id, PositionReqDto reqDto);

        /// <summary>
        /// 局部更新岗位表（JSON Patch，供行内快改用；失败抛异常）
        /// </summary>
        Task PatchAsync(long id, JsonPatchDocument<PositionReqDto> patchDoc);

        /// <summary>
        /// 按条件删除岗位表（失败抛异常，成功无返回）
        /// </summary>
        Task DeleteAsync(Expression<Func<Position, bool>> funcWhere);
    }
}