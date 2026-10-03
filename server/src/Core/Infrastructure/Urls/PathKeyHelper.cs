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
    }
}

