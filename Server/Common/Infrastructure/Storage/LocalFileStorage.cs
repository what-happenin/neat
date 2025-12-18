using System.IO;
using System.Threading.Tasks;

namespace Common.Infrastructure.Storage
{
    /// <summary>
    /// 本地文件存储实现（默认）。
    /// 说明：配合现有 UploadController 可逐步平滑切换；返回相对路径，便于静态文件中间件访问。
    /// </summary>
    public class LocalFileStorage : IFileStorage
    {
        private readonly string _baseDir;

        public LocalFileStorage()
        {
            // 默认保存到 wwwroot/upload/qo/ 目录
            _baseDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "upload", "qo");
        }

        public async Task<string> SaveAsync(Stream stream, string fileName, string contentType)
        {
            if (!Directory.Exists(_baseDir)) Directory.CreateDirectory(_baseDir);

            var ext = Path.GetExtension(fileName);
            var newName = $"{System.Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(_baseDir, newName);

            using (var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                await stream.CopyToAsync(fs);
            }

            // 返回相对路径（供前端或后续下载使用）
            var rel = $"/upload/qo/{newName}";
            return rel;
        }

        public Task<Stream?> GetAsync(string path)
        {
            var full = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(full)) return Task.FromResult<Stream?>(null);
            Stream fs = new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.Read);
            return Task.FromResult<Stream?>(fs);
        }

        public Task<bool> DeleteAsync(string path)
        {
            var full = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full))
            {
                File.Delete(full);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}

