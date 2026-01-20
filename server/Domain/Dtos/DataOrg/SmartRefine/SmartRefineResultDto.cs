using System.Collections.Generic;

namespace Domain.Dtos.DataOrg.SmartRefine
{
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
}
