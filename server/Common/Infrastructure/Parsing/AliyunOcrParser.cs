using AlibabaCloud.SDK.Ocr20191230;
using AlibabaCloud.SDK.Ocr20191230.Models;
using AlibabaCloud.TeaUtil.Models;
using AlibabaCloud.OpenApiClient.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Common.Infrastructure.Parsing
{
    /// <summary>
    /// OCR 解析器 (基于阿里云 OCR)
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

                // 2. 调用阿里云 OCR (使用 RecognizeCharacterRequest - 通用文字识别)
                var request = new RecognizeCharacterRequest
                {
                    ImageURL = url,
                    OutputProbability = false
                };
                
                var response = await _client.RecognizeCharacterAsync(request);
                
                if (response?.Body?.Data != null)
                {
                    // 提取文本内容
                    // RecognizeCharacter 返回 Data.Results (List<RecognizeCharacterResponseBodyDataResults>)
                    if (response.Body.Data.Results != null)
                    {
                         foreach (var res in response.Body.Data.Results)
                         {
                             if (!string.IsNullOrEmpty(res.Text))
                             {
                                 segments.Add(res.Text);
                             }
                         }
                    }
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
