using Common.Emums;
using Common.Helpers;
using Model.Models; // Course 实体位于 Model.Models 命名空间
using Model.ViewModels;
using Model.ViewModels.Learning;
using Model.Models.Learning.Enums;
using System.Linq.Expressions;

namespace IServices.Learning
{
    /// <summary>
    /// 课程服务接口
    /// </summary>
    public interface ICourseService : IBaseService
    {
        /// <summary>
        /// 获取课程列表（可筛选）
        /// </summary>
        /// <param name="categoryId">按分类ID过滤（可空）</param>
        /// <param name="isActive">按启用状态过滤（可空）</param>
        /// <param name="status">按课程状态过滤（可空）</param>
        /// <param name="keyword">按名称/编码/描述/简介模糊匹配（可空）</param>
        /// <param name="writeAndRead">读写分离，默认只读库</param>
        /// <returns>课程 DTO 集合</returns>
        Task<IEnumerable<CourseDto>> GetListAsync(long? categoryId = null, bool? isActive = null, CourseStatus? status = null, string? keyword = null, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取课程列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<CourseDto>> GetPageAsync(PageParamater pageParam, CourseParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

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

