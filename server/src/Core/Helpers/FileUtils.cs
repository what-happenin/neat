namespace Core.Helpers
{
    /// <summary>
    /// 文件工具类（纯逻辑，不依赖具体存储实现）
    /// </summary>
    /// <remarks>
    /// 《07-方案》批 7 瘦身：删除 <c>GetFileName</c>（Path 已覆盖）与零调用点的 <c>GetFileSize</c>/<c>GetFileFullExt</c>；
    /// <c>ByteConvertStorage</c> 迁至 <c>NumericExtensions.ToFileSize()</c>。此处仅保留有 URL 兼容逻辑的 <c>GetFileExt</c> 与可复用的流转换。
    /// </remarks>
    public static class FileUtils
    {
        /// <summary>
        /// 返回文件扩展名，不含“.”
        /// </summary>
        /// <param name="filePath">文件全名称</param>
        /// <returns>string</returns>
        public static string GetFileExt(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return string.Empty;
            }
            // 兼容 URL 格式
            var p = filePath;
            if (p.Contains('?'))
            {
                p = p.Split('?')[0];
            }

            return Path.GetExtension(p).Trim('.');
        }

        /// <summary>
        /// 将流转换为字节数组
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static byte[] ConvertStreamToByteBuffer(Stream stream)
        {
            if (stream is MemoryStream ms)
            {
                return ms.ToArray();
            }

            using var memoryStream = new MemoryStream();
            stream.CopyTo(memoryStream);
            return memoryStream.ToArray();
        }
    }
}
