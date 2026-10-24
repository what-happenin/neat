using Core.Enums;

namespace Core.Exceptions
{
    // 注：原 [Serializable] 标记已移除——.NET 8+ 不再支持二进制序列化（BinaryFormatter 已被移除），
    // 保留该标记却不实现序列化构造函数属于失效声明；移除后也不再触发 Roslynator RCS1194 的序列化构造要求。
    public class ResponseException : ApplicationException
    {
        /// <summary>
        /// 状态码
        /// </summary>
        private readonly int _code;
        /// <summary>
        /// 错误码，当为0时，代表正常
        /// </summary>
        private readonly ErrorCode _errorCode;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ResponseException() : this("服务器繁忙，请稍后再试!", ErrorCode.Fail)
        {
        }

        public ResponseException(string? message, ErrorCode errorCode = ErrorCode.Fail) : base(message ?? "服务器繁忙，请稍后再试!")
        {
            _errorCode = errorCode;
            _code = 0; // 0 表示由 Filter 根据 ErrorCode 自动推断 HTTP 状态码
        }

        /// <summary>
        /// 构造函数：仅带消息（等价于标准异常的 (string) 构造，便于统一约定与静态分析识别）
        /// </summary>
        public ResponseException(string? message) : this(message, ErrorCode.Fail)
        {
        }

        /// <summary>
        /// 构造函数：用于包装内部异常（保留原始堆栈，便于排查）
        /// </summary>
        public ResponseException(string? message, Exception? innerException)
            : this(message, ErrorCode.Fail, innerException)
        {
        }

        /// <summary>
        /// 构造函数：错误码 + 内部异常
        /// </summary>
        public ResponseException(string? message, ErrorCode errorCode, Exception? innerException)
            : base(message ?? "服务器繁忙，请稍后再试!", innerException)
        {
            _errorCode = errorCode;
            _code = 0;
        }

        [Obsolete("建议使用不带 code 参数的构造函数，让系统自动映射状态码")]
        public ResponseException(string? message, ErrorCode errorCode, int code) : base(message ?? "服务器繁忙，请稍后再试!")
        {
            _errorCode = errorCode;
            _code = code;

        }

        /// <summary>
        /// 浏览器响应码
        /// </summary>
        public int GetCode()
        {
            return _code;
        }

        /// <summary>
        /// 自定义错误码
        /// </summary>
        public ErrorCode GetErrorCode()
        {
            return _errorCode;
        }
    }
}
