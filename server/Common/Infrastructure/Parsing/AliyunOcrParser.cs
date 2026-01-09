
using AlibabaCloud.TeaUtil.Models;
using AlibabaCloud.OpenApiClient.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AlibabaCloud.SDK.Ocr_api20210707.Models;
using AlibabaCloud.SDK.Ocr_api20210707;

namespace Common.Infrastructure.Parsing
{
    /// <summary>
    /// OCR 解析器 (基于阿里云 OCR - RecognizeAllText 统一接口) -- 还有一个旧版接口
    /// </summary>
    public class AliyunOcrParser : IDocumentParser
    {
        private readonly Client _client;
        private readonly ILogger<AliyunOcrParser> _logger;
        private readonly bool _isEnabled;

        public AliyunOcrParser(
            IConfiguration configuration, 
            ILogger<AliyunOcrParser> logger)
        {
            _logger = logger;

            var aliyunSection = configuration.GetSection("Aliyun");
            var ocrSection = aliyunSection.GetSection("Ocr");

            var accessKeyId = aliyunSection["AccessKeyId"] ?? configuration["Aliyun:AccessKeyId"];
            var accessKeySecret = aliyunSection["AccessKeySecret"] ?? configuration["Aliyun:AccessKeySecret"];
            var endpoint = ocrSection["Endpoint"] ?? configuration["Aliyun:OcrEndpoint"] ?? "ocr.cn-shanghai.aliyuncs.com";

            if (!string.IsNullOrEmpty(accessKeyId) && !string.IsNullOrEmpty(accessKeySecret))
            {
                var config = new Config
                {
                    AccessKeyId = accessKeyId,
                    AccessKeySecret = accessKeySecret,
                    Endpoint = endpoint
                };
                _client = new Client(config);
                _isEnabled = true;
            }
            else
            {
                _isEnabled = false;
                _logger.LogWarning("Aliyun OCR 未配置 (Aliyun:AccessKeyId/Secret)，OCR 解析将不可用。");
            }
        }

        public bool CanHandle(string fileExtension)
        {
            if (!_isEnabled) return false;
            var ext = fileExtension?.ToLower();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".pdf";
        }

        public async Task<List<object>> ParseAsync(Stream stream, object? context = null)
        {
            var segments = new List<object>();
            if (!_isEnabled) return segments;

            try
            {
                // 1. 获取公网 URL (从上下文传入)
                string? url = context as string;
                if (string.IsNullOrEmpty(url) || !url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    segments.Add("[Error] OCR 解析失败: 缺少有效的公网 URL。请确保文件已上传并传入 Public URL。");
                    return segments;
                }

                // 2. 调用阿里云 OCR (使用 RecognizeAllTextRequest - 统一文字识别)
                // 文档: https://help.aliyun.com/zh/ocr/developer-reference/api-ocr-api-2021-07-07-recognizealltext
                var request = new RecognizeAllTextRequest
                {
                    Url = url,          // 注意: 新版接口参数名为 Url
                    Type = "General",   // 通用文字识别模式
                    OutputCoordinate = "points"
                };
                
                var response = await _client.RecognizeAllTextAsync(request);
                
                if (response?.Body?.Data != null)
                {
                    // RecognizeAllText 返回结果通常在 Content 中 (具体结构取决于 Type)
                    // 对于 General，通常返回完整文本
                    if (!string.IsNullOrEmpty(response.Body.Data.Content))
                    {
                         // 尝试检测 Content 是否为 JSON 数组字符串 (针对某些特殊模式)
                         var content = response.Body.Data.Content.Trim();
                         if (content.StartsWith("[") && content.EndsWith("]"))
                         {
                             try 
                             {
                                 var list = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(content);
                                 if (list != null)
                                 {
                                     foreach(var item in list) segments.Add(item);
                                     return segments;
                                 }
                             }
                             catch {}
                         }

                         // 默认作为一个整体返回
                         segments.Add(response.Body.Data.Content);
                    }
                    // 如果 Content 为空，尝试查找其他字段 (视具体 SDK 响应模型而定，此处作为备选)
                    // 注意: 不同 Type 返回结构不同，建议通过调试确认
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OCR 解析异常");
                segments.Add($"[Error] OCR 解析失败: {ex.Message}");
            }

            return segments;
        }
    }
}
