using Core.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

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
    public class CommonController : ControllerBase
    {
        // Cache: EnumName -> EnumType
        private static readonly ConcurrentDictionary<string, Type> _enumTypeCache = new(StringComparer.OrdinalIgnoreCase);
        private static bool _isInitialized;
        private static readonly object _lock = new();

        public CommonController()
        {
            Initialize();
        }

        private void Initialize()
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
                // Call EnumHelper.ToList<T>() using reflection since T is dynamic
                var method = typeof(EnumHelper).GetMethod("ToList")?.MakeGenericMethod(type);
                var result = method?.Invoke(null, null);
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
                    var method = typeof(EnumHelper).GetMethod("ToList")?.MakeGenericMethod(type);
                    var list = method?.Invoke(null, null);
                    if (list != null)
                    {
                        result[trimName] = list;
                    }
                }
            }
            return Ok(result);
        }
    }
}
