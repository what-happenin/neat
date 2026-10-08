namespace Core.Extensions;

/// <summary>
/// 数值类型扩展方法（《07-方案》批 7：承接原 FileUtils.ByteConvertStorage 的可复用纯函数）
/// </summary>
public static class NumericExtensions
{
    /// <summary>
    /// 将字节数格式化为人类可读的存储单位（B / KB / MB / GB），保留 2 位小数。
    /// </summary>
    /// <param name="size">字节数</param>
    public static string ToFileSize(this long size)
    {
        if (size < 1024L)
        {
            return $"{size} B";
        }

        double kb = size / 1024.0;
        if (kb < 1024.0)
        {
            return $"{Math.Round(kb, 2)} KB";
        }

        double mb = kb / 1024.0;
        if (mb < 1024.0)
        {
            return $"{Math.Round(mb, 2)} MB";
        }

        double gb = mb / 1024.0;
        return $"{Math.Round(gb, 2)} GB";
    }
}