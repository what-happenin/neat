using Common.Enums;
using Common.Helpers;
using Common.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace API.Filters
{
    /// <summary>
    /// 全局异常过滤器
    /// </summary>
    public class GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger, IWebHostEnvironment environment) : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger = logger;
        private readonly IWebHostEnvironment _environment = environment;

        /// <summary>
        /// 实现过滤器方法
        /// </summary>
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is ResponseException cmsException)
            {
                // 1. 获取业务错误码
                var errorCode = cmsException.GetErrorCode();
                
                // 2. 智能推导 HTTP 状态码
                // 优先使用异常中自带的 code (为了兼容旧代码)
                // 但如果 errorCode 是特定的认证/授权错误，强制覆盖为标准状态码
                int statusCode = cmsException.GetCode();

                // 强制纠正认证与授权相关的状态码 (确保前端能正确拦截)
                if (errorCode == ErrorCode.TokenExpired || errorCode == ErrorCode.AuthFailed)
                {
                    statusCode = StatusCodes.Status401Unauthorized;
                }
                else if (errorCode == ErrorCode.NoPermission)
                {
                    statusCode = StatusCodes.Status403Forbidden;
                }
                // 如果状态码无效 (0 或 非标准HTTP码) 或 误设为 200，则根据 ErrorCode 映射
                else if (statusCode < 100 || statusCode > 599 || statusCode == 200)
                {
                    switch (errorCode)
                    {
                        case ErrorCode.NotFound:
                            statusCode = StatusCodes.Status404NotFound;
                            break;
                        case ErrorCode.UserLocked:
                            statusCode = StatusCodes.Status423Locked;
                            break;
                        case ErrorCode.Error:
                            statusCode = StatusCodes.Status500InternalServerError;
                            break;
                        case ErrorCode.ManyRequests:
                            statusCode = StatusCodes.Status503ServiceUnavailable;
                            break;
                        // 业务错误 (40000, 40001...) 默认映射为 400
                        case ErrorCode.Fail:
                        case ErrorCode.ParamError:
                        case ErrorCode.RepeatField:
                        case ErrorCode.Inoperable:
                        default:
                            statusCode = 400;
                            break;
                    }
                }

                ResponseMessage warnResponse = new ResponseMessage(errorCode, cmsException.Message, context.HttpContext);
                _logger.LogWarning(JsonHelper.ToJson(warnResponse));
                HandlerException(context, warnResponse, statusCode);
                return;
            }
            string error = "异常信息：";
            void ReadException(Exception ex)
            {
                error += $"{ex.Message} | {ex.StackTrace} | {ex.InnerException}";
                if (ex.InnerException != null)
                {
                    ReadException(ex.InnerException);
                }
            }
            ReadException(context.Exception);

            _logger.LogError(error);//记录错误日志

            ResponseMessage apiResponse = new(ErrorCode.Error, _environment.IsDevelopment() ? error : "服务器正忙，请稍后再试.", context.HttpContext);
            HandlerException(context, apiResponse, StatusCodes.Status500InternalServerError);
        }

        /// <summary>
        /// 返回响应字符串
        /// </summary>
        private static void HandlerException(ExceptionContext context, ResponseMessage apiResponse, int statusCode)
        {
            context.Result = new JsonResult(apiResponse)
            {
                StatusCode = statusCode,
                ContentType = "application/json",
            };
            context.ExceptionHandled = true;
        }
    }
}
