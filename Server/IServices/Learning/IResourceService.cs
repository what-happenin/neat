using Common.Emums;
using Common.Helpers;
using Model.Models.Learning;
using Model.ViewModels;
using Model.ViewModels.Learning;
using Model.ViewModels.Common;
using System;
using System.Linq.Expressions;

namespace IServices.Learning
{
    /// <summary>
    /// 课程资源服务接口
    /// </summary>
    public interface IResourceService : IBaseService
    {
        /// <summary>
        /// 资源下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(ResourceParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取资源列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<ResourceDto>> GetPageAsync(PageParamater pageParam, ResourceParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 更新资源（按ID）
        /// </summary>
        /// <param name="id">资源ID</param>
        /// <param name="reqDto">请求 DTO</param>
        /// <returns>是否成功</returns>
        Task<bool> UpdateAsync(long id, ResourceReqDto reqDto);

        /// <summary>
        /// 新增资源（支持同时维护课程关联）
        /// </summary>
        Task<Resource> AddAsync(ResourceReqDto reqDto);

        /// <summary>
        /// 获取资源已关联的课程ID集合
        /// </summary>
        Task<List<long>> GetCourseIdsAsync(long resourceId);

        /// <summary>
        /// 根据条件删除资源（软删）
        /// </summary>
        /// <param name="funcWhere">删除条件</param>
        /// <returns>是否成功</returns>
        Task<bool> DeleteAsync(Expression<Func<Resource, bool>> funcWhere);
    }
}
