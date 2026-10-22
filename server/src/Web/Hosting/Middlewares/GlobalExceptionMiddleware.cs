using Core.Enums;
using Core.Exceptions;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Core.Models;

namespace Web.Hosting.Middlewares
{
    public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IWebHostEnvironment env)
    {
        private readonly RequestDelegate _next = next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger = logger;
        private readonly IWebHostEnvironment _env = env;

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            // 1. 防止响应已开始
            if (context.Response.HasStarted)
            {
                _logger.LogWarning("响应已开始，无法处理异常: {Message}", ex.Message);
                return;
            }

            // 2. 异常映射
            var (statusCode, errorCode, message) = MapException(ex);

            // 3. 日志记录
            if (statusCode >= 500)
            {
                _logger.LogError(ex, "全局异常: {Message}", ex.Message);
            }
            else
            {
                _logger.LogWarning("业务异常: {Message}", ex.Message);
            }

            // 4. 构建响应
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            // 保持与原 ResponseMessage 一致的构造方式
            var responseModel = new ResponseMessage(errorCode, message, context);

            // 写入 TraceId 到响应头，方便网关或前端直接获取
            if (!string.IsNullOrEmpty(responseModel.TraceId))
            {
                context.Response.Headers["X-Trace-Id"] = responseModel.TraceId;
            }

            // 使用 Newtonsoft.Json 序列化以保持与 ControllerExtensions 配置一致 (CamelCase)
            var jsonSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            };
            var json = JsonConvert.SerializeObject(responseModel, jsonSettings);

            await context.Response.WriteAsync(json);
        }

        private (int statusCode, ErrorCode errorCode, object message) MapException(Exception ex)
        {
            if (ex is ResponseException re)
            {
                var errorCode = re.GetErrorCode();
                int statusCode = re.GetCode();

                // 强制纠正认证与授权相关的状态码
                if (errorCode is ErrorCode.TokenExpired or ErrorCode.AuthFailed)
                {
                    statusCode = StatusCodes.Status401Unauthorized;
                }
                else if (errorCode == ErrorCode.NoPermission)
                {
                    statusCode = StatusCodes.Status403Forbidden;
                }
                // 状态码校正逻辑
                else if (statusCode is < 100 or > 599 or 200)
                {
                    statusCode = errorCode switch
                    {
                        ErrorCode.NotFound => StatusCodes.Status404NotFound,
                        ErrorCode.UserLocked => StatusCodes.Status423Locked,
                        ErrorCode.Error => StatusCodes.Status500InternalServerError,
                        ErrorCode.ManyRequests => StatusCodes.Status503ServiceUnavailable,
                        _ => 400,
                    };
                }

                return (statusCode, errorCode, re.Message);
            }

            if (ex is UnauthorizedAccessException)
            {
                return (StatusCodes.Status401Unauthorized, ErrorCode.AuthFailed, "未授权访问");
            }

            // S-7 安全落盘：非开发环境不得把内部异常详情（Message/StackTrace）透传给客户端，
            // 仅回传通用文案，细节只进服务端日志（HandleExceptionAsync 已记录 _logger）。
            var msg = _env.IsDevelopment()
                ? GetFullExceptionMessage(ex)
                : "服务器内部错误，请联系管理员";
            return (StatusCodes.Status500InternalServerError, ErrorCode.Error, msg);
        }

        private string GetFullExceptionMessage(Exception ex)
        {
            var error = $"{ex.Message} | {ex.StackTrace}";
            if (ex.InnerException != null)
            {
                error += " | " + GetFullExceptionMessage(ex.InnerException);
            }
            return error;
        }
    }
}
