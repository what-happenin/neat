using Core.Enums;
using Domain.Entities.System;
using Domain.Dtos;
using Domain.Dtos.Common;
using Domain.Dtos.System;
using System.Linq.Expressions;
using Microsoft.AspNetCore.JsonPatch;
using Core.Helpers;

namespace Contracts.System
{
    /// <summary>
    /// 三方应用服务接口
    /// </summary>
    public interface ISysAppService : IBaseService
    {
        /// <summary>
        /// 获取应用列表（可筛选）
        /// </summary>
        Task<IEnumerable<SysAppDto>> GetListAsync(SysAppParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取应用列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<SysAppDto>> GetPageAsync(PageParameter pageParam, SysAppParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 应用下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(SysAppParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 根据ID获取应用详情
        /// </summary>
        Task<SysAppDto> GetByIdAsync(long id);

        /// <summary>
        /// 新增应用
        /// </summary>
        Task<SysAppDto> AddAsync(SysAppReqDto reqDto);

        /// <summary>
        /// 按ID更新应用
        /// </summary>
        Task<bool> UpdateAsync(long id, SysAppReqDto reqDto);

        /// <summary>
        /// 局部更新应用（JSON Patch）
        /// </summary>
        Task<bool> PatchAsync(long id, JsonPatchDocument<SysAppReqDto> patchDoc);

        /// <summary>
        /// 根据条件删除应用（物理删除）
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<SysApp, bool>> funcWhere);
    }
}
