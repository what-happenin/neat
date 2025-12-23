using AutoMapper;
using API.Filters;
using Common.Emums;
using Common.Extensions;
using Common.Infrastructure.IO.Abstractions;
using IServices.Testing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Model.Models;
using Model.Models.Testing;
using Model.ViewModels;
using Model.ViewModels.Testing;
using Common.Helpers;
using Common.Infrastructure.IO.Models;
using Common.Infrastructure.IO.Factories;

namespace API.Controllers.Testing
{
    /// <summary>
    /// 题目管理
    /// </summary>
    [Route("testing/question")]
    [ApiController]

    [ApiExplorerSettings(GroupName = "testing")] // 指定该控制器属于 'testing' 分组
    public class QuestionController(
        IQuestionService questionService,
        IMapper mapper,
        DataExporterFactory exporterFactory,
        DataImporterFactory importerFactory,
        ILogger<QuestionController> logger) : ControllerBase
    {
        private readonly IQuestionService _questionService = questionService;
        private readonly IMapper _mapper = mapper;
        private readonly DataExporterFactory _exporterFactory = exporterFactory;
        private readonly DataImporterFactory _importerFactory = importerFactory;
        private readonly ILogger<QuestionController> _logger = logger;

        #region 管理员接口

        /// <summary>
        /// 题目下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> Options([FromQuery] QuestionParameter query)
        {
            if (query == null) query = new QuestionParameter();
            if (query.Limit <= 0) query.Limit = 20;
            if (query.Limit > 100) query.Limit = 100;

            var result = await _questionService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取题目列表（分页 + 对象化查询参数）
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] QuestionParameter searchParam, [FromQuery] PageParamater pageParam)
        {
            // 校验排序字段（如：SortOrder,-Id）
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<QuestionDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }

            var page = await _questionService.GetPageAsync(pageParam, searchParam);

            // x-pagination 响应头
            var paginationMetadata = new
            {
                totalCount = page.TotalCount,
                pageSize = page.PageSize,
                pageIndex = page.PageIndex,
                totalPages = page.TotalPages
            };
            Response.Headers.Append("x-pagination", JsonHelper.ToJson(paginationMetadata));

            return Ok(page.Items);
        }

        /// <summary>
        /// 根据ID获取单个题目
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var entity = await _questionService.QueryAsync<Question>(x => x.Id == id)
                ?? throw new ResponseException($"题目[{id}]不存在或已删除");
            var result = _mapper.Map<QuestionDto>(entity);
            return Ok(result);
        }

        /// <summary>
        /// 新增题目
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] QuestionReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _questionService.AddAsync(reqDto);
            var result = _mapper.Map<QuestionDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改题目
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] QuestionReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _questionService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<QuestionReqDto> patchDocument)
        {
            var entity = await _questionService.QueryAsync<Question>(x => x.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"题目[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<QuestionReqDto>(entity);
            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(dtoToPatch, entity);
            await _questionService.UpdateAsync(entity);
            return NoContent();
        }

        /// <summary>
        /// 删除题目（支持单个）
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _questionService.DeleteAsync(x => x.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除题目
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            await _questionService.DeleteAsync(x => idList.Contains(x.Id));
            return NoContent();
        }

        /// <summary>
        /// 导出题目列表
        /// 功能说明：
        /// 1. 支持与列表查询相同的筛选条件（题库、分类、题型、难度等）
        /// 2. 支持多种格式（Excel, CSV, PDF, Word）
        /// 3. 支持排序（与列表查询保持一致）
        /// 4. 自动应用数据权限（用户只能导出有权限的数据）
        /// 5. 限制最大导出数量，防止数据过大
        /// </summary>
        /// <param name="searchParam">查询参数（与列表查询相同）</param>
        /// <returns>导出的文件</returns>
        /// <response code="200">导出成功，返回文件</response>
        /// <response code="400">参数错误、数据量过大或格式不支持</response>
        /// <response code="500">服务器错误</response>
        [HttpGet("export")]
        public async Task<IActionResult> Export([FromQuery] QuestionParameter searchParam)
        {
            try
            {
                // 1. 获取数据（复用查询逻辑，自动应用数据权限）
                var questions = await _questionService.GetAllForExportAsync(searchParam);

                // 2. 检查是否有数据
                if (questions == null || !questions.Any())
                {
                    return BadRequest(new { message = "没有符合条件的数据" });
                }

                // 3. 获取导出器
                var exporter = _exporterFactory.GetExporter(searchParam.Format ?? "xlsx");

                // 4. 创建导出选项
                var options = new ExportOptions
                {
                    ColumnMapping = QuestionExportConfig.GetColumns(),
                    FileName = $"题目列表_{DateTime.Now:yyyyMMddHHmmss}{exporter.FileExtension}",
                    FormatSpecificOptions = null // 目前没有特定选项
                };

                // 5. 导出
                var bytes = await exporter.ExportAsync(questions, options);

                // 6. 返回文件
                return File(bytes, exporter.MimeType, options.FileName);
            }
            catch (InvalidOperationException ex)
            {
                // 业务异常（如：数据量超限）
                _logger.LogWarning(ex, "导出题目失败：{Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // 系统异常
                _logger.LogError(ex, "导出题目时发生系统错误");
                return StatusCode(500, new { message = "导出失败，请稍后重试" });
            }
        }

        /// <summary>
        /// 下载题目导入模板
        /// 功能说明：
        /// 1. 生成标准的 Excel 模板文件（只有表头，无数据）
        /// 2. 用户下载后填写数据，再通过导入接口上传
        /// 3. 避免用户导入时列名错误、顺序混乱等问题
        /// </summary>
        /// <returns>Excel 模板文件</returns>
        /// <response code="200">模板下载成功</response>
        /// <response code="500">服务器错误</response>
        [HttpGet("import/template")]
        public async Task<IActionResult> DownloadTemplate([FromQuery] string format = "xlsx")
        {
            try
            {
                var importer = _importerFactory.GetImporter("." + format);

                // 使用带选项的模板生成方法
                var options = new TemplateOptions
                {
                    ColumnMapping = QuestionImportConfig.GetColumns(),
                    GetFieldDescription = QuestionImportConfig.GetFieldDescription,
                    MinColumnWidth = 15,
                    MaxColumnWidth = 60
                };

                var result = await importer.GenerateTemplateAsync(options);

                return File(result.Stream, result.ContentType, result.FileName);
            }
            catch (NotSupportedException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "生成导入模板失败");
                return StatusCode(500, new { message = "生成模板失败，请稍后重试" });
            }
        }

        /// <summary>
        /// 从文件导入题目
        /// 功能说明：
        /// 1. 支持批量导入题目
        /// 2. 自动验证数据（基于 DataAnnotations）
        /// 3. 收集所有错误，不会一行报错就停
        /// 4. 返回详细的导入结果（成功条数、失败条数、错误详情）
        /// </summary>
        /// <param name="file">待导入文件</param>
        /// <returns>导入结果</returns>
        /// <response code="200">导入完成（可能部分成功）</response>
        /// <response code="400">文件为空或格式错误</response>
        /// <response code="500">服务器错误</response>

        [HttpPost("import")]
        [RequestSizeLimit(10 * 1024 * 1024)] // 限制文件大小 10MB
        public async Task<IActionResult> Import(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { message = "请选择要导入的文件" });
                }

                var extension = Path.GetExtension(file.FileName).ToLower();
                var importer = _importerFactory.GetImporter(extension);

                var importResult = await importer.ImportAsync<QuestionReqDto>(
                    file.OpenReadStream(),
                    QuestionImportConfig.GetColumns()
                );

                // 批量保存数据（带事务）
                if (importResult.SuccessData.Any())
                {
                    try
                    {
                        await _questionService.AddBatchAsync(importResult.SuccessData);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "批量保存题目失败");

                        // 批量保存失败，将所有成功数据标记为失败
                        var errorMessage = $"批量保存失败：{ex.Message}";
                        foreach (var dto in importResult.SuccessData)
                        {
                            importResult.Errors.Add(new ImportError(0, "保存", errorMessage));
                        }

                        importResult.FailureCount += importResult.SuccessCount;
                        importResult.SuccessCount = 0;
                    }
                }

                return Ok(new
                {
                    totalCount = importResult.TotalCount,
                    successCount = importResult.SuccessCount,
                    failureCount = importResult.FailureCount,
                    hasErrors = importResult.HasErrors,
                    errors = importResult.Errors.Take(100),
                    message = importResult.HasErrors
                        ? $"导入完成，成功 {importResult.SuccessCount} 条，失败 {importResult.FailureCount} 条"
                        : $"导入成功，共 {importResult.SuccessCount} 条"
                });
            }
            catch (NotSupportedException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "导入题目失败：{Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "导入题目时发生系统错误");
                return StatusCode(500, new { message = "导入失败，请稍后重试" });
            }
        }

        #endregion
    }
}

