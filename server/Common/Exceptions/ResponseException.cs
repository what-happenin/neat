using Common.Enums;

namespace Common.Exceptions
{
    [Serializable]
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
