using System.IO;
using System.Threading.Tasks;

namespace Common.Infrastructure.Storage
{
    /// <summary>
    /// 文件存储抽象，统一使用对象键（objectKey）进行读写，不负责URL拼接/签名。
    /// </summary>
    public interface IFileStorage
    {
        /// <summary>
        /// 保存文件流，返回对象键（相对路径，如 upload/yyyyMM/dd/file.ext）。
        /// </summary>
        Task<string> SaveAsync(Stream stream, string objectKey, string contentType);

        /// <summary>
        /// 读取文件流（按对象键）。
        /// </summary>
        Task<Stream?> GetAsync(string objectKey);

        /// <summary>
        /// 删除文件（按对象键）。
        /// </summary>
        Task<bool> DeleteAsync(string objectKey);
    }
}
