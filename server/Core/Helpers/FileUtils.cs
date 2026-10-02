namespace Core.Helpers
{
    /// <summary>
    /// 文件工具类（纯逻辑，不依赖具体存储实现）
    /// </summary>
    public static class FileUtils
    {
        /// <summary>
        /// 返回文件大小KB
        /// </summary>
        /// <param name="filePath">文件路径</param>
        public static int GetFileSize(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return 0;
            }
            if (File.Exists(filePath))
            {
                FileInfo fileInfo = new FileInfo(filePath);
                return ((int)fileInfo.Length) / 1024;
            }
            return 0;
        }

        /// <summary>
        /// 将大小转换成存储单位
        /// </summary>
        /// <param name="size">单位字节</param>
        /// <returns></returns>
        public static string ByteConvertStorage(long size)
        {
            string strSize = string.Empty;
            if (size < 1024.00)
            {
                strSize = size + " B";
            }
            else if (size is >= (long)1024.00 and < 1048576)
            {
                strSize = Math.Round(Convert.ToDouble(size / 1024.00), 2) + " KB";
            }
            else if (size is >= 1048576 and < 1073741824)
            {
                strSize = Math.Round(Convert.ToDouble(size / 1024.00 / 1024.00), 2) + " MB";
            }
            else if (size >= 1073741824)
            {
                strSize = Math.Round(Convert.ToDouble(size / 1024.00 / 1024.00 / 1024.00), 2) + " GB";
            }

            return strSize;
        }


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
        /// 返回文件扩展名，含“.”
        /// </summary>
        /// <param name="filePath">文件全名称</param>
        /// <returns>string</returns>
        public static string GetFileFullExt(string filePath)
        {
            string ext = GetFileExt(filePath);
            if (!string.IsNullOrWhiteSpace(ext))
            {
                return $".{ext}";
            }
            else
            {
                return ext;
            }
        }

        /// <summary>
        /// 返回文件名，不含路径
        /// </summary>
        /// <param name="filePath">文件相对路径</param>
        /// <returns>string</returns>
        public static string GetFileName(string filePath)
        {
            return Path.GetFileName(filePath);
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
