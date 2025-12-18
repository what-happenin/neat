using Common.Helpers;
using Common.Infrastructure.IO.Excel;
using Hangfire;
using IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.ViewModels.System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Services.BackgroundJobs.Jobs.Testing;

namespace API.Controllers.Testing
{
    /// <summary>
    /// 题目整理（QO）任务接口（MVP：创建任务、查询进度、导出Excel）
    /// </summary>
    [ApiController]
    [Route("testing/qo")]
    [ApiExplorerSettings(GroupName = "testing")]
    [Authorize]
    public class QoController : ControllerBase
    {
        private readonly IJobService _jobService;
        private readonly IFileAssetService _fileAssetService;
        private readonly IUserService _userService;
        private readonly IExcelExporter _excelExporter;
        private readonly IBackgroundJobClient _backgroundJobClient;

        public QoController(
            IJobService jobService, 
            IFileAssetService fileAssetService, 
            IUserService userService, 
            IExcelExporter excelExporter,
            IBackgroundJobClient backgroundJobClient)
        {
            _jobService = jobService;
            _fileAssetService = fileAssetService;
            _userService = userService;
            _excelExporter = excelExporter;
            _backgroundJobClient = backgroundJobClient;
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
                throw new ResponseException("尚未登录或已超时，请登录后操作", Common.Emums.ErrorCode.TokenExpired);
            }

            // 校验文件资产归属
            var assets = await _fileAssetService.GetByIdsAsync(dto.FileAssetIds.Select(x => (long)x), userId);
            if (assets.Count != dto.FileAssetIds.Count)
            {
                throw new ResponseException("存在无权限的文件或文件不存在");
            }

            // 先以文件数作为总数，后续任务运行时再细分段落与条目
            var job = await _jobService.CreateJobAsync("QO", userId, assets.Count, metaJson: null);

            // 触发 Hangfire 后台任务
            var fileAssetIds = dto.FileAssetIds.Select(x => (long)x).ToList();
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
        /// 导出任务识别结果为 Excel（MVP：根据 JobItem.ResultJson 生成标准列）
        /// </summary>
        [HttpPost("jobs/{id:long}/export")] // format=excel（预留）
        public async Task<IActionResult> Export([FromRoute] long id)
        {
            // 通过数据权限过滤确保只导出本人任务
            var job = await _jobService.GetAsync(id) ?? throw new ResponseException($"任务[{id}]不存在或无权限");
            var items = await _jobService.GetItemsAsync(id);

            var rows = new List<IDictionary<string, object?>>();
            foreach (var it in items)
            {
                var dict = TryParseResult(it.ResultJson);
                // 附带 issues 信息，便于用户筛选
                if (!string.IsNullOrWhiteSpace(it.IssuesJson))
                {
                    dict["issues"] = it.IssuesJson;
                }
                rows.Add(dict);
            }

            var stream = await _excelExporter.ExportAsync(rows);
            var fileName = $"qo-job-{id}-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        private static IDictionary<string, object?> TryParseResult(string? resultJson)
        {
            var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            {
                ["type"] = null, ["stem"] = null,
                ["optionA"] = null, ["optionB"] = null, ["optionC"] = null, ["optionD"] = null,
                ["answer"] = null, ["analysis"] = null,
                ["difficulty"] = null, ["knowledgePoints"] = null, ["score"] = null,
                ["source"] = null, ["updatedAt"] = DateTime.Now
            };

            if (string.IsNullOrWhiteSpace(resultJson)) return dict;
            try
            {
                var jo = JsonConvert.DeserializeObject<JObject>(resultJson);
                if (jo == null) return dict;

                void Set(string key, JToken? token)
                {
                    if (token == null) return;
                    dict[key] = token.Type switch
                    {
                        JTokenType.Array => string.Join(",", token.Values<string>()),
                        JTokenType.Object => token.ToString(Formatting.None),
                        _ => (object?)token.ToString()
                    };
                }

                Set("type", jo["type"]);
                Set("stem", jo["stem"]);
                // 兼容 options 数组与 A-D 键
                var options = jo["options"] as JArray;
                if (options != null)
                {
                    if (options.Count > 0) dict["optionA"] = options[0]?.ToString();
                    if (options.Count > 1) dict["optionB"] = options[1]?.ToString();
                    if (options.Count > 2) dict["optionC"] = options[2]?.ToString();
                    if (options.Count > 3) dict["optionD"] = options[3]?.ToString();
                }
                else
                {
                    Set("optionA", jo["optionA"]);
                    Set("optionB", jo["optionB"]);
                    Set("optionC", jo["optionC"]);
                    Set("optionD", jo["optionD"]);
                }
                Set("answer", jo["answer"]);
                Set("analysis", jo["analysis"]);
                Set("difficulty", jo["difficulty"]);
                Set("knowledgePoints", jo["knowledgePoints"]);
                Set("score", jo["score"]);
                Set("source", jo["source"]);
            }
            catch
            {
                // 忽略解析错误，导出空行 + issues 由上层填充
            }
            return dict;
        }
    }
}

