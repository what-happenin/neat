namespace Core.Infrastructure.Geo;

/// <summary>
/// IP 归属解析结果（ip2region xdb 结构化字段，不可变）
/// </summary>
/// <remarks>
/// xdb 记录为「国家|省份|城市|ISP|iso-alpha2」五段：中国地区全中文（如 中国|福建省|福州市|中国电信|CN），
/// 海外地区英文（如 Australia|Victoria|Melbourne|0|AU）；"0" 表示该段缺省。
/// </remarks>
public sealed record IpLocationInfo(
    string? Country,
    string? Province,
    string? City,
    string? Isp,
    string? Alpha2,
    bool IsPrivate);