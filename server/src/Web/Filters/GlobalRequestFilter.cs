using Contracts;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using System.Diagnostics;
using System.Text;
using Microsoft.AspNetCore.Mvc.Controllers;
using UAParser;
using System.Text.RegularExpressions;

namespace Web.Filters
{
    /// <summary>
    /// 管理日志过滤器 (增强版)
    /// </summary>
    public class GlobalRequestFilter(IAuditLogService AuditLogService) : IAsyncResourceFilter
    {
        private readonly IAuditLogService _AuditLogService = AuditLogService;

        /// <summary>
        /// 实现方法
        /// </summary>
        public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
        {
            // 1. 启用 Buffering 以便多次读取 Body
            context.HttpContext.Request.EnableBuffering();

            // 2. 计时开始
            var sw = Stopwatch.StartNew();

            // 3. 判断是否需要捕获响应体（SSE/流式接口不能缓冲，否则客户端要等到结束才收到首帧）
            var skipResponseAudit = IsResponseAuditSkipped(context);

            // 4. 准备 ResponseBody 捕获
            var originalBodyStream = skipResponseAudit ? null : context.HttpContext.Response.Body;
            using var responseBodyStream = skipResponseAudit ? null : new MemoryStream();
            if (!skipResponseAudit)
            {
                context.HttpContext.Response.Body = responseBodyStream!;
            }

            ResourceExecutedContext? executedContext = null;

            try
            {
                // 5. 执行后续管道
                executedContext = await next();
            }
            finally
            {
                // 6. 计时结束
                sw.Stop();

                // 7. 读取 Response Body 并回写（仅捕获模式下）
                string? responseBodyContent = null;
                if (!skipResponseAudit)
                {
                    try
                    {
                        responseBodyStream!.Position = 0;
                        using var reader = new StreamReader(responseBodyStream, Encoding.UTF8, leaveOpen: true);
                        responseBodyContent = await reader.ReadToEndAsync();

                        // 回写到原始流
                        responseBodyStream.Position = 0;
                        await responseBodyStream.CopyToAsync(originalBodyStream!);
                    }
                    catch
                    {
                        responseBodyContent = "[Read Response Failed]";
                    }
                    finally
                    {
                        // 恢复原始流
                        context.HttpContext.Response.Body = originalBodyStream!;
                    }
                }

                // 7. 记录日志 (不阻塞主线程，但为了确保 executedContext 可用，这里同步调用异步方法)
                // 注意：如果 next() 抛出未捕获异常，executedContext 可能为 null，需要处理
                if (executedContext != null)
                {
                    await LogRequestAsync(context, executedContext, sw.ElapsedMilliseconds, responseBodyContent, _AuditLogService);
                }
            }
        }

        /// <summary>
        /// 判断该 action 是否跳过响应体捕获（标记了 <see cref="NoResponseAuditAttribute"/>）
        /// </summary>
        private static bool IsResponseAuditSkipped(ResourceExecutingContext context)
        {
            if (context.ActionDescriptor.EndpointMetadata.OfType<NoResponseAuditAttribute>().Any())
            {
                return true;
            }

            return context.ActionDescriptor is ControllerActionDescriptor descriptor
                && descriptor.MethodInfo.IsDefined(typeof(NoResponseAuditAttribute), inherit: true);
        }

        private static async Task LogRequestAsync(ResourceExecutingContext context, ResourceExecutedContext executedContext, long durationMs, string? responseBodyContent, IAuditLogService AuditLogService)
        {
            try
            {
                var request = context.HttpContext.Request;
                var response = context.HttpContext.Response;
                var method = request.Method.ToUpper();
                var path = request.Path.ToString();
                var userName = context.HttpContext.User.FindFirst(ClaimTypes.Name)?.Value;
                var clientId = context.HttpContext.User.FindFirst("client_id")?.Value;

                // 判定记录规则
                // 规则：必须是已登录用户 (UserName != null)
                // 且满足以下任一条件：
                // A. 写操作 (POST/PUT/PATCH/DELETE)
                // B. 响应异常 (StatusCode >= 400)
                // C. 发生未捕获异常 (Exception != null)

                bool isWrite = method.Equals("POST", StringComparison.OrdinalIgnoreCase)
                            || method.Equals("PUT", StringComparison.OrdinalIgnoreCase)
                            || method.Equals("PATCH", StringComparison.OrdinalIgnoreCase)
                            || method.Equals("DELETE", StringComparison.OrdinalIgnoreCase);
                bool isError = response.StatusCode >= 400;
                bool isException = executedContext.Exception != null;

                var isOpenApi = !string.IsNullOrEmpty(path) && path.StartsWith("/api/openapi", StringComparison.OrdinalIgnoreCase);
                var shouldLog =
                    (!string.IsNullOrEmpty(path)
                     && userName != null
                     && (isWrite || isError || isException))
                    || (isOpenApi && (isWrite || isError || isException));

                if (shouldLog)
                {
                    // 读取 Body
                    string? body = null;
                    try
                    {
                        request.Body.Position = 0;
                        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
                        body = await reader.ReadToEndAsync();
                        request.Body.Position = 0; // 重置以便后续使用

                        // 敏感数据脱敏
                        if (!string.IsNullOrEmpty(body))
                        {
                            body = MaskSensitiveData(body);
                        }

                        // 长度截断
                        if (!string.IsNullOrEmpty(body) && body.Length > 4000)
                        {
                            body = body[..4000] + "...(truncated)";
                        }
                    }
                    catch
                    {
                        body = "[Read Body Failed]";
                    }

                    // 提取异常信息
                    string? errorMessage = null;
                    if (executedContext.Exception != null)
                    {
                        errorMessage = executedContext.Exception.Message + "\r\n" + executedContext.Exception.StackTrace;
                    }
                    else if (isError && !string.IsNullOrEmpty(responseBodyContent))
                    {
                        // 尝试从响应体中提取错误信息
                        // 假设常见格式如 { "msg": "error...", "message": "error..." }
                        // 为避免性能消耗，这里只做简单的正则匹配或截取，不进行完整反序列化
                        try
                        {
                            // 简单查找 msg 或 message 字段
                            var msgMatch = MyRegex.MsgRegex().Match(responseBodyContent);
                            if (!msgMatch.Success)
                            {
                                msgMatch = MyRegex.MessageRegex().Match(responseBodyContent);
                            }

                            if (msgMatch.Success)
                            {
                                errorMessage = msgMatch.Groups[1].Value;
                            }
                            else
                            {
                                // 如果没找到特定字段，但状态码是错误，且内容不长，直接记录前1000个字符
                                errorMessage = responseBodyContent.Length > 1000 ? responseBodyContent[..1000] : responseBodyContent;
                            }
                        }
                        catch
                        {
                            // ignore parsing errors
                        }
                    }

                    // 获取 Controller 和 Action 信息
                    string? controllerName = null;
                    string? actionName = null;
                    if (context.ActionDescriptor is ControllerActionDescriptor descriptor)
                    {
                        controllerName = descriptor.ControllerName;
                        actionName = descriptor.ActionName;
                    }

                    // 获取浏览器和操作系统信息 (使用 UAParser)
                    string userAgent = request.Headers["User-Agent"].ToString();
                    string browserInfo = "Unknown";
                    string osInfo = "Unknown";

                    if (!string.IsNullOrEmpty(userAgent))
                    {
                        try
                        {
                            var uaParser = Parser.GetDefault();
                            var clientInfo = uaParser.Parse(userAgent);
                            browserInfo = clientInfo.UA.ToString();
                            osInfo = clientInfo.OS.ToString();
                        }
                        catch
                        {
                            browserInfo = userAgent.Length > 256 ? userAgent.Substring(0, 253) + "..." : userAgent;
                        }
                    }

                    // 获取请求头 (过滤敏感信息)
                    var headers = new StringBuilder();
                    foreach (var header in request.Headers)
                    {
                        if (header.Key.ToLower() is not "authorization" and not "cookie")
                        {
                            headers.AppendLine($"{header.Key}: {header.Value}");
                        }
                    }

                    // 处理响应体长度
                    if (!string.IsNullOrEmpty(responseBodyContent) && responseBodyContent.Length > 4000)
                    {
                        responseBodyContent = responseBodyContent.Substring(0, 4000) + "...(truncated)";
                    }

                    // 入库
                    await AuditLogService.AddAsync(new AuditLogs
                    {
                        UserName = userName ?? clientId,
                        Method = method,
                        Path = path,
                        Query = request.QueryString.ToString(),
                        Body = body,
                        RequestHeaders = headers.ToString(),
                        StatusCode = response.StatusCode.ToString(),
                        Duration = durationMs,
                        IP = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0",
                        OsInfo = osInfo,
                        BrowserInfo = request.Headers.UserAgent.ToString(),
                        ControllerName = controllerName,
                        ActionName = actionName,
                        ErrorMessage = errorMessage,
                        CreatedTime = DateTime.Now
                    });
                }
            }
            catch
            {
                // 日志记录失败不应影响主业务，直接忽略
            }
        }

        private static string MaskSensitiveData(string body)
        {
            // 敏感字段脱敏：password/oldPassword/newPassword/confirmPassword（密码类）、
            // token/accessToken/refreshToken（令牌类）、验证码类（code/codeValue/smsCode/mobileCode）。
            // 匹配 JSON 键（不区分大小写），值统一替换为 ***，避免落库审计泄露密钥与验证码。
            try
            {
                var masked = MyRegex.SensitiveKeyRegex().Replace(body, "$1\"***\"");
                return MyRegex.RawCodeValueRegex().Replace(masked, "\"***\"");
            }
            catch
            {
                return body;
            }
        }
    }

    internal static partial class MyRegex
    {
        [GeneratedRegex("\"msg\"\\s*:\\s*\"(.*?)\"", RegexOptions.IgnoreCase)]
        public static partial Regex MsgRegex();

        [GeneratedRegex("\"message\"\\s*:\\s*\"(.*?)\"", RegexOptions.IgnoreCase)]
        public static partial Regex MessageRegex();

        /// <summary>
        /// 敏感 JSON 键（密码/令牌/密钥/验证码），值整体替换为 ***。
        /// 键名不区分大小写；额外容忍键前后空格与常见变体（如 newPassword、refreshToken）。
        /// </summary>
        [GeneratedRegex(
            "\"(?<key>password|newpassword|oldpassword|confirmpassword|token|accesstoken|refreshtoken|secret|clientsecret|apikey|codevalue|smscode|mobilecode|verifycode|captcha)\"\\s*:\\s*\"(?<value>(?:[^\"\\\\]|\\\\.)*)\"",
            RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture)]
        public static partial Regex SensitiveKeyRegex();

        /// <summary>
        /// 兜底：JSON 字符串字面量直接以验证码形式出现的裸值（如单独传 "123456"），脱敏防止裸码落库。
        /// 仅当行内容极短且整体为纯数字时替换，降低误伤正常短字符串。
        /// </summary>
        [GeneratedRegex(
            "^\\s*\"(?<v>\\d{4,8})\"\\s*[,\\]}]?\\s*$",
            RegexOptions.ExplicitCapture)]
        public static partial Regex RawCodeValueRegex();
    }
}
