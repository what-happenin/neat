using Domain.Abstractions.Dtos;

namespace Domain.Dtos.DataOrg.SmartRefine
{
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
}
