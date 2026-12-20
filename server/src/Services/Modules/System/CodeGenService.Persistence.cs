using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Core.Infrastructure.Serialization;
using DataAccess.Repositories;
using Domain.Dtos.System;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;
using Contracts.Modules.System;

namespace Services.Modules.System
{
    /// <summary>
    /// 代码生成服务实现（配置持久化部分）
    /// </summary>
    /// <remarks>
    /// CodeGenService 为 partial class：本文件负责「实体生成配置」的读/写/删，
    /// 与 CodeGenService.cs（实体扫描/字段元数据/模板渲染）分离，职责单一。
    /// 每实体一条配置（EntityName 唯一索引），保存采用 upsert 语义。
    /// </remarks>
    public partial class CodeGenService : ICodeGenService
    {
        /// <summary>
        /// 获取已保存配置列表（更新时间倒序）
        /// </summary>
        public async Task<List<CodeGenConfigViewDto>> GetConfigsAsync()
        {
            var entities = await _repository.Query<CodeGenConfig>(asNoTracking: true)
                .OrderByDescending(x => x.ModifiedTime ?? x.CreatedTime)
                .ToListAsync();

            return entities
                .Select(static e => ToViewDto(e))
                .ToList();
        }

        /// <summary>
        /// 按实体名获取单条配置（不存在返回 null）
        /// </summary>
        public async Task<CodeGenConfigViewDto?> GetConfigAsync(string entityName)
        {
            if (string.IsNullOrWhiteSpace(entityName))
            {
                return null;
            }

            var entity = await _repository.Query<CodeGenConfig>(asNoTracking: true)
                .FirstOrDefaultAsync(x => x.EntityName == entityName);

            return entity == null ? null : ToViewDto(entity);
        }

        /// <summary>
        /// 保存/更新配置（upsert：实体名已存在覆盖，否则插入）
        /// </summary>
        public async Task<CodeGenConfigViewDto> SaveConfigAsync(CodeGenConfigDto config)
        {
            var entityName = config.EntityName?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(entityName))
            {
                throw new ArgumentException("实体名不能为空", nameof(config.EntityName));
            }

            var existing = await _repository.Query<CodeGenConfig>()
                .FirstOrDefaultAsync(x => x.EntityName == entityName);

            // 落到实体字段：UniqueFields / FieldOverrides 序列化为 JSON 字符串
            var uniqueJson = (config.UniqueFields ?? []).SerializeJson();
            // FieldOverrides 由 Newtonsoft 绑定为 JToken，序列化为紧凑 JSON 原样存储
            var overrideJson = config.FieldOverrides == null
                ? null
                : JsonConvert.SerializeObject(config.FieldOverrides);

            if (existing == null)
            {
                var entity = new CodeGenConfig
                {
                    EntityName = entityName,
                    ModuleName = config.ModuleName,
                    FeatureName = config.FeatureName,
                    ChineseName = config.ChineseName,
                    GenerateService = config.GenerateService,
                    GenerateController = config.GenerateController,
                    GenerateVueApi = config.GenerateVueApi,
                    GenerateVuePages = config.GenerateVuePages,
                    UniqueFields = uniqueJson,
                    FieldOverrides = overrideJson,
                    GenerateCount = 0,
                    LastGeneratedAt = null,
                };
                await _repository.AddAsync(entity);
                return ToViewDto(entity);
            }

            existing.ModuleName = config.ModuleName;
            existing.FeatureName = config.FeatureName;
            existing.ChineseName = config.ChineseName;
            existing.GenerateService = config.GenerateService;
            existing.GenerateController = config.GenerateController;
            existing.GenerateVueApi = config.GenerateVueApi;
            existing.GenerateVuePages = config.GenerateVuePages;
            existing.UniqueFields = uniqueJson;
            existing.FieldOverrides = overrideJson;
            await _repository.SaveAsync();
            return ToViewDto(existing);
        }

        /// <summary>
        /// 按实体名删除配置
        /// </summary>
        public async Task DeleteConfigAsync(string entityName)
        {
            if (string.IsNullOrWhiteSpace(entityName))
            {
                return;
            }

            await _repository.ExecuteDeleteAsync<CodeGenConfig>(x => x.EntityName == entityName);
        }

        /// <summary>
        /// 生成成功后刷新计数与最近生成时间（由 Controller 在 Generate 成功后调用）
        /// </summary>
        public async Task BumpGenerateCountAsync(string entityName)
        {
            if (string.IsNullOrWhiteSpace(entityName))
            {
                return;
            }

            var existing = await _repository.Query<CodeGenConfig>()
                .FirstOrDefaultAsync(x => x.EntityName == entityName);
            if (existing == null)
            {
                return;
            }

            existing.GenerateCount += 1;
            existing.LastGeneratedAt = DateTime.Now;
            await _repository.SaveAsync();
        }

        /// <summary>
        /// 实体 → 视图 DTO（JSON 字段反序列化回对象）
        /// </summary>
        private static CodeGenConfigViewDto ToViewDto(CodeGenConfig e) => new()
        {
            Id = e.Id,
            EntityName = e.EntityName,
            ModuleName = e.ModuleName ?? string.Empty,
            FeatureName = e.FeatureName ?? string.Empty,
            ChineseName = e.ChineseName ?? string.Empty,
            GenerateService = e.GenerateService,
            GenerateController = e.GenerateController,
            GenerateVueApi = e.GenerateVueApi,
            GenerateVuePages = e.GenerateVuePages,
            UniqueFields = e.UniqueFields.DeserializeJson<List<string>>() ?? [],
            FieldOverrides = ParseJToken(e.FieldOverrides),
            GenerateCount = e.GenerateCount,
            LastGeneratedAt = e.LastGeneratedAt,
            UpdatedAt = e.ModifiedTime ?? e.CreatedTime,
        };

        /// <summary>
        /// JSON 字符串 → JToken（Newtonsoft 原生类型，序列化时原样输出原始 JSON）
        /// </summary>
        private static object? ParseJToken(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                return JToken.Parse(json);
            }
            catch (JsonReaderException)
            {
                return null;
            }
        }
    }
}