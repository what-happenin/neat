using System.Collections.Generic;
using Domain.Entities.Testing;

namespace Domain.Dtos.Testing
{
    /// <summary>
    /// QO 题目识别（内部）DTO
    /// 用于承载 AI 识别后的“规范化题目结构”，供任务流转与前端编辑修正使用（不作为对外接口契约）。
    /// 约定：与前端 QuestionForm 同构，尽量保持字段语义与形态一致；后续入库再映射为系统 QuestionReqDto/Question。
    /// </summary>
    public class QoRecognizedQuestionDto
    {
        /// <summary>
        /// 题型（标准中文枚举值）
        /// 可选："单选" | "多选" | "判断" | "填空" | "简答"
        /// 说明：AI 原始值（如 single/multi/truefalse）已在标准化阶段转换为上述中文枚举。
        /// </summary>
        public string? type { get; set; }

        /// <summary>
        /// 题干（题目正文/描述）
        /// 要求：去除编号、无关噪声后的主体文本；保留必要的换行与标点。
        /// </summary>
        public string? stem { get; set; }

        /// <summary>
        /// 选项列表（仅“单选/多选”有效）
        /// 形态：按顺序存储的字符串数组，对应 A/B/C/D/E/F…（由前端按索引映射字母）。
        /// 规范：标准化阶段会去空白、去重，并将数量裁剪到 2~6 个；非选择题为 null。
        /// </summary>
        public List<string>? options { get; set; }

        /// <summary>
        /// 答案
        /// 形态：
        /// - 单选/多选：使用大写字母组合（如 "A"、"A,B"），多选字母按字典序排序；
        /// - 判断：使用 "对"/"错"（已将 true/false/√/× 等规范化）；
        /// - 填空/简答：直接存文本答案。
        /// </summary>
        public string? answer { get; set; }

        /// <summary>
        /// 解析（可选）
        /// 用于阐述答案依据、思路或要点，可为空。
        /// </summary>
        public string? analysis { get; set; }

        /// <summary>
        /// 难度（中文标签）
        /// 可选："简单" | "中等" | "困难"；若无法识别则为空，或在标准化阶段置为默认 "中等"。
        /// </summary>
        public string? difficulty { get; set; }

        /// <summary>
        /// 知识点（以英文逗号分隔的字符串）
        /// 说明：AI 若输出为数组，已在标准化阶段拼接为逗号串；前端会在编辑态拆分为多选。
        /// </summary>
        public string? knowledgePoints { get; set; }

        /// <summary>
        /// 分值（可选）
        /// 说明：若无法识别或不提供，标准化阶段可不赋值（由前端/入库时落默认值）。
        /// </summary>
        public decimal? score { get; set; }

        /// <summary>
        /// 元数据（不参与展示与入库的核心字段）
        /// 用于记录原文、原始JSON、来源等上下文信息，便于审计与问题追踪。
        /// </summary>
        public QoRecognizedMeta? meta { get; set; }
    }

    /// <summary>
    /// 识别结果元数据
    /// </summary>
    public class QoRecognizedMeta
    {
        /// <summary>
        /// 结构版本（用于向后兼容升级），默认 "qo.v1"
        /// </summary>
        public string schemaVersion { get; set; } = "qo.v1";

        /// <summary>
        /// 原始段落文本（用于回溯与对照）
        /// </summary>
        public string? rawText { get; set; }

        /// <summary>
        /// AI 原始返回的 JSON 片段（未标准化前，可能含冗余/代码块等）
        /// 说明：仅用于调试/审计，常规流程不必使用。
        /// </summary>
        public string? rawJson { get; set; }

        /// <summary>
        /// 源文件资产ID（用于定位来源文件），可空
        /// </summary>
        public long? fileAssetId { get; set; }

        /// <summary>
        /// 段落索引（在源文件中的顺序位置），可空
        /// </summary>
        public int? segmentIndex { get; set; }
    }

    public class QoImportRequest
    {
        public long QuestionBankId { get; set; }
        public long CategoryId { get; set; }
    }

    public class QoImportResultDto
    {
        public int Imported { get; set; }
        public int Skipped { get; set; }
        public int Failed { get; set; }
    }
}
