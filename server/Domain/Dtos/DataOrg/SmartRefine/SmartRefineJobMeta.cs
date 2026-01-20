using System.Collections.Generic;

namespace Domain.Dtos.DataOrg.SmartRefine
{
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
        /// 模板 ID (用于选择已有模板)
        /// </summary>
        public long? TemplateId { get; set; }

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
}
