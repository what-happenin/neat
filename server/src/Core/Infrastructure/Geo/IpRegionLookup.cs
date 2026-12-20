using IP2Region.Net.Abstractions;
using IP2Region.Net.XDB;

namespace Core.Infrastructure.Geo;

/// <summary>
/// 离线 IP 归属查询（ip2region xdb，进程内懒加载单例，全量载入内存、线程安全）
/// </summary>
/// <remarks>
/// 1. 数据文件 <c>ip2region_v4.xdb</c>（约 11MB）位于 Web 项目 Data 目录，构建配置 CopyToOutputDirectory 复制到输出目录；
/// 2. 查询失败或库缺失返回 <see langword="null"/>（调用方降级显示），不抛异常、不影响主流程；
/// 3. 内网/保留段在查库前直接判定为「内网」，不消耗查询。
/// </remarks>
public static class IpRegionLookup
{
    private const string DataFile = "ip2region_v4.xdb";

    private static readonly Lazy<ISearcher?> LazySearcher = new(
        CreateSearcher,
        LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>
    /// 解析 IP 归属；无法解析（未知段/库不可用）返回 <see langword="null"/>，内网/保留段返回 IsPrivate=true。
    /// </summary>
    public static IpLocationInfo? Resolve(string? ip)
    {
        if (string.IsNullOrWhiteSpace(ip))
        {
            return null;
        }

        var trimmed = ip.Trim();
        if (IsPrivateOrReserved(trimmed))
        {
            return new IpLocationInfo(null, null, null, null, null, IsPrivate: true);
        }

        try
        {
            var searcher = LazySearcher.Value;
            if (searcher == null)
            {
                return null;
            }

            var region = searcher.Search(trimmed);
            if (string.IsNullOrWhiteSpace(region))
            {
                return null;
            }

            var parts = region.Split('|');
            string? Get(int index) => parts.Length > index && !string.IsNullOrWhiteSpace(parts[index]) && parts[index] != "0"
                ? parts[index]
                : null;

            return new IpLocationInfo(
                Get(0),
                Get(1),
                Get(2),
                Get(3),
                parts.Length > 4 ? parts[4] : null,
                IsPrivate: false);
        }
        catch
        {
            // 异常（如 IPv6 未覆盖）按不可解析处理，不外抛
            return null;
        }
    }

    private static ISearcher? CreateSearcher()
    {
        foreach (var path in ResolveCandidates())
        {
            if (!File.Exists(path))
            {
                continue;
            }

            try
            {
                return new Searcher(CachePolicy.Content, path);
            }
            catch
            {
                // 文件损坏则尝试下一候选路径
            }
        }

        return null;
    }

    private static IEnumerable<string> ResolveCandidates()
    {
        // 1) 环境变量显式指定（部署时可控）
        var envPath = Environment.GetEnvironmentVariable("IP2REGION_DB");
        if (!string.IsNullOrWhiteSpace(envPath))
        {
            yield return envPath;
        }

        // 2) 输出目录（发布/运行产物，Web.csproj 已配置复制）
        yield return Path.Combine(AppContext.BaseDirectory, "Data", DataFile);
        yield return Path.Combine(AppContext.BaseDirectory, DataFile);

        // 3) 开发运行目录（dotnet run / VS 运行时的当前目录）
        yield return Path.Combine(Directory.GetCurrentDirectory(), "Data", DataFile);
    }

    /// <summary>内网/保留段判定：10/8、172.16-31/16、192.168/16、127/8、169.254/16、::1</summary>
    private static bool IsPrivateOrReserved(string ip)
    {
        if (ip == "::1" || ip.StartsWith("127.", StringComparison.Ordinal)
            || ip.StartsWith("10.", StringComparison.Ordinal)
            || ip.StartsWith("192.168.", StringComparison.Ordinal)
            || ip.StartsWith("169.254.", StringComparison.Ordinal))
        {
            return true;
        }

        // 172.16.0.0 – 172.31.255.255
        const string privateBPrefix = "172.";
        if (ip.StartsWith(privateBPrefix, StringComparison.Ordinal))
        {
            var second = ip[privateBPrefix.Length..];
            var dot = second.IndexOf('.');
            if (dot > 0 && int.TryParse(second[..dot], out var secondOctet) && secondOctet is >= 16 and <= 31)
            {
                return true;
            }
        }

        return false;
    }
}