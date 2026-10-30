using System.Net;
using System.Net.Sockets;
using Core.Infrastructure.Http;

namespace Core.Infrastructure.Security;

/// <summary>
/// 安全远程抓取服务（FR-5 · SSRF 防护落地）。
/// <para>
/// 防 DNS rebinding（TOCTOU）关键设计：
/// 1. 请求前先解析主机得到全部 IP，<b>逐条</b>用 <see cref="UrlSafetyValidator"/> 判定必须全部为公网，任一私有/回环即拒。
/// 2. 建连阶段用 <c>SocketsHttpHandler.ConnectCallback</c> 固定"已通过校验的解析 IP"去建 TCP 连接
///    （SocketsHttpHandler 默认会再次自行解析，存在 rebinding 窗口；此回调绕过二次解析，杜绝 TOCTOU）。
/// 3. <c>AllowAutoRedirect = false</c>：3xx 跳转由调用方再次走本服务逐跳校验，防止"首跳公网、重定向回内网"跳板。
/// </para>
/// </summary>
public class SafeRemoteFetchService
{
    /// <summary>
    /// 最大响应字节（图片抓取按 10MB 兜底，防恶意大响应耗尽内存）。
    /// </summary>
    private const int MaxResponseBytes = 10 * 1024 * 1024;

    /// <summary>
    /// 抓取远程资源（仅 http/https，且目标必须公网可达）。
    /// </summary>
    /// <returns>成功返回 (Status, Bytes, ContentType)；校验失败抛 <see cref="HttpRequestException"/>（语义即被拦截）。</returns>
    public async Task<(int Status, byte[] Bytes, string? ContentType)> FetchAsync(string url, CancellationToken cancellationToken = default)
    {
        if (!UrlSafetyValidator.IsPublicUrl(url))
        {
            throw new HttpRequestException("URL 指向私网/回环/链路本地地址或格式非法，已按 SSRF 防护策略拦截");
        }

        var uri = new Uri(url);
        byte[] bytes;
        string? contentType;
        using (var handler = BuildSafeHandler(uri))
        using (var client = new HttpClient(handler))
        {
            client.Timeout = TimeSpan.FromSeconds(15);
            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.Add("User-Agent", "Neat-SafeFetch/1.0 (security scan)");
            using var response = await client.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            // 禁止自动跟随重定向：3xx 目标必须由调用方再次走本服务校验后再决定，杜绝跳板
            if ((int)response.StatusCode is >= 300 and < 400)
            {
                throw new HttpRequestException($"重定向（{(int)response.StatusCode}）目标需逐跳校验，当前不允许自动跟随");
            }

            contentType = response.Content.Headers.ContentType?.MediaType;
            using var ms = new MemoryStream();
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var buffer = new byte[4096];
            long total = 0;
            while (true)
            {
                var read = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken);
                if (read == 0)
                {
                    break;
                }
                total += read;
                if (total > MaxResponseBytes)
                {
                    throw new HttpRequestException($"响应超过 {MaxResponseBytes / 1024 / 1024}MB 上限，已中止");
                }
                await ms.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
            }
            bytes = ms.ToArray();
        }

        return ((int)HttpStatusCode.OK, bytes, contentType);
    }

    /// <summary>
    /// 构建"解析一次、固定已验证 IP 建连"的 HttpClientHandler。
    /// <para>
    /// ConnectCallback 中以目标域名重新解析并复用 <see cref="UrlSafetyValidator"/> 再判一次（双保险），
    /// 然后直接以目标 IP 建连——连接 IP 必然来自本次校验结果，DNS rebinding 无窗口。
    /// https 的 TLS 升级由 SocketsHttpHandler 在返回的流上自动完成（SNI/证书校验仍用原始主机名）。
    /// </para>
    /// </summary>
    private static SocketsHttpHandler BuildSafeHandler(Uri uri)
    {
        var handler = new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            ConnectTimeout = TimeSpan.FromSeconds(8),
            // 关键：接管建连，杜绝默认的"二次 DNS 解析"rebinding 窗口
            ConnectCallback = async (context, token) =>
            {
                var host = context.DnsEndPoint.Host;
                var addresses = await Dns.GetHostAddressesAsync(host, token);
                if (addresses.Length == 0 || !UrlSafetyValidator.IsPublic(addresses))
                {
                    throw new HttpRequestException($"解析结果非公网可达，已按 SSRF 防护策略拦截（{host}）");
                }

                // 取第一个公网地址建连（解析与连接用同一份结果，防 TOCTOU）
                var target = addresses[0];
                var socket = new Socket(target.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                try
                {
                    await socket.ConnectAsync(new IPEndPoint(target, context.DnsEndPoint.Port), token);
                    return new NetworkStream(socket, ownsSocket: true);
                }
                catch
                {
                    socket.Dispose();
                    throw;
                }
            },
        };
        return handler;
    }
}
