using System.Collections.Generic;

namespace Model.Dtos.Common
{
    /// <summary>
    /// 批量更新状态DTO
    /// </summary>
    public class BatchStatusDto
    {
        public List<int> Ids { get; set; } = new List<int>();
        public int Status { get; set; }
    }
}
