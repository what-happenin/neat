using Common.Emums;
using Common.Helpers;
using Model.Models; // Course 实体位于 Model.Models 命名空间
using Model.ViewModels;
using Model.ViewModels.Learning;
using Model.ViewModels.Common;
using Model.Models.Learning.Enums;
using System.Linq.Expressions;

using System;

namespace IServices.Learning
{
    /// <summary>
    /// 课程服务接口
    /// </summary>
    public interface ICourseService : IBaseService
    {

        /// <summary>
        /// 课程下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(CourseParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取课程列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<CourseDto>> GetPageAsync(PageParamater pageParam, CourseParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 新增课程
        /// </summary>
        /// <param name="reqDto">请求 DTO</param>
        /// <returns>新增后的课程实体</returns>
        Task<Course> AddAsync(CourseReqDto reqDto);

        /// <summary>
        /// 更新课程（按ID）
        /// </summary>
        /// <param name="id">课程ID</param>
        /// <param name="reqDto">请求 DTO</param>
        /// <returns>是否成功</returns>
        Task<bool> UpdateAsync(long id, CourseReqDto reqDto);

        /// <summary>
        /// 根据条件删除课程（软删）
        /// </summary>
        /// <param name="funcWhere">删除条件</param>
        /// <returns>是否成功</returns>
        Task<bool> DeleteAsync(Expression<Func<Course, bool>> funcWhere);
    }
}

