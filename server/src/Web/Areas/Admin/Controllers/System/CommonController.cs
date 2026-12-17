using Core.Extensions;
using Contracts.Modules.System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;
using Core.Constants;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 通用公共接口 (枚举、字典等)
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/system/common")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize]
    public class CommonController(IDictService dictService) : ControllerBase
    {
        private readonly IDictService _dictService = dictService;
        // Cache: EnumName -> EnumType
        private static readonly ConcurrentDictionary<string, Type> _enumTypeCache = new(StringComparer.OrdinalIgnoreCase);
        private static bool _isInitialized;
        private static readonly object _lock = new();

        /// <summary>
        /// 枚举反射缓存初始化（幂等，首次调用执行一次；与字典服务无关，仅枚举查询用）
        /// </summary>
        static CommonController()
        {
            InitializeCore();
        }

        private static void InitializeCore()
        {
            if (_isInitialized)
            {
                return;
            }

            lock (_lock)
            {
                if (_isInitialized)
                {
                    return;
                }

                // Scan Core and Domain assemblies (and legacy Model/Common if needed)
                var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                    .Where(static a => a.FullName != null &&
                               (a.FullName.StartsWith("Core") ||
                                a.FullName.StartsWith("Domain") ||
                                a.FullName.StartsWith("Model") ||
                                a.FullName.StartsWith("Common")))
                    .ToArray();

                foreach (var assembly in assemblies)
                {
                    var enumTypes = assembly.GetTypes().Where(static t => t.IsEnum);
                    foreach (var type in enumTypes)
                    {
                        _enumTypeCache.TryAdd(type.Name, type);
                    }
                }
                _isInitialized = true;
            }
        }

        /// <summary>
        /// 获取单个枚举列表
        /// </summary>
        /// <param name="name">枚举名称 (e.g. QuestionType)</param>
        /// <returns></returns>
        [HttpGet("enums/{name}")]
        public IActionResult Get(string name)
        {
            if (_enumTypeCache.TryGetValue(name, out var type))
            {
                var result = EnumExtensions.ToList(type);
                return Ok(result);
            }
            return NotFound($"Enum {name} not found.");
        }

        /// <summary>
        /// 批量获取枚举
        /// </summary>
        /// <param name="names">逗号分隔的枚举名称</param>
        /// <returns></returns>
        [HttpGet("enums/batch")]
        public IActionResult GetBatch(string names)
        {
            var result = new Dictionary<string, object>();
            if (string.IsNullOrWhiteSpace(names))
            {
                return Ok(result);
            }

            var nameList = names.Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (var name in nameList)
            {
                var trimName = name.Trim();
                if (_enumTypeCache.TryGetValue(trimName, out var type))
                {
                    result[trimName] = EnumExtensions.ToList(type);
                }
            }
            return Ok(result);
        }

        /// <summary>
        /// 按字典类型码取选项列表（业务页下拉/标签；仅返回启用数据，按排序升序）
        /// 示例：GET /api/admin/system/common/dict/sys_user_sex
        /// </summary>
        [HttpGet("dict/{typeCode}")]
        [ProducesResponseType(typeof(List<Domain.Dtos.System.DictOptionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDict([FromRoute] string typeCode)
        {
            var options = await _dictService.GetOptionsAsync(typeCode);
            return Ok(options);
        }

        /// <summary>
        /// 按多个字典类型码批量取选项列表（逗号分隔，缺省/停用类型不到结果 key）
        /// 示例：GET /api/admin/system/common/dict/batch?typeCodes=sys_user_sex,sys_user_status
        /// </summary>
        [HttpGet("dict/batch")]
        [ProducesResponseType(typeof(Dictionary<string, List<Domain.Dtos.System.DictOptionDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDictBatch([FromQuery] string typeCodes)
        {
            var result = await _dictService.GetOptionsBatchAsync(
                typeCodes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
            return Ok(result);
        }
    }
}
