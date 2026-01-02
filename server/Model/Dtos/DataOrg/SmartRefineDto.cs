using System.Collections.Generic;
using Model.Dtos.System;
using Model.Abstractions.Dtos;

namespace Model.Dtos.DataOrg
{
    #region 模板分析 (Template Analysis)
    /// <summary>
    /// 模板分析结果
    /// </summary>
    public class TemplateAnalysisResult
    {
        /// <summary>
        /// 是否通过初步校验
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// 总体校验消息
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// 识别到的字段列表
        /// </summary>
        public List<TemplateField> Fields { get; set; } = new List<TemplateField>();

        /// <summary>
        /// 警告/建议列表
        /// </summary>
        public List<string> Warnings { get; set; } = new List<string>();
    }

    /// <summary>
    /// 模板字段定义
    /// </summary>
    public class TemplateField
    {
        /// <summary>
        /// 字段名 (表头)
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 建议的数据类型 (String, Number, Date, Boolean)
        /// </summary>
        public string DataType { get; set; } = "String";

        /// <summary>
        /// 描述/备注
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 是否必填 (根据是否有空值推断，或者默认非必填)
        /// </summary>
        public bool IsRequired { get; set; } = false;
    }
    #endregion

    #region 任务元数据 (Meta)
    /// <summary>
    /// 智能整理任务元数据 (存储在 Job.MetaJson 中)
    /// </summary>
    public class SmartRefineJobMeta
    {
        /// <summary>
        /// 源文件 ID (FileAssetId)
        /// </summary>
        public long SourceFileId { get; set; }

        /// <summary>
        /// 源文件 ID 列表 (支持批量)
        /// </summary>
        public List<long> SourceFileIds { get; set; } = new List<long>();

        /// <summary>
        /// 模板文件 ID (可选，用于指定输出格式)
        /// </summary>
        public long? TemplateFileId { get; set; }

        /// <summary>
        /// 结果文件 ID (任务完成后生成)
        /// </summary>
        public long? ResultFileId { get; set; }

        /// <summary>
        /// 客户端 ID (用于匿名用户接收实时日志)
        /// </summary>
        public string? ClientId { get; set; }
        
        /// <summary>
        /// 整理配置
        /// </summary>
        public RefineConfig Config { get; set; } = new();
    }

    public class RefineConfig
    {
        /// <summary>
        /// 处理器类型 (LLM, Rule)
        /// </summary>
        public string ProcessorType { get; set; } = "LLM";

        /// <summary>
        /// 提示词模板 (如果使用 LLM)
        /// </summary>
        public string? PromptTemplate { get; set; }

        /// <summary>
        /// 目标字段结构 (用于指导 AI 映射)
        /// </summary>
        public List<TemplateField> TargetFields { get; set; } = new();

        /// <summary>
        /// 是否开启严格模式 (开启后若校验失败则标记为 Failed)
        /// </summary>
        public bool StrictMode { get; set; } = false;
    }
    #endregion

    #region 任务结果 (Result)
    /// <summary>
    /// 单条数据整理结果
    /// </summary>
    public class RefineResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 结构化数据 (整理后的结果)
        /// </summary>
        public object? Data { get; set; } 

        /// <summary>
        /// 问题列表 (警告/错误)
        /// </summary>
        public List<RefineIssue> Issues { get; set; } = new();
    }

    /// <summary>
    /// 整理过程中的问题
    /// </summary>
    public class RefineIssue
    {
        /// <summary>
        /// 问题代码
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 问题描述
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// 严重程度 (Warning, Error)
        /// </summary>
        public string Severity { get; set; } = "Warning"; 
    }

    public class SmartRefineResultDto
    {
        /// <summary>
        /// 总记录数
        /// </summary>
        public int Total { get; set; }
        
        /// <summary>
        /// 成功数
        /// </summary>
        public int Success { get; set; }
        
        /// <summary>
        /// 失败数
        /// </summary>
        public int Failed { get; set; }
        
        /// <summary>
        /// 任务状态
        /// </summary>
        public string Status { get; set; }
        
        /// <summary>
        /// 进度 (0-100)
        /// </summary>
        public int Progress { get; set; }
        
        /// <summary>
        /// 分页后的总记录数 (符合筛选条件的)
        /// </summary>
        public long PagedTotal { get; set; }
        
        /// <summary>
        /// 动态列定义
        /// </summary>
        public List<Dictionary<string, string>> Columns { get; set; } = new();
        
        /// <summary>
        /// 数据行
        /// </summary>
        public List<Dictionary<string, object>> Rows { get; set; } = new();
    }
    #endregion

    #region 查询参数 (Query)
    /// <summary>
    /// 任务结果查询参数
    /// </summary>
    public class SmartRefineResultQuery : PageParameter
    {
        /// <summary>
        /// 状态筛选 (-1=全部, 2=成功, 3=失败)
        /// </summary>
        public int Status { get; set; } = -1;
    }
    #endregion
}
