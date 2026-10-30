namespace Core.Constants.Security;

/// <summary>
/// 文件上传白名单策略（FR-4 · 上传攻击收口）。
/// <para>
/// 语义：
/// 1. 白名单集中定义于此（而非散落各服务/各控制器），上传代理链路与 OSS 直传登记链路共用同一套判定。
/// 2. <see cref="AllowedExtensions"/> 是唯一放行集合；<see cref="BlockedExtensions"/> 为硬性拒绝集合
///    （svg/html/脚本/可执行文件等存型 XSS / webshell 高危类型），两集合冲突时以拒绝为准。
/// 3. 判定入口统一走 <see cref="Core.Infrastructure.Security.UploadSecurityValidator"/>，禁止业务层自写判白名单。
/// </para>
/// </summary>
public static class UploadPolicy
{
    /// <summary>
    /// 图片组。
    /// </summary>
    public static readonly IReadOnlyList<string> Images =
        ["jpg", "jpeg", "png", "gif", "webp", "bmp"];

    /// <summary>
    /// 文档组（office / pdf / 文本 / csv）。
    /// </summary>
    public static readonly IReadOnlyList<string> Docs =
        ["pdf", "doc", "docx", "xls", "xlsx", "ppt", "pptx", "txt", "csv"];

    /// <summary>
    /// 音视频组（mp4/webm，与《需求-09 视频》白名单合并；rar 签名复杂后置）。
    /// </summary>
    public static readonly IReadOnlyList<string> Media =
        ["mp4", "webm", "mp3", "wav"];

    /// <summary>
    /// 压缩包组。
    /// </summary>
    public static readonly IReadOnlyList<string> Archives =
        ["zip", "7z", "gz"];

    /// <summary>
    /// 全量放行扩展名（合并各分组，统一小写比较）。
    /// </summary>
    public static readonly HashSet<string> AllowedExtensions =
        new(
            Images.Concat(Docs).Concat(Media).Concat(Archives),
            StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// 硬性拒绝扩展名（存型 XSS / 脚本 / 可执行文件等）。
    /// </summary>
    public static readonly HashSet<string> BlockedExtensions =
        new(
            [
                // 可执行/脚本服务端文件
                "exe", "bat", "cmd", "scr", "sh", "ps1", "dll", "so", "msi",
                // Web 脚本（未来换宿主即成 webshell）
                "php", "jsp", "jspx", "asp", "aspx", "ashx", "asmx", "asa", "asax", "cgi", "pl", "py", "js", "jse", "vbs",
                // HTML/XML 系（SVG 可内嵌脚本，HTML 可被浏览器直接执行）
                "svg", "html", "htm", "xhtml", "xml", "xaml",
            ],
            StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// 是否属于放行集合。
    /// </summary>
    public static bool IsAllowed(string? extension)
    {
        if (string.IsNullOrWhiteSpace(extension))
        {
            return false;
        }
        var ext = extension.Trim().TrimStart('.').ToLowerInvariant();
        return AllowedExtensions.Contains(ext);
    }

    /// <summary>
    /// 是否命中硬性拒绝集合。
    /// </summary>
    public static bool IsBlocked(string? extension)
    {
        if (string.IsNullOrWhiteSpace(extension))
        {
            return false;
        }
        var ext = extension.Trim().TrimStart('.').ToLowerInvariant();
        return BlockedExtensions.Contains(ext);
    }

    /// <summary>
    /// 判定结果：磁盘扫描/控制台/前端提示共用。
    /// </summary>
    public static string Describe(string? extension)
    {
        var ext = string.IsNullOrWhiteSpace(extension) ? "(无扩展名)" : extension.Trim().TrimStart('.');
        if (IsBlocked(ext))
        {
            return $"扩展名 .{ext} 在硬性拒绝列表（可执行/脚本/高危类型）";
        }
        return IsAllowed(ext)
            ? $"扩展名 .{ext} 在放行白名单内"
            : $"扩展名 .{ext} 不在上传白名单（仅支持图片/文档/音视频/压缩包四类）";
    }
}
