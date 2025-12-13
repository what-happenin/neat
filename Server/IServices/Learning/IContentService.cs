using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using Common.Emums;
using Common.Helpers;
using Model.Models.Learning;
using Model.ViewModels;
using Model.ViewModels.Learning;
using Model.ViewModels.Common;

namespace IServices.Learning
{
    /// <summary>
    /// 章节内容服务接口
    /// </summary>
    public interface IContentService : IBaseService
    {
        /// <summary>
        /// 内容下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        /// <param name="query">查询参数</param>
        /// <param name="writeAndRead">读写模式</param>
        /// <returns>选项结果</returns>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(ContentParameter query, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取内容列表（对象化查询参数）
        /// 支持按章节ID、内容类型、难度级别、启用状态等条件筛选
        /// </summary>
        /// <param name="pageParam">分页参数</param>
        /// <param name="searchParam">搜索参数</param>
        /// <param name="writeAndRead">读写模式</param>
        /// <returns>分页内容列表</returns>
        Task<PaginationList<ContentDto>> GetPageAsync(PageParamater pageParam, ContentParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 新增内容（支持同时维护关联关系）
        /// </summary>
        /// <param name="reqDto">请求 DTO</param>
        /// <returns>新增的内容实体</returns>
        Task<Content> AddAsync(ContentReqDto reqDto);

        /// <summary>
        /// 更新内容（按ID）
        /// </summary>
        /// <param name="id">内容ID</param>
        /// <param name="reqDto">请求 DTO</param>
        /// <returns>是否成功</returns>
        Task<bool> UpdateAsync(long id, ContentReqDto reqDto);

        /// <summary>
        /// 获取内容所属章节名称
        /// </summary>
        /// <param name="contentId">内容ID</param>
        /// <returns>章节名称</returns>
        Task<string?> GetChapterNameAsync(long contentId);

        /// <summary>
        /// 根据条件删除内容（软删）
        /// </summary>
        /// <param name="funcWhere">删除条件</param>
        /// <returns>是否成功</returns>
        Task<bool> DeleteAsync(Expression<Func<Content, bool>> funcWhere);
    }
}
