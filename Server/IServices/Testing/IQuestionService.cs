using Common.Emums;
using Common.Helpers;
using Common.Infrastructure.IO.Models;
using Model.Models;
using Model.Models.Testing;
using Model.ViewModels;
using Model.ViewModels.Common;
using Model.ViewModels.Testing;
using System;
using System.Linq.Expressions;

namespace IServices.Testing
{
    /// <summary>
    /// 题目服务接口
    /// </summary>
    public interface IQuestionService : IBaseService
    {
        /// <summary>
        /// 题目下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        Task<OptionsResult<OptionDto>> GetOptionsAsync(QuestionParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取题目列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<QuestionDto>> GetPageAsync(PageParamater pageParam, QuestionParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 获取题目列表用于导出（不分页，带数量限制）
        /// </summary>
        /// <param name="searchParam">查询参数</param>
        /// <param name="maxRows">最大导出行数，默认 50000 条</param>
        /// <returns>题目列表</returns>
        Task<List<QuestionDto>> GetAllForExportAsync(QuestionParameter searchParam, int maxRows = 50000);

        /// <summary>
        /// 导入题目
        /// </summary>
        /// <param name="fileStream">文件流</param>
        /// <param name="fileExtension">文件扩展名（.xlsx, .csv）</param>
        /// <returns>导入结果摘要</returns>
        Task<ImportResult<QuestionReqDto>> ImportAsync(Stream fileStream, string fileExtension);

        /// <summary>
        /// 生成导入模板
        /// </summary>
        /// <param name="format">格式（xlsx, csv）</param>
        /// <returns>模板文件结果</returns>
        Task<ExportResult> GenerateTemplateAsync(string format);

        /// <summary>
        /// 新增题目
        /// </summary>
        Task<Question> AddAsync(QuestionReqDto reqDto);

        Task<IEnumerable<Question>> AddBatchAsync(IEnumerable<QuestionReqDto> reqDtos);

        /// <summary>
        /// 更新题目（按ID）
        /// </summary>
        Task<bool> UpdateAsync(long id, QuestionReqDto reqDto);

        /// <summary>
        /// 根据条件删除题目（软删）
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<Question, bool>> funcWhere);

        /// <summary>
        /// 简单存在性判断：同题库与分类下，题干（规范化后）与答案一致视为重复。
        /// </summary>
        Task<bool> ExistsAsync(long questionBankId, long categoryId, string stem, string? answer);
    }
}
