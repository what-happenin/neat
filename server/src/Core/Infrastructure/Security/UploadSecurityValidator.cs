using System.Text.RegularExpressions;
using Core.Constants.Security;

namespace Core.Infrastructure.Security;

/// <summary>
/// 上传安全判定聚合器（FR-4）：白名单 + 双扩展名归一 + 路径穿越 + 文件头魔数校验。
/// <para>
/// 语义：
/// 1. 双扩展名归一：始终取「最后一个扩展名」判定（<c>a.php.jpg</c> 按 <c>.jpg</c> 判定再经魔数校验拦截），
///    禁止把 <c>tar.gz</c> 这类双扩展当脚本文件误杀（归一后为 <c>.gz</c>）。
/// 2. 路径穿越：文件名 / 对象键中出现 <c>../</c> <c>..\</c> <c>\</c> 或控制字符即拒。
/// 3. <see cref="ValidateFileName"/> 与 <see cref="ValidateFileContent"/> 分离：名称类判定（白名单/双扩展/穿越）同步可用，
///    内容类判定（魔数）需要文件头字节，直传登记无内容时只走名称校验。
/// </para>
/// </summary>
public static class UploadSecurityValidator
{
    /// <summary>
    /// 路径穿越/非法字符检测（文件名与对象键共用）。
    /// </summary>
    private static readonly Regex TraversalRegex = new(
        @"(\.\.?[\\/])|(^[\\/])|[\\<>:""|?*]|[\x00-\x1F]",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>
    /// 取末位扩展名（不含点，小写归一；无扩展名返回空串）。
    /// </summary>
    public static string GetLastExtension(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return string.Empty;
        }
        var name = fileName.Trim();
        var idx = name.LastIndexOf('.');
        return idx < 0 ? string.Empty : name[(idx + 1)..].ToLowerInvariant();
    }

    /// <summary>
    /// 文件名/对象键是否含路径穿越或非法字符。
    /// </summary>
    public static bool ContainsTraversal(string? fileName)
    {
        return !string.IsNullOrWhiteSpace(fileName) && TraversalRegex.IsMatch(fileName);
    }

    /// <summary>
    /// 名称级校验（白名单 + 双扩展归一 + 路径穿越），不触 IO。
    /// </summary>
    /// <param name="fileName">原始文件名（含扩展名）。</param>
    /// <returns>校验失败时返回原因说明，通过返回 null。</returns>
    public static string? ValidateFileName(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return "文件名为空";
        }
        if (ContainsTraversal(fileName))
        {
            return "文件名包含路径穿越或非法字符";
        }

        // 超长名限制：防超长对象键/路径击穿存储层与签名层（PRD 验收「超长名拒」）
        if (fileName.Length > 255)
        {
            return "文件名过长（最多 255 字符）";
        }

        // 双扩展名归一到末位扩展名再判白名单；上层的魔数校验会兜住"末尾扩展名配对但内容不符"的伪装
        var ext = GetLastExtension(fileName);
        if (UploadPolicy.IsBlocked(ext))
        {
            return $"扩展名 .{ext} 在硬性拒绝列表（可执行/脚本/高危类型）";
        }
        if (!UploadPolicy.IsAllowed(ext))
        {
            return $"扩展名 .{ext} 不在上传白名单（仅支持图片/文档/音视频/压缩包四类）";
        }
        return null;
    }

    /// <summary>
    /// 内容级校验（文件头魔数与声明扩展名一致）。仅在扩展名存在于已知签名表时强校验；
    /// 不在签名表的白名单扩展（如 docx/xlsx 实为 zip 变体）不做魔数强校验，避免误伤。
    /// </summary>
    /// <param name="extension">声明扩展名（不含点）。</param>
    /// <param name="header">文件内容头部字节（≥12 字节更可靠）。</param>
    /// <returns>不匹配返回原因，匹配或无需校验返回 null。</returns>
    public static string? ValidateFileHeader(string? extension, ReadOnlySpan<byte> header)
    {
        var ext = string.IsNullOrWhiteSpace(extension) ? string.Empty : extension.Trim().TrimStart('.');
        var matched = UploadMagicBytes.MatchesSignature(ext, header);
        // MatchesSignature 返回 false 存在两种情况：扩展名不在签名表（放行）或签名不匹配（拒绝）。
        // 这里需区分：仅在扩展名确在签名表内且不匹配时才拒绝。
        if (!string.IsNullOrWhiteSpace(ext) && IsInSignatureTable(ext) && !matched)
        {
            return $"文件内容与扩展名 .{ext} 不符（伪造/伪装文件）";
        }
        return null;
    }

    /// <summary>
    /// 扩展名是否在魔数签名表内（决定是否做强校验）。
    /// </summary>
    public static bool IsInSignatureTable(string? extension)
    {
        if (string.IsNullOrWhiteSpace(extension))
        {
            return false;
        }
        var ext = extension.Trim().TrimStart('.');
        return ext is "jpg" or "jpeg" or "png" or "gif" or "webp" or "bmp" or "pdf"
            or "zip" or "7z" or "gz" or "mp3" or "mp4" or "webm";
    }
}
