namespace Web.Filters
{
    /// <summary>
    /// 标记该接口跳过「响应体审计捕获」。
    /// </summary>
    /// <remarks>
    /// GlobalRequestFilter 为了记录响应体会把 <c>Response.Body</c> 换成 MemoryStream，
    /// 控制器执行完毕后才整体回写——这对 SSE / 流式下载是致命的（客户端会等到结束才收到第一帧）。
    /// 标记本特性的 action 不再被替换 Body，代价是审计日志的响应体字段为空。
    /// </remarks>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class NoResponseAuditAttribute : Attribute
    {
    }
}
