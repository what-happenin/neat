using System.IO;
using System.Threading.Tasks;

namespace Common.Infrastructure.Storage
{
    /// <summary>
    /// 文件存储抽象，支持本地与OSS等多实现。
    /// </summary>
    public interface IFileStorage
    {
        /// <summary>
        /// 保存文件流，返回可供持久引用的相对/绝对路径。
        /// </summary>
        Task<string> SaveAsync(Stream stream, string fileName, string contentType);

        /// <summary>
        /// 读取文件流（如需）。
        /// </summary>
        Task<Stream?> GetAsync(string path);

        /// <summary>
        /// 删除文件（如需）。
        /// </summary>
        Task<bool> DeleteAsync(string path);
    }
}

