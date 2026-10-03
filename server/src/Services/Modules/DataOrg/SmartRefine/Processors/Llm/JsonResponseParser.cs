using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Services.Modules.DataOrg.SmartRefine.Abstractions;

namespace Services.Modules.DataOrg.SmartRefine.Processors.Llm
{
    public class JsonResponseParser : IRefineResultParser
    {
        private readonly ILogger<JsonResponseParser> _logger;

        public JsonResponseParser(ILogger<JsonResponseParser> logger)
        {
            _logger = logger;
        }

        public object Parse(string content)
        {
            var jsonContent = ExtractJson(content);
            return JsonConvert.DeserializeObject<object>(jsonContent) ?? new object();
        }

        public List<object> ParseBatch(string content, int expectedCount)
        {
            var jsonContent = ExtractJson(content);
            try
            {
                var list = JsonConvert.DeserializeObject<List<object>>(jsonContent);
                return list ?? new List<object>();
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Batch JSON 解析失败。原始内容: {Content}", content);
                // 尝试作为单个对象解析（应对 LLM 偶尔只返回一个对象的情况）
                try
                {
                    var singleObj = JsonConvert.DeserializeObject<object>(jsonContent);
                    if (singleObj != null)
                    {
                        return new List<object> { singleObj };
                    }
                    throw;
                }
                catch
                {
                    throw ex; // 抛出原始异常
                }
            }
        }

        private string ExtractJson(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return string.Empty;
            }

            content = content.Trim();
            // 移除 Markdown 代码块标记
            if (content.StartsWith("```json"))
            {
                content = content.Substring(7);
            }
            else if (content.StartsWith("```"))
            {
                content = content.Substring(3);
            }

            if (content.EndsWith("```"))
            {
                content = content.Substring(0, content.Length - 3);
            }

            return content.Trim();
        }
    }
}
