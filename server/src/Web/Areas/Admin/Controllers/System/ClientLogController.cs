using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Domain.Dtos.System;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 前端日志上报端点（P1）
    /// </summary>
    /// <remarks>
    /// 接收 admin 前端统一 logger 批量上报的明文日志，只写入 Serilog 文件/Seq，不落库。
    /// 与 AuditLogs 平行：本端点记录后端不可见的"前端运行时异常"，不重复上报请求日志。
    /// 未登录/登录页崩溃也可上报，故 AllowAnonymous + 原生 fetch（不带 token）。
    /// 开关：appsettings 的 ClientLogging:Enabled（默认 true）。
    /// </remarks>
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class ClientLogController(ILogger<ClientLogController> logger, IConfiguration configuration) : ControllerBase
    {
        private readonly ILogger<ClientLogController> _logger = logger;
        private readonly IConfiguration _configuration = configuration;

        /// <summary>
        /// 上报前端日志（批量）
        /// 示例：POST /api/client/logs
        /// Body: [{"level":"error","message":"...","stack":"...","module":"/login","occurredAt":"2026-10-07T12:00:00"}]
        /// </summary>
        [HttpPost("/api/client/logs")]
        [AllowAnonymous]
        public IActionResult Post([FromBody] List<ClientLogEntryDto>? entries)
        {
            if (!_configuration.GetValue<bool>("ClientLogging:Enabled", defaultValue: true))
            {
                return NoContent();
            }

            if (entries == null || entries.Count == 0)
            {
                return NoContent();
            }

            // 熔断：单次上报条数封顶，防止异常循环刷爆日志
            const int maxBatch = 200;
            var batch = entries.Count > maxBatch ? entries.Take(maxBatch) : entries;

            foreach (var entry in batch)
            {
                if (string.IsNullOrWhiteSpace(entry.Message))
                {
                    entry.Message = "[空消息]";
                }

                var module = string.IsNullOrWhiteSpace(entry.Module) ? "unknown" : entry.Module;
                var occurred = entry.OccurredAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var message = $"[前端] {entry.Message}{(string.IsNullOrWhiteSpace(entry.Stack) ? "" : $"\n{entry.Stack}")}";
                var structured = new { Module = module, Uri = entry.DocumentUri, Line = entry.Line, Column = entry.Column, OccurredAt = occurred };

                switch (entry.Level?.ToLowerInvariant())
                {
                    case "error":
                    case "fatal":
                        _logger.LogError("{Message} | {Meta}", message, structured);
                        break;
                    case "warn":
                        _logger.LogWarning("{Message} | {Meta}", message, structured);
                        break;
                    case "debug":
                        _logger.LogDebug("{Message} | {Meta}", message, structured);
                        break;
                    case "trace":
                        _logger.LogTrace("{Message} | {Meta}", message, structured);
                        break;
                    default:
                        _logger.LogInformation("{Message} | {Meta}", message, structured);
                        break;
                }
            }

            return NoContent();
        }
    }
}