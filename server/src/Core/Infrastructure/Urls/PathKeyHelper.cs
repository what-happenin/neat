namespace Core.Infrastructure.Urls
{
    public static class PathKeyHelper
    {
        public static bool IsAbsoluteUrl(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var u = value.Trim();
            return u.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || u.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || u.StartsWith("blob:", StringComparison.OrdinalIgnoreCase)
                || u.StartsWith("data:", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 将绝对URL或相对路径标准化为对象键（无前导/）。
        /// </summary>
        public static string ToObjectKey(string? urlOrPath)
        {
            if (string.IsNullOrWhiteSpace(urlOrPath))
            {
                return string.Empty;
            }

            var s = urlOrPath.Trim();
            if (IsAbsoluteUrl(s))
            {
                try { var u = new Uri(s); return u.AbsolutePath.TrimStart('/'); }
                catch { return s.TrimStart('/'); }
            }
            return s.TrimStart('/');
        }

        /// <summary>
        /// 将绝对URL或相对路径标准化为以/开头的相对路径。
        /// </summary>
        public static string ToRelativePath(string? urlOrPath)
        {
            var key = ToObjectKey(urlOrPath);
            return string.IsNullOrEmpty(key) ? string.Empty : "/" + key;
        }

        /// <summary>
        /// 返回文件/URL 的扩展名，不含“.”；兼容带查询串的 URL（会先去掉 ? 之后部分）。
        /// 《08-方案》批 C：由原 Core/Helpers/FileUtils.GetFileExt 归位到 URL 归一化组件。
        /// </summary>
        public static string GetFileExt(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return string.Empty;
            }

            var value = filePath.Trim();
            // 兼容 URL 格式：去掉查询串
            if (value.Contains('?'))
            {
                value = value.Split('?')[0];
            }

            return Path.GetExtension(value).Trim('.');
        }
    }
}

