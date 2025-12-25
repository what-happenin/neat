using IServices;
using Model.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using System.Text;
using Microsoft.AspNetCore.Mvc.Controllers;
using UAParser;
using System.Text.RegularExpressions;

namespace API.Filters
{
    /// <summary>
    /// 管理日志过滤器 (增强版)
    /// </summary>
    public class GlobalRequestFilter(IManagerLogService managerLogService, IHttpContextAccessor httpContextAccessor) : IAsyncResourceFilter
    {
        private readonly IManagerLogService _managerLogService = managerLogService;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        /// <summary>
        /// 实现方法
        /// </summary>
        public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
        {
            // 1. 启用 Buffering 以便多次读取 Body
            context.HttpContext.Request.EnableBuffering();

            // 2. 计时开始
            var sw = Stopwatch.StartNew();

            // 3. 准备 ResponseBody 捕获
            var originalBodyStream = context.HttpContext.Response.Body;
            using var responseBodyStream = new MemoryStream();
            context.HttpContext.Response.Body = responseBodyStream;

            ResourceExecutedContext? executedContext = null;

            try
            {
                // 4. 执行后续管道
                executedContext = await next();
            }
            finally
            {
                // 5. 计时结束
                sw.Stop();

                // 6. 读取 Response Body 并回写
                string? responseBodyContent = null;
                try
                {
                    responseBodyStream.Position = 0;
                    using var reader = new StreamReader(responseBodyStream, Encoding.UTF8, leaveOpen: true);
                    responseBodyContent = await reader.ReadToEndAsync();
                    
                    // 回写到原始流
                    responseBodyStream.Position = 0;
                    await responseBodyStream.CopyToAsync(originalBodyStream);
                }
                catch
                {
                    responseBodyContent = "[Read Response Failed]";
                }
                finally
                {
                    // 恢复原始流
                    context.HttpContext.Response.Body = originalBodyStream;
                }

                // 7. 记录日志 (不阻塞主线程，但为了确保 executedContext 可用，这里同步调用异步方法)
                // 注意：如果 next() 抛出未捕获异常，executedContext 可能为 null，需要处理
                if (executedContext != null) 
                {
                    await LogRequestAsync(context, executedContext, sw.ElapsedMilliseconds, responseBodyContent);
                }
            }
        }

        private async Task LogRequestAsync(ResourceExecutingContext context, ResourceExecutedContext executedContext, long durationMs, string? responseBodyContent)
        {
            try
            {
                var request = context.HttpContext.Request;
                var response = context.HttpContext.Response;
                var method = request.Method.ToUpper();
                var path = request.Path.ToString();
                var userName = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Name)?.Value;

                // 判定记录规则
                // 规则：必须是已登录用户 (UserName != null)
                // 且满足以下任一条件：
                // A. 写操作 (POST/PUT/PATCH/DELETE)
                // B. 响应异常 (StatusCode >= 400)
                // C. 发生未捕获异常 (Exception != null)
                
                bool isWrite = method == "POST" || method == "PUT" || method == "PATCH" || method == "DELETE";
                bool isError = response.StatusCode >= 400;
                bool isException = executedContext.Exception != null;

                if (!string.IsNullOrEmpty(path) 
                    && userName != null 
                    && (isWrite || isError || isException))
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
                            body = body.Substring(0, 4000) + "...(truncated)";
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
                            var msgMatch = Regex.Match(responseBodyContent, "\"msg\"\\s*:\\s*\"(.*?)\"", RegexOptions.IgnoreCase);
                            if (!msgMatch.Success)
                            {
                                msgMatch = Regex.Match(responseBodyContent, "\"message\"\\s*:\\s*\"(.*?)\"", RegexOptions.IgnoreCase);
                            }

                            if (msgMatch.Success)
                            {
                                errorMessage = msgMatch.Groups[1].Value;
                            }
                            else
                            {
                                // 如果没找到特定字段，但状态码是错误，且内容不长，直接记录前1000个字符
                                errorMessage = responseBodyContent.Length > 1000 ? responseBodyContent.Substring(0, 1000) : responseBodyContent;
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
                        if (header.Key.ToLower() != "authorization" && header.Key.ToLower() != "cookie")
                        {
                            headers.AppendLine($"{header.Key}: {header.Value}");
                        }
                    }

                    // 处理响应体长度
                    if (!string.IsNullOrEmpty(responseBodyContent) && responseBodyContent.Length > 4000)
                    {
                        responseBodyContent = responseBodyContent.Substring(0, 4000) + "...(truncated)";
                    }

                    // 构建日志实体
                    ManagerLogs model = new()
                    {
                        UserName = userName,
                        Method = method,
                        Path = path,
                        Query = request.QueryString.HasValue ? request.QueryString.ToString() : null,
                        StatusCode = response.StatusCode.ToString(),
                        CreatedTime = DateTime.Now,
                        CreatedBy = userName,
                        
                        // 增强字段
                        Body = body,
                        ErrorMessage = errorMessage,
                        IP = context.HttpContext.Connection.RemoteIpAddress?.ToString(),
                        Duration = durationMs,
                        
                        ControllerName = controllerName,
                        ActionName = actionName,
                        BrowserInfo = browserInfo,
                        OsInfo = osInfo,
                        RequestHeaders = headers.ToString(),
                        ResponseBody = responseBodyContent
                    };

                    // 入库
                    await _managerLogService.AddAsync<ManagerLogs>(model);
                }
            }
            catch (Exception)
            {
                // 日志记录本身不应影响主业务流程
            }
        }

        /// <summary>
        /// 简单的敏感数据脱敏
        /// </summary>
        private string MaskSensitiveData(string json)
        {
            try 
            {
                // 简单的正则替换，匹配 "password": "..." 或 "pwd": "..." 等
                // 注意：这只是一个简单的实现，对于复杂的 JSON 结构可能不够完美
                string pattern = "\"(password|pwd|confirmPassword|oldPassword|newPassword)\"\\s*:\\s*\"(.*?)\"";
                return Regex.Replace(json, pattern, "\"$1\": \"***\"", RegexOptions.IgnoreCase);
            }
            catch
            {
                return json;
            }
        }
    }
}
