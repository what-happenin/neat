using Newtonsoft.Json;


namespace Services.Modules.Testing.Qo
{
    /// <summary>
    /// 题目质量检查器（MVP 最小版，新增对象重载）
    /// 规则：
    /// 1. 缺失题型/题干/答案
    /// 2. 题型不合法
    /// 3. 选择题：选项缺失/重复/答案不在选项内
    /// </summary>
    public static class QualityChecker
    {
        private static readonly HashSet<string> ValidTypes = ["单选", "多选", "判断", "填空", "简答"];

        // 新增：对象版检查
        public static List<string> Check(QoRecognizedQuestionDto dto)
        {
            var issues = new List<string>();
            var type = dto?.type?.Trim();

            if (string.IsNullOrWhiteSpace(type))
            {
                issues.Add("缺失题型");
            }
            else if (!ValidTypes.Contains(type))
            {
                issues.Add($"题型不合法：{type}");
            }

            if (string.IsNullOrWhiteSpace(dto?.stem))
            {
                issues.Add("缺失题干");
            }

            if (string.IsNullOrWhiteSpace(dto?.answer))
            {
                issues.Add("缺失答案");
            }

            if (type is "单选" or "多选")
            {
                var opts = dto?.options ?? new List<string>();
                if (opts.Count == 0)
                {
                    issues.Add("选择题缺失选项");
                }
                else
                {
                    var trimmed = opts.Select(x => (x ?? "").Trim()).ToList();
                    var duplicates = trimmed.GroupBy(x => x).Where(g => g.Key != "" && g.Count() > 1).Select(g => g.Key).ToList();
                    if (duplicates.Any())
                    {
                        issues.Add($"选项重复：{string.Join(", ", duplicates)}");
                    }

                    if (!string.IsNullOrWhiteSpace(dto?.answer))
                    {
                        var answerKeys = dto.answer.Split(new[] { ',', '，' }, StringSplitOptions.RemoveEmptyEntries)
                                                       .Select(x => x.Trim().ToUpper()).ToList();
                        var validLetters = Enumerable.Range(0, trimmed.Count).Select(i => ((char)('A' + i)).ToString()).ToHashSet();
                        var invalid = answerKeys.Where(a => !validLetters.Contains(a)).ToList();
                        if (invalid.Any())
                        {
                            issues.Add($"答案不在选项内：{string.Join(", ", invalid)}");
                        }
                    }
                }
            }

            return issues;
        }

        public static bool IsMinimallyValid(QoRecognizedQuestionDto dto)
        {
            return dto != null
                && !string.IsNullOrWhiteSpace(dto.type)
                && ValidTypes.Contains(dto.type)
                && !string.IsNullOrWhiteSpace(dto.stem)
                && !string.IsNullOrWhiteSpace(dto.answer);
        }

        // 兼容：字符串入口内部转为对象后复用
        public static List<string> Check(string? resultJson)
        {
            if (string.IsNullOrWhiteSpace(resultJson))
            {
                return new List<string> { "识别结果为空" };
            }

            try
            {
                var dto = JsonConvert.DeserializeObject<QoRecognizedQuestionDto>(resultJson) ?? new QoRecognizedQuestionDto();
                return Check(dto);
            }
            catch
            {
                // 回退到旧逻辑（极端场景）
                return new List<string> { "识别结果格式错误" };
            }
        }

        public static bool IsMinimallyValid(string? resultJson)
        {
            if (string.IsNullOrWhiteSpace(resultJson))
            {
                return false;
            }

            try
            {
                var dto = JsonConvert.DeserializeObject<QoRecognizedQuestionDto>(resultJson) ?? new QoRecognizedQuestionDto();
                return IsMinimallyValid(dto);
            }
            catch
            {
                return false;
            }
        }
    }
}
