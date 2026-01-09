using Model.Abstractions.Dtos;
using Model.Enums.System;
using System;
using System.ComponentModel.DataAnnotations;

namespace Model.Dtos.DataOrg.SmartRefine
{
    public class SmartRefineJobDto
    {
        public long Id { get; set; }

        public string JobType { get; set; } = string.Empty;

        public JobStatus Status { get; set; }

        public string? ResultMessage { get; set; }

        public int Progress { get; set; }

        public DateTime CreateTime { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        // --- MetaJson 解析出的字段 ---
        public string? TemplateName { get; set; }
        
        public int FileCount { get; set; }

        // --- 统计字段 ---
        public int Total { get; set; }
        public int Succeeded { get; set; }
        public int Failed { get; set; }
        
        // --- 结果字段 ---
        public string? ResultUrl { get; set; }
    }

    public class SmartRefineJobQuery : PageParameter
    {
        public string? Keyword { get; set; } // Search by ID or TemplateName
        
        public JobStatus? Status { get; set; }
    }
}
