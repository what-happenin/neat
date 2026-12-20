using System.ComponentModel;

namespace Domain.Enums.System
{
    /// <summary>
    /// 审计日志类型
    /// </summary>
    public enum AuditLogType
    {
        /// <summary>
        /// 登录日志
        /// </summary>
        [Description("登录日志")]
        Login = 1,

        /// <summary>
        /// 请求日志
        /// </summary>
        [Description("请求日志")]
        Request = 2,

        /// <summary>
        /// 异常日志
        /// </summary>
        [Description("异常日志")]
        Exception = 3,

        /// <summary>
        /// 操作日志
        /// </summary>
        [Description("操作日志")]
        Operation = 4
    }
}