using Common.Emums;
using Model.Models.Learning;
using Model.ViewModels.Learning;
using System.Linq.Expressions;

namespace IServices.Learning
{
    /// <summary>
    /// 课程分类服务接口
    /// </summary>
    public interface ICourseCategoryService : IBaseService
    {
        /// <summary>
        /// 获取树形目录列表
        /// </summary>
        /// <param name="parentId">父级ID</param>
        /// <param name="writeAndRead">读写分离</param>
        /// <returns></returns>
        Task<IEnumerable<CourseCategoryDto>> GetTreeListAsync(long? parentId, bool? enable = null, string? keyword = null, WriteRoRead writeAndRead = WriteRoRead.Read, bool includeNone = false);

        /// <summary>
        /// 更新一条数据
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="reqDto">请求DTO</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(long id, CourseCategoryReqDto reqDto);

        /// <summary>
        /// 根据条件级联删除数据
        /// </summary>
        /// <param name="funcWhere">删除条件</param>
        /// <returns></returns>
        Task<bool> DeleteCascadeAsync(Expression<Func<CourseCategory, bool>> funcWhere);

        /// <summary>
        /// 获取树形目录列表（缓存）
        /// </summary>
        /// <param name="cacheKey">缓存键</param>
        /// <param name="parentId">父级ID</param>
        /// <returns></returns>
        Task<IEnumerable<CourseCategoryDto>> GetTreeListByCacheAsync(string cacheKey, long? parentId);

        /// <summary>
        /// 获取客户端树形目录列表（缓存）
        /// </summary>
        /// <param name="cacheKey">缓存键</param>
        /// <param name="parentId">父级ID</param>
        /// <returns></returns>
        Task<IEnumerable<CourseCategoryClientDto>> GetClientTreeListByCacheAsync(string cacheKey, long? parentId);
    }
}

