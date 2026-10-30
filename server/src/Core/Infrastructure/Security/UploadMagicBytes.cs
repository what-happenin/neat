namespace Core.Infrastructure.Security;

/// <summary>
/// 文件魔数（magic bytes）校验器：读文件头若干字节，与已知签名比对，验证「声明扩展名」与「实际内容」一致。
/// <para>
/// 语义：
/// 1. 仅校验"内容头部签名"与扩展名是否匹配，防止「真 PNG 改名 .jpg」「shell.php.jpg 落入 JPEG 判定」等改后缀伪装绕过。
/// 2. 纯函数、无 IO 依赖（签名比对接收字节前缀），可单测；读取文件头由调用方完成。
/// 3. 不在签名表内的扩展名：不做魔数强校验（放行策略交给 UploadPolicy 白名单），避免误伤无法识别的合法文件。
/// </para>
/// </summary>
public static class UploadMagicBytes
{
    /// <summary>
    /// 文件头签名表：扩展名（小写）→ 可接受的头签名序列（多选以满足 JPEG 的 FFD8 等变体）。
    /// </summary>
    private static readonly Dictionary<string, byte[][]> Signatures = new(StringComparer.OrdinalIgnoreCase)
    {
        ["jpg"] = [[0xFF, 0xD8, 0xFF]],
        ["jpeg"] = [[0xFF, 0xD8, 0xFF]],
        ["png"] = [[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]],
        ["gif"] = [[0x47, 0x49, 0x46, 0x38]],                                   // GIF8
        ["webp"] = [[0x52, 0x49, 0x46, 0x46]],                                  // RIFF....WEBP
        ["bmp"] = [[0x42, 0x4D]],                                               // BM
        ["pdf"] = [[0x25, 0x50, 0x44, 0x46]],                                   // %PDF
        ["zip"] = [[0x50, 0x4B, 0x03, 0x04], [0x50, 0x4B, 0x05, 0x06], [0x50, 0x4B, 0x07, 0x08]],
        ["7z"] = [[0x37, 0x7A, 0xBC, 0xAF, 0x27, 0x1C]],
        ["gz"] = [[0x1F, 0x8B]],
        ["mp3"] = [[0x49, 0x44, 0x33], [0xFF, 0xFB], [0xFF, 0xF3], [0xFF, 0xF2]],
        ["mp4"] = [[0x00, 0x00, 0x00], [0x66, 0x74, 0x79, 0x70]],                // 组合判定见下
        ["webm"] = [[0x1A, 0x45, 0xDF, 0xA3]],
    };

    /// <summary>
    /// 校验文件头（前 12 字节）是否匹配声明扩展名的签名。
    /// </summary>
    /// <param name="extension">声明扩展名（不含点，大小写不敏感）。</param>
    /// <param name="header">文件内容头部字节（至少含末尾 4 字节用于 mp4 组合判定）。</param>
    /// <returns>匹配返回 true；扩展名不在签名表内返回 false（表示"无签名约束，需上层走白名单放行"）。</returns>
    public static bool MatchesSignature(string? extension, ReadOnlySpan<byte> header)
    {
        if (string.IsNullOrWhiteSpace(extension) || header.Length < 4)
        {
            return false;
        }

        var ext = extension.Trim().TrimStart('.');
        if (!Signatures.TryGetValue(ext, out var candidates))
        {
            return false; // 不在签名表：交给上层策略（白名单 + 体积）处理
        }

        foreach (var sig in candidates)
        {
            if (header.Length < sig.Length)
            {
                continue;
            }
            if (header[..sig.Length].SequenceEqual(sig))
            {
                // mp4：RIFF 之外需再命中 ftyp box（offset 4）才算合法 MP4
                if (ext == "mp4")
                {
                    if (header.Length >= 12
                        && header[4] == 0x66 && header[5] == 0x74 && header[6] == 0x79 && header[7] == 0x70)
                    {
                        return true;
                    }
                    continue;
                }
                return true;
            }
        }
        return false;
    }
}
