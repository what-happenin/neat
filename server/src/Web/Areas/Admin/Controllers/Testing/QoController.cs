using Core.Exceptions;
using Hangfire;
using Contracts;
using Contracts.Testing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Newtonsoft.Json;
using Services.Shared.BackgroundJobs.Jobs.Testing;
using Core.Infrastructure.IO.Abstractions;

namespace Web.Areas.Admin.Controllers.Testing
{
    /// <summary>
    /// 题目整理（QO）任务接口（MVP：创建任务、查询进度、导出Excel、批量入库）
    /// </summary>
    [Area("Admin")]
    [ApiController]
    [Route("api/admin/testing/qo")]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize]
    public class QoController : ControllerBase
    {
        private readonly IJobService _jobService;
        private readonly IFileAssetService _fileAssetService;
        private readonly IUserService _userService;
        private readonly IDataExporter _excelExporter;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly IQuestionService _questionService;
        private readonly IMapper _mapper;

        public QoController(
            IJobService jobService,
            IFileAssetService fileAssetService,
            IUserService userService,
            IDataExporter excelExporter,
            IBackgroundJobClient backgroundJobClient,
            IQuestionService questionService,
            IMapper mapper)
        {
            _jobService = jobService;
            _fileAssetService = fileAssetService;
            _userService = userService;
            _excelExporter = excelExporter;
            _backgroundJobClient = backgroundJobClient;
            _questionService = questionService;
            _mapper = mapper;
        }

        /// <summary>
        /// 创建QO任务（最小版：仅创建记录，后续由后台worker处理）
        /// </summary>
        [HttpPost("jobs")]
        public async Task<ActionResult<QoJobCreatedDto>> CreateJob([FromBody] CreateQoJobDto dto)
        {
            if (dto == null || dto.FileAssetIds == null || dto.FileAssetIds.Count == 0)
            {
                throw new ResponseException("请至少选择一个已上传的文件");
            }
            var userId = _userService.GetUserId();
            if (userId <= 0)
            {
                throw new ResponseException("尚未登录或已超时，请登录后操作", Core.Enums.ErrorCode.TokenExpired);
            }

            // 校验文件资产归属
            var assets = await _fileAssetService.GetByIdsAsync(dto.FileAssetIds.Select(x => x), userId);
            if (assets.Count != dto.FileAssetIds.Count)
            {
                throw new ResponseException("存在无权限的文件或文件不存在");
            }

            // TODO[P1]: 全局/用户级配额与并发限制（最简MVP：仅做单次文件数上限校验；后续可接入配置与排队机制）
            const int MAX_FILES_PER_JOB = 20; // 最简阈值，占位可提到配置
            if (assets.Count > MAX_FILES_PER_JOB)
            {
                throw new ResponseException($"单次最多支持 {MAX_FILES_PER_JOB} 个文件（可分批提交）");
            }
            // TODO[P1]: 可接入 JobService 查询当前用户进行中的任务数并限流/排队（如超过N则返回友好提示）

            // 先以文件数作为总数，后续任务运行时再细分段落与条目
            var job = await _jobService.CreateJobAsync("QO", userId, assets.Count, metaJson: null);

            // 触发 Hangfire 后台任务
            var fileAssetIds = dto.FileAssetIds.Select(x => x).ToList();
            _backgroundJobClient.Enqueue<ProcessQoJob>(x => x.ExecuteAsync(job.Id, fileAssetIds));

            return Ok(new QoJobCreatedDto
            {
                JobId = job.Id,
                Total = job.Total
            });
        }

        /// <summary>
        /// 查询任务进度（轮询）
        /// </summary>
        [HttpGet("jobs/{id:long}/progress")]
        public async Task<ActionResult<QoProgressDto>> GetProgress([FromRoute] long id)
        {
            var progress = await _jobService.GetProgressAsync(id);
            return Ok(progress);
        }

        /// <summary>
        /// 一键导入题库库（仅导入通过项）：把当前任务的识别结果批量入库题库
        /// </summary>
        [HttpPost("jobs/{id:long}/import")]
        public async Task<ActionResult<QoImportResultDto>> Import([FromRoute] long id, [FromBody] QoImportRequest req)
        {
            if (req == null || req.QuestionBankId <= 0 || req.CategoryId <= 0)
            {
                throw new ResponseException("请先选择题库与分类");
            }
            var userId = _userService.GetUserId();
            if (userId <= 0)
            {
                throw new ResponseException("尚未登录或已超时，请登录后操作", Core.Enums.ErrorCode.TokenExpired);
            }

            // 权限校验
            var job = await _jobService.GetAsync(id) ?? throw new ResponseException($"任务[{id}]不存在或无权限");

            var items = await _jobService.GetItemsAsync(id);
            // 仅导入“通过项”：最简策略——过滤掉空 ResultJson（JobItemStatus 依赖省略，后续可按状态枚举过滤）
            var okItems = items.Where(static x => !string.IsNullOrWhiteSpace(x.ResultJson)).ToList();

            int imported = 0, skipped = 0, failed = 0;
            var batchKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var it in okItems)
            {
                try
                {
                    var qo = JsonConvert.DeserializeObject<QoRecognizedQuestionDto>(it.ResultJson);
                    if (qo == null || string.IsNullOrWhiteSpace(qo.stem)) { skipped++; continue; }

                    // 通过 AutoMapper 标准化为系统题目结构
                    var reqDto = _mapper.Map<QuestionReqDto>(qo);
                    reqDto.QuestionBankId = req.QuestionBankId;
                    reqDto.CategoryId = req.CategoryId;
                    // 最简：缺省值兜底
                    reqDto.IsActive = true;
                    reqDto.IsVisible = true;
                    if (reqDto.Score == null)
                    {
                        reqDto.Score = 0;
                    }

                    var stem = reqDto.Content ?? string.Empty;
                    var answer = reqDto.Answer ?? string.Empty;
                    var key = $"{stem}\u001f{answer}".Trim();
                    if (batchKeys.Contains(key)) { skipped++; continue; }
                    batchKeys.Add(key);

                    // DB存在性检查（题库+分类+题干+答案）
                    if (await _questionService.ExistsAsync(req.QuestionBankId, req.CategoryId, stem, answer))
                    {
                        skipped++;
                        continue;
                    }

                    await _questionService.AddAsync(reqDto);
                    imported++;
                }
                catch
                {
                    failed++;
                }
            }

            // TODO[P2]: 更强去重与指纹字段（如内容哈希/规范化Key），并给出重复详情
            return Ok(new QoImportResultDto { Imported = imported, Skipped = skipped, Failed = failed });
        }
    }


}
