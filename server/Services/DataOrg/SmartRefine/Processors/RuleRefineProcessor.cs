using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Domain.Dtos.DataOrg;
using Domain.Dtos.DataOrg.SmartRefine;
using System.Collections.Generic;

namespace Services.DataOrg.SmartRefine.Processors
{
    public class RuleRefineProcessor : IRefineProcessor
    {
        public async Task<RefineResult> ProcessAsync(object rawData, RefineConfig config)
        {
            // 规则处理引擎 (Rule Engine) 增强版
            // 1. 全角转半角
            // 2. 移除不可见控制字符
            // 3. 智能 Trim
            // 4. 标准化 Null 值 (null, NULL, N/A, 无, -, etc.)
            
            var resultData = new Dictionary<string, object?>();
            var issues = new List<RefineIssue>();

            try 
            {
                IDictionary<string, object>? inputDict = null;
                if (rawData is IDictionary<string, object> dict)
                {
                    inputDict = dict;
                }
                else if (rawData != null)
                {
                    try 
                    {
                        inputDict = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(
                            Newtonsoft.Json.JsonConvert.SerializeObject(rawData));
                    }
                    catch {}
                }

                if (inputDict != null)
                {
                    foreach (var kvp in inputDict)
                    {
                        var key = kvp.Key;
                        object? value = kvp.Value;

                        if (value is string strVal)
                        {
                            value = CleanString(strVal);
                        }

                        resultData[key] = value;
                    }
                }
                else
                {
                    resultData["_RawData"] = rawData;
                    issues.Add(new RefineIssue { Code = "FormatError", Message = "无法识别的数据格式" });
                }
            }
            catch (Exception ex)
            {
                issues.Add(new RefineIssue { Code = "SystemError", Message = ex.Message });
            }
            
            return await Task.FromResult(new RefineResult
            {
                IsSuccess = issues.Count == 0,
                Data = resultData,
                Issues = issues
            });
        }

        public async Task<List<RefineResult>> ProcessBatchAsync(List<object> rawDataList, RefineConfig config)
        {
            var results = new List<RefineResult>();
            foreach (var item in rawDataList)
            {
                results.Add(await ProcessAsync(item, config));
            }
            return results;
        }

        /// <summary>
        /// 综合清洗字符串
        /// </summary>
        public static string? CleanString(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;

            // 1. 移除控制字符 (除了常见空白符)
            input = RemoveControlChars(input);

            // 2. 全角转半角
            input = ToHalfWidth(input);

            // 3. Trim
            input = input.Trim();

            // 4. 空值标准化
            if (string.IsNullOrWhiteSpace(input)) return null;
            
            var upper = input.ToUpperInvariant();
            if (upper == "NULL" || upper == "N/A" || upper == "UNDEFINED" || input == "无" || input == "-")
            {
                return null;
            }

            return input;
        }

        private static string ToHalfWidth(string input)
        {
            char[] c = input.ToCharArray();
            for (int i = 0; i < c.Length; i++)
            {
                if (c[i] == 12288)
                {
                    c[i] = (char)32;
                    continue;
                }
                if (c[i] > 65280 && c[i] < 65375)
                    c[i] = (char)(c[i] - 65248);
            }
            return new string(c);
        }

        private static string RemoveControlChars(string input)
        {
             // 简单移除 ASCII 控制字符 (0-31, 127) 但保留 \n \r \t
             var sb = new StringBuilder(input.Length);
             foreach(var ch in input)
             {
                 if (!char.IsControl(ch) || ch == '\r' || ch == '\n' || ch == '\t')
                 {
                     sb.Append(ch);
                 }
             }
             return sb.ToString();
        }
    }
}
