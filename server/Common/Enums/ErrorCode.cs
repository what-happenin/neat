using System.ComponentModel;

namespace Common.Enums
{
    public enum ErrorCode
    {
        /// <summary>
        /// 操作成功
        /// </summary>
        Success = 200,

        /// <summary>
        /// 操作失败 (通用业务逻辑错误)
        /// </summary>
        Fail = 40000,

        /// <summary>
        /// 认证失败 (未登录或Token无效)
        /// </summary>
        AuthFailed = 40100,

        /// <summary>
        /// 令牌过期
        /// </summary>
        TokenExpired = 40101,

        /// <summary>
        /// 已登录但无权限
        /// </summary>
        NoPermission = 40300,

        /// <summary>
        /// 资源不存在
        /// </summary>
        NotFound = 40400,

        /// <summary>
        /// 禁止操作 (业务限制)
        /// </summary>
        Inoperable = 40001,

        /// <summary>
        /// 参数错误
        /// </summary>
        ParamError = 40002,

        /// <summary>
        /// 字段重复
        /// </summary>
        RepeatField = 40003,

        /// <summary>
        /// 账户已锁定
        /// </summary>
        UserLocked = 42300,

        /// <summary>
        /// 服务器错误
        /// </summary>
        Error = 50000,

        /// <summary>
        /// 请求过于频繁，请稍后重试
        /// </summary>
        ManyRequests = 50300
    }
}
