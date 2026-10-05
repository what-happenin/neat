namespace Domain.Dtos.System
{
    /// <summary>
    /// 代码生成配置 DTO：描述一次代码生成的实体与模块信息及生成开关
    /// </summary>
    public class CodeGenConfigDto
    {
        public string EntityName { get; set; }
        public string ModuleName { get; set; } // e.g. "System", "Logistics"
        public string FeatureName { get; set; } // e.g. "Order" (Default to EntityName)
        public string ChineseName { get; set; } // e.g. "物流订单"

        // 生成选项
        public bool GenerateService { get; set; } = true;
        public bool GenerateController { get; set; } = true;
        public bool GenerateVueApi { get; set; } = true;
        public bool GenerateVuePages { get; set; } = true; // List & Edit
    }

    /// <summary>
    /// 实体元数据 DTO：代码生成时从 Domain 程序集扫描出的实体信息
    /// </summary>
    public class EntityDto
    {
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// 代码生成预览 DTO：单条待生成文件的路径与内容
    /// </summary>
    public class GenPreviewDto
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string Content { get; set; }
    }
}