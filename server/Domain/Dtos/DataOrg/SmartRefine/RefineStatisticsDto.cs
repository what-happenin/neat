using System.Collections.Generic;

namespace Domain.Dtos.DataOrg.SmartRefine
{
    /// <summary>
    /// 任务维度统计数据
    /// </summary>
    public class RefineTaskStatsDto
    {
        public int Total { get; set; }
        public int Success { get; set; } // Renamed from SuccessCount
        public int Failed { get; set; } // Renamed from FailedCount
        
        /// <summary>
        /// 平均耗时 (秒)
        /// </summary>
        public double AverageDurationSeconds { get; set; }
        
        /// <summary>
        /// 字段完整度 (0-100%)
        /// </summary>
        public double FieldCompleteness { get; set; } 

        /// <summary>
        /// 结果分布 (如: {"Success": 10, "Failed": 2})
        /// </summary>
        public Dictionary<string, int> ResultDistribution { get; set; } = new();
        
        /// <summary>
        /// 错误类型分布 (如: {"JsonError": 5, "ValidationError": 2})
        /// </summary>
        public List<RefineErrorStatsDto> ErrorDistribution { get; set; } = new();
    }

    public class RefineErrorStatsDto
    {
        public string Type { get; set; }
        public int Count { get; set; }
        public double Percent { get; set; }
    }

    /// <summary>
    /// 全局看板统计数据
    /// </summary>
    public class RefineDashboardStatsDto
    {
        public int TotalTasks { get; set; }
        public double SuccessRate { get; set; }
        public double AverageDurationSeconds { get; set; }
        
        /// <summary>
        /// 预估节省人工工时 (小时)
        /// </summary>
        public double EstimatedLaborSavedHours { get; set; }

        /// <summary>
        /// Top 错误类型
        /// </summary>
        public Dictionary<string, int> TopErrorTypes { get; set; } = new();
        
        /// <summary>
        /// 近7天趋势
        /// </summary>
        public List<RefineDailyStatsDto> WeeklyTrend { get; set; } = new();
    }

    public class RefineDailyStatsDto
    {
        public string Date { get; set; }
        public int Total { get; set; }
        public int Success { get; set; }
        public int Failed { get; set; }
    }
}
