using System;
using System.IO;
using System.Threading.Tasks;

namespace Common.Infrastructure.Storage
{
    /// <summary>
    /// 本地文件存储实现
    /// </summary>
    public class LocalFileStorage : IFileStorage
    {
        private readonly string _rootPath;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="rootPath">文件存储根目录（通常为 WebRootPath）</param>
        public LocalFileStorage(string rootPath)
        {
            if (string.IsNullOrWhiteSpace(rootPath))
            {
                throw new ArgumentNullException(nameof(rootPath), "本地存储根路径不能为空");
            }
            _rootPath = rootPath;
        }

        public async Task<string> SaveAsync(Stream stream, string objectKey, string contentType)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            if (string.IsNullOrWhiteSpace(objectKey)) throw new ArgumentNullException(nameof(objectKey));

            var fullPath = GetFullPath(objectKey);
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // 重置流位置（如果支持）
            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            using (var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            {
                await stream.CopyToAsync(fileStream);
            }

            return objectKey;
        }

        public Task<Stream?> GetAsync(string objectKey)
        {
            var fullPath = GetFullPath(objectKey);
            if (!File.Exists(fullPath))
            {
                return Task.FromResult<Stream?>(null);
            }

            try
            {
                // 返回文件流，调用方负责释放
                var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                return Task.FromResult<Stream?>(stream);
            }
            catch
            {
                return Task.FromResult<Stream?>(null);
            }
        }

        public Task<bool> DeleteAsync(string objectKey)
        {
            var fullPath = GetFullPath(objectKey);
            if (File.Exists(fullPath))
            {
                try
                {
                    File.Delete(fullPath);
                    return Task.FromResult(true);
                }
                catch
                {
                    // 记录日志或忽略
                    return Task.FromResult(false);
                }
            }
            return Task.FromResult(false);
        }

        private string GetFullPath(string objectKey)
        {
            // 移除开头的斜杠，防止 Path.Combine 视为绝对路径
            var safeKey = objectKey.TrimStart('/', '\\');
            return Path.Combine(_rootPath, safeKey);
        }

        public Dictionary<string, string> GeneratePostPolicy(string dir, string fileName, long expireSeconds = 300)
        {
            throw new NotSupportedException("LocalFileStorage does not support Client Direct Upload (Post Policy).");
        }
    }
}
