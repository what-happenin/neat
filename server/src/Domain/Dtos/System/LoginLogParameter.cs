using Domain.Abstractions.Dtos;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 登录日志查询参数（分页 + 搜索条件收口为单对象，避免接口逐个铺参数）
    /// </summary>
    public class LoginLogParameter : PageParameter
    {
        /// <summary>
        /// 登录标识关键字（用户名/手机号/邮箱）
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 是否登录成功（不传查全部）
        /// </summary>
        public bool? IsSuccess { get; set; }

        /// <summary>
        /// 登录时间范围起始（含）
        /// </summary>
        public DateTime? BeginTime { get; set; }

        /// <summary>
        /// 登录时间范围截止（含当天，查询内部按 &lt; 次日处理闭区间）
        /// </summary>
        public DateTime? EndTime { get; set; }
    }
}