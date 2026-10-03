using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Services.Modules.Testing.Qo
{
    /// <summary>
    /// 将 AI 返回的 JSON 结果标准化为与前端同构的 QoRecognizedQuestionDto
    /// 兼容：options 数组 / optionA-D；题型同义词；答案大小写/全半角；判断题对/错多写法；知识点数组/逗号串
    /// </summary>
    public static class RecognizedQuestionNormalizer
    {
        private static readonly Dictionary<string, string> TypeMap = new(StringComparer.OrdinalIgnoreCase)
        {
            ["单选"] = "单选",
            ["single"] = "单选",
            ["single_choice"] = "单选",
            ["多选"] = "多选",
            ["multi"] = "多选",
            ["multiple"] = "多选",
            ["multiple_choice"] = "多选",
            ["判断"] = "判断",
            ["truefalse"] = "判断",
            ["tf"] = "判断",
            ["是非"] = "判断",
            ["填空"] = "填空",
            ["blank"] = "填空",
            ["fill"] = "填空",
            ["简答"] = "简答",
            ["short"] = "简答",
            ["qa"] = "简答"
        };

        private static readonly Dictionary<string, string> DifficultyMap = new(StringComparer.OrdinalIgnoreCase)
        {
            ["易"] = "简单",
            ["简单"] = "简单",
            ["easy"] = "简单",
            ["中等"] = "中等",
            ["medium"] = "中等",
            ["normal"] = "中等",
            ["难"] = "困难",
            ["困难"] = "困难",
            ["hard"] = "困难"
        };

        public static QoRecognizedQuestionDto Normalize(string extractedJson, string rawText, long? fileAssetId = null, int? segmentIndex = null)
        {
            var token = JToken.Parse(extractedJson);

            var dto = new QoRecognizedQuestionDto
            {
                type = NormalizeType(GetStr(token, "type")),
                stem = GetStr(token, "stem")?.Trim(),
                options = NormalizeOptions(token),
                answer = NormalizeAnswer(GetStr(token, "answer")),
                analysis = GetStr(token, "analysis")?.Trim(),
                difficulty = NormalizeDifficulty(GetStr(token, "difficulty")),
                knowledgePoints = NormalizeKnowledgePoints(token),
                score = NormalizeScore(token),
                meta = new QoRecognizedMeta
                {
                    rawText = rawText,
                    rawJson = extractedJson,
                    fileAssetId = fileAssetId,
                    segmentIndex = segmentIndex
                }
            };

            // 对不同题型做收尾：
            if (dto.type == "判断")
            {
                // 判断题不需要选项；答案统一为“对/错”
                dto.options = null;
                dto.answer = NormalizeJudge(dto.answer);
            }
            else if (dto.type is "填空" or "简答")
            {
                // 开放题不需要选项；答案可为文本
                dto.options = null;
            }
            else
            {
                // 单/多选：确保 options 至少 2 项，最多 6 项；去空、去重
                dto.options ??= new List<string>();
                var cleaned = dto.options.Select(static x => (x ?? string.Empty).Trim())
                                         .Where(static x => !string.IsNullOrWhiteSpace(x))
                                         .Distinct()
                                         .Take(6)
                                         .ToList();
                dto.options = cleaned.Count >= 2 ? cleaned : new List<string> { "选项A", "选项B" };

                // 答案统一为 A/B/C 组合（多选排序）
                dto.answer = NormalizeChoiceAnswer(dto.answer, dto.options.Count);
            }

            // 默认值兜底
            dto.difficulty ??= "中等";
            dto.score ??= 5;

            return dto;
        }

        public static string ToNormalizedJson(QoRecognizedQuestionDto dto)
        {
            return JsonConvert.SerializeObject(dto, Formatting.None,
                new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
        }

        private static string? GetStr(JToken token, string key)
        {
            var v = token[key];
            return v?.Type switch
            {
                JTokenType.String => v.ToString(),
                JTokenType.Integer or JTokenType.Float => Convert.ToString((v as JValue).Value, CultureInfo.InvariantCulture),
                _ => null
            };
        }

        private static List<string>? NormalizeOptions(JToken token)
        {
            if (token["options"] is JArray arr && arr.Count > 0)
            {
                return arr.Select(static x => x?.ToString() ?? "").ToList();
            }
            var list = new List<string>();
            foreach (var k in new[] { "A", "B", "C", "D", "E", "F" })
            {
                var val = token[$"option{k}"]?.ToString();
                if (!string.IsNullOrWhiteSpace(val))
                {
                    list.Add(val);
                }
            }
            return list.Count > 0 ? list : null;
        }

        private static string? NormalizeType(string? typeRaw)
        {
            if (string.IsNullOrWhiteSpace(typeRaw))
            {
                return null;
            }

            if (TypeMap.TryGetValue(typeRaw.Trim(), out var std))
            {
                return std;
            }

            return typeRaw.Trim();
        }

        private static string? NormalizeDifficulty(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return null;
            }

            var key = raw.Trim();
            if (DifficultyMap.TryGetValue(key, out var std))
            {
                return std;
            }

            return key;
        }

        private static string? NormalizeKnowledgePoints(JToken token)
        {
            var kp = token["knowledgePoints"];
            if (kp == null)
            {
                return null;
            }

            if (kp.Type == JTokenType.String)
            {
                return kp.ToString();
            }
            if (kp is JArray arr)
            {
                var parts = arr.Select(static x => x?.ToString() ?? "").Where(static s => !string.IsNullOrWhiteSpace(s));
                return string.Join(",", parts);
            }
            return null;
        }

        private static decimal? NormalizeScore(JToken token)
        {
            var s = token["score"]?.ToString();
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
            {
                return d;
            }

            return null;
        }

        private static string? NormalizeAnswer(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return null;
            }

            var s = raw.Trim();
            s = s.Replace("，", ",").Replace("、", ",").Replace(" ", "");
            // 统一大小写
            return s.ToUpperInvariant();
        }

        private static string? NormalizeJudge(string? answer)
        {
            if (string.IsNullOrWhiteSpace(answer))
            {
                return null;
            }

            var s = answer.Trim().ToLowerInvariant();
            if (s is "对" or "true" or "正确" or "√")
            {
                return "对";
            }

            if (s is "错" or "false" or "错误" or "×" or "x")
            {
                return "错";
            }

            return answer; // 保留原值
        }

        private static string? NormalizeChoiceAnswer(string? answer, int optionCount)
        {
            if (string.IsNullOrWhiteSpace(answer))
            {
                return null;
            }

            var letters = answer.ToUpperInvariant()
                                .Replace("，", ",").Replace("、", ",").Replace(" ", "")
                                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(x => x.Trim())
                                .Where(x => x.Length == 1 && x[0] >= 'A' && x[0] < 'A' + optionCount)
                                .Distinct()
                                .OrderBy(x => x)
                                .ToList();
            if (letters.Count == 0)
            {
                return null;
            }

            return string.Join(",", letters);
        }
    }
}
