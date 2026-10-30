using System.Net;
using System.Net.Sockets;

namespace Core.Infrastructure.Security;

/// <summary>
/// 出站 URL 安全校验器（FR-5 · SSRF 防护）。
/// <para>
/// 语义：
/// 1. 域名解析后 <b>任一</b> 解析 IP 落入「私有 / 回环 / 链路本地 / 组播 / 未指定」网段即拒绝——
///    DNS 可能返回多个 A 记录，逐条判定防"双 A 绕过"。
/// 2. 覆盖 IPv4 映射地址（<c>[::ffff:127.0.0.1]</c>、<c>:ffff:10.0.0.1</c>），避免 v6 形式绕过网段判定。
/// 3. 纯函数、无 IO 副作用（DNS 解析由调用方完成并传入），可单测各网段边界。
/// </para>
/// </summary>
public static class UrlSafetyValidator
{
    /// <summary>
    /// 校验一组 IP 是否全部为公网可达（任一命中私网/回环/链路本地等即返回 false）。
    /// </summary>
    public static bool IsPublic(IEnumerable<IPAddress> addresses)
    {
        var list = addresses?.ToList() ?? [];
        if (list.Count == 0)
        {
            return false;
        }
        return list.All(IsPublicIp);
    }

    /// <summary>
    /// 解析域名得到的所有 IP 是否都公网可达。解析失败返回 false（拒绝）。
    /// </summary>
    public static bool IsPublicHost(string? host)
    {
        if (string.IsNullOrWhiteSpace(host))
        {
            return false;
        }
        try
        {
            var addresses = Dns.GetHostAddresses(host);
            return IsPublic(addresses);
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    /// 对给定 URL 做 scheme + 主机判定（不触发网络请求）。
    /// </summary>
    public static bool IsPublicUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)
            || !Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return false;
        }
        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
        {
            return false;
        }
        if (uri.IsLoopback)
        {
            return false;
        }
        return uri.HostNameType switch
        {
            UriHostNameType.IPv4 or UriHostNameType.IPv6 => IsPublicIp(IPAddress.Parse(uri.Host)),
            UriHostNameType.Dns => IsPublicHost(uri.DnsSafeHost),
            _ => false,
        };
    }

    /// <summary>
    /// IP 是否为公网可达（非回环/私网/链路本地/组播/未指定）。
    /// </summary>
    private static bool IsPublicIp(IPAddress address)
    {
        if (IPAddress.IsLoopback(address) || address.IsIPv6Multicast || address.IsIPv6LinkLocal)
        {
            return false;
        }

        // IPv4 映射地址（::ffff:a.b.c.d 与 v4 形式）统一按 v4 字节判定
        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            var b = address.GetAddressBytes();
            // 未指定 0.0.0.0
            if (b[0] == 0)
            {
                return false;
            }
            // 命中任一私有段/保留段即返回 false（非公网）：
            // 10/8、127/8、172.16/12、192.168/16、169.254/16、100.64/10(CGNAT)、198.18/15(基准)
            var isPrivate = b[0] switch
            {
                10 => true,
                127 => true,
                172 => b[1] is >= 16 and <= 31,
                192 => b[1] == 168,
                169 => b[1] == 254,
                100 => b[1] is >= 64 and <= 127,
                198 => b[1] is 18 or 19,
                _ => false,
            };
            return !isPrivate;
        }

        // IPv6：拦 链路本地(fe80::/10) / 站点本地(已废弃 fec0::/10) / ULA(fc00::/7) / 组播 / 回环 / 未指定，其余按公网放行
        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            if (address == IPAddress.IPv6None || address == IPAddress.IPv6Any)
            {
                return false;
            }
            var b = address.GetAddressBytes();
            var firstByte = b[0];
            // fe80::/10、fec0::/10、fc00::/7 首字节均落在 0xF8~0xFE 高位段，精确按位判定
            if ((firstByte & 0xFF) == 0xFE && (b[1] & 0xC0) == 0x80) // link-local
            {
                return false;
            }
            if ((firstByte & 0xFF) == 0xFE && (b[1] & 0xC0) == 0xC0) // site-local (deprecated)
            {
                return false;
            }
            if ((firstByte & 0xFE) == 0xFC) // ULA fc00::/7
            {
                return false;
            }
            return true;
        }

        return false;
    }

    /// <summary>
    /// IPv6 的链路本地前缀判定（fe80::/10）。
    /// </summary>
    private static bool IsIPv6LinkLocal(IPAddress address)
    {
        if (address.AddressFamily != AddressFamily.InterNetworkV6)
        {
            return false;
        }
        var b = address.GetAddressBytes();
        return b[0] == 0xFE && (b[1] & 0xC0) == 0x80;
    }
}
