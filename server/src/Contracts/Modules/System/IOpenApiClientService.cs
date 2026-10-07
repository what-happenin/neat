using System.Linq.Expressions;
using Microsoft.AspNetCore.JsonPatch;
using Core.Models;

namespace Contracts.Modules.System
{
    /// <summary>
    /// 开放平台客户端服务接口
    /// </summary>
    public interface IOpenApiClientService
    {
        /// <summary>
        /// 获取客户端列表（可筛选）
        /// </summary>
        Task<IEnumerable<OpenApiClientDto>> GetListAsync(OpenApiClientParameter searchParam);

        /// <summary>
        /// 分页获取客户端列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<OpenApiClientDto>> GetPageAsync(PageParameter pageParam, OpenApiClientParameter searchParam);

        /// <summary>
        /// 客户端下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(OpenApiClientParameter searchParam);

        /// <summary>
        /// 根据ID获取客户端详情
        /// </summary>
        Task<OpenApiClientDto> GetByIdAsync(long id);

        /// <summary>
        /// 新增客户端
        /// </summary>
        Task<OpenApiClientDto> AddAsync(OpenApiClientReqDto reqDto);

        /// <summary>
        /// 按ID更新客户端
        /// </summary>
        Task<bool> UpdateAsync(long id, OpenApiClientReqDto reqDto);

        /// <summary>
        /// 局部更新客户端（JSON Patch）
        /// </summary>
        Task<bool> PatchAsync(long id, JsonPatchDocument<OpenApiClientReqDto> patchDoc);

        /// <summary>
        /// 根据条件删除客户端（物理删除）
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<OpenApiClient, bool>> funcWhere);
    }
}