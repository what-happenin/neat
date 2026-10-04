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
        Login = 1,

        /// <summary>
        /// 请求日志
        /// </summary>
        Request = 2,

        /// <summary>
        /// 异常日志
        /// </summary>
        Exception = 3,

        /// <summary>
        /// 操作日志
        /// </summary>
        Operation = 4
    }
}