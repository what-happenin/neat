using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace Services.Testing.Qo
{
    /// <summary>
    /// 题目质量检查器（MVP 最小版）
    /// 检查规则：
    /// 1. 缺失题干/答案
    /// 2. 答案不在选项内（选择题）
    /// 3. 选项重复
    /// 4. 题型不合法
    /// </summary>
    public static class QualityChecker
    {
        private static readonly HashSet<string> ValidTypes = new(new[] { "单选", "多选", "判断", "填空", "简答" });

        /// <summary>
        /// 检查题目质量，返回问题列表
        /// </summary>
        /// <param name="resultJson">题目识别结果 JSON</param>
        /// <returns>问题列表（空列表表示通过）</returns>
        public static List<string> Check(string? resultJson)
        {
            var issues = new List<string>();
            if (string.IsNullOrWhiteSpace(resultJson))
            {
                issues.Add("识别结果为空");
                return issues;
            }

            try
            {
                var jo = JObject.Parse(resultJson);

                // 1. 检查题型
                var type = jo["type"]?.ToString();
                if (string.IsNullOrWhiteSpace(type))
                {
                    issues.Add("缺失题型");
                }
                else if (!ValidTypes.Contains(type))
                {
                    issues.Add($"题型不合法：{type}");
                }

                // 2. 检查题干
                var stem = jo["stem"]?.ToString();
                if (string.IsNullOrWhiteSpace(stem))
                {
                    issues.Add("缺失题干");
                }

                // 3. 检查答案
                var answer = jo["answer"]?.ToString();
                if (string.IsNullOrWhiteSpace(answer))
                {
                    issues.Add("缺失答案");
                }

                // 4. 选择题特殊检查
                if (type == "单选" || type == "多选")
                {
                    var options = ExtractOptions(jo);
                    if (options.Count == 0)
                    {
                        issues.Add("选择题缺失选项");
                    }
                    else
                    {
                        // 检查选项重复
                        var duplicates = options.GroupBy(x => x.Value)
                                                .Where(g => g.Count() > 1)
                                                .Select(g => g.Key)
                                                .ToList();
                        if (duplicates.Any())
                        {
                            issues.Add($"选项重复：{string.Join(", ", duplicates)}");
                        }

                        // 检查答案是否在选项内
                        if (!string.IsNullOrWhiteSpace(answer))
                        {
                            var answerKeys = answer.Split(new[] { ',', '，', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                                   .Select(x => x.Trim().ToUpper())
                                                   .ToList();
                            var optionKeys = options.Keys.Select(k => k.ToUpper()).ToHashSet();
                            var invalidAnswers = answerKeys.Where(a => !optionKeys.Contains(a)).ToList();
                            if (invalidAnswers.Any())
                            {
                                issues.Add($"答案不在选项内：{string.Join(", ", invalidAnswers)}");
                            }
                        }
                    }
                }
            }
            catch
            {
                issues.Add("识别结果格式错误");
            }

            return issues;
        }

        /// <summary>
        /// 判断题目是否通过最低合格标准（题型合法 + 有题干 + 有答案）
        /// </summary>
        public static bool IsMinimallyValid(string? resultJson)
        {
            if (string.IsNullOrWhiteSpace(resultJson)) return false;

            try
            {
                var jo = JObject.Parse(resultJson);
                var type = jo["type"]?.ToString();
                var stem = jo["stem"]?.ToString();
                var answer = jo["answer"]?.ToString();

                return !string.IsNullOrWhiteSpace(type) &&
                       ValidTypes.Contains(type) &&
                       !string.IsNullOrWhiteSpace(stem) &&
                       !string.IsNullOrWhiteSpace(answer);
            }
            catch
            {
                return false;
            }
        }

        private static Dictionary<string, string> ExtractOptions(JObject jo)
        {
            var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            // 尝试从 options 数组提取
            var optionsArray = jo["options"] as JArray;
            if (optionsArray != null && optionsArray.Count > 0)
            {
                var keys = new[] { "A", "B", "C", "D", "E", "F" };
                for (int i = 0; i < optionsArray.Count && i < keys.Length; i++)
                {
                    var val = optionsArray[i]?.ToString();
                    if (!string.IsNullOrWhiteSpace(val))
                    {
                        options[keys[i]] = val;
                    }
                }
            }
            else
            {
                // 尝试从 optionA-optionD 提取
                foreach (var key in new[] { "A", "B", "C", "D", "E", "F" })
                {
                    var val = jo[$"option{key}"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(val))
                    {
                        options[key] = val;
                    }
                }
            }

            return options;
        }
    }
}

