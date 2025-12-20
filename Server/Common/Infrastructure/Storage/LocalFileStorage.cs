using System.IO;
using System.Threading.Tasks;

namespace Common.Infrastructure.Storage
{
    /// <summary>
    /// 本地文件存储实现（默认）。
    /// 使用传入的 objectKey 作为 wwwroot 下的相对路径保存并返回对象键。
    /// </summary>
    public class LocalFileStorage : IFileStorage
    {
        private static string NormalizeKey(string key) => key.Trim().TrimStart('/').Replace('\\', '/');

        public async Task<string> SaveAsync(Stream stream, string objectKey, string contentType)
        {
            var key = NormalizeKey(objectKey);
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", key.Replace('/', Path.DirectorySeparatorChar));
            var dir = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            using (var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                await stream.CopyToAsync(fs);
            }
            // 返回对象键
            return key;
        }

        public Task<Stream?> GetAsync(string objectKey)
        {
            var key = NormalizeKey(objectKey);
            var full = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", key.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(full)) return Task.FromResult<Stream?>(null);
            Stream fs = new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.Read);
            return Task.FromResult<Stream?>(fs);
        }

        public Task<bool> DeleteAsync(string objectKey)
        {
            var key = NormalizeKey(objectKey);
            var full = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", key.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full))
            {
                File.Delete(full);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}
