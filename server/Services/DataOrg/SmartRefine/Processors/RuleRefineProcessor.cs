using System.Threading.Tasks;
using Model.Dtos.DataOrg;
using System.Collections.Generic;

namespace Services.DataOrg.SmartRefine.Processors
{
    public class RuleRefineProcessor : IRefineProcessor
    {
        public async Task<RefineResult> ProcessAsync(object rawData, RefineConfig config)
        {
            // 规则处理引擎 (Rule Engine) 实现
            // 目前实现基础的数据清洗规则：
            // 1. 字符串去重首尾空格 (Trim)
            // 2. 字符串 "null"/"NULL" 转为 null
            // 3. 空字符串处理
            
            var resultData = new Dictionary<string, object?>();
            var issues = new List<RefineIssue>();

            try 
            {
                // 尝试将输入转换为字典
                IDictionary<string, object>? inputDict = null;
                if (rawData is IDictionary<string, object> dict)
                {
                    inputDict = dict;
                }
                else if (rawData != null)
                {
                    // 尝试 Newtonsoft 转换 (如果传入的是 JObject 或其他)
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

                        // 规则应用
                        if (value is string strVal)
                        {
                            if (string.IsNullOrWhiteSpace(strVal))
                            {
                                // 规则: 空白字符视为空
                                value = null; 
                            }
                            else
                            {
                                // 规则: Trim
                                var trimmed = strVal.Trim();
                                
                                // 规则: "null" -> null
                                if (string.Equals(trimmed, "null", StringComparison.OrdinalIgnoreCase))
                                {
                                    value = null;
                                }
                                else
                                {
                                    value = trimmed;
                                }
                            }
                        }

                        resultData[key] = value;
                    }
                }
                else
                {
                    // 无法处理的数据格式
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
    }
}
