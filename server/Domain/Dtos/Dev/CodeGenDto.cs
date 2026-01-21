using System;
using System.Collections.Generic;

namespace Domain.Dtos.Dev
{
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

    public class EntityDto
    {
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Description { get; set; }
    }

    public class GenPreviewDto
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string Content { get; set; }
    }
}
