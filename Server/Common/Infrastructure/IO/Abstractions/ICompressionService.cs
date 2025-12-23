using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Common.Infrastructure.IO.Abstractions
{
    /// <summary>
    /// 压缩服务接口
    /// </summary>
    public interface ICompressionService
    {
        /// <summary>
        /// 压缩多个文件到 ZIP
        /// </summary>
        /// <param name="files">文件路径集合</param>
        /// <param name="zipFileName">生成的 ZIP 文件名</param>
        /// <returns>ZIP 文件字节数组</returns>
        Task<byte[]> CompressAsync(IEnumerable<string> files, string zipFileName);

        /// <summary>
        /// 压缩多个流到 ZIP
        /// </summary>
        /// <param name="streams">键：文件名  值：文件流</param>
        /// <param name="zipFileName">ZIP 文件名</param>
        /// <returns>ZIP 文件字节数组</returns>
        Task<byte[]> CompressStreamAsync(IDictionary<string, Stream> streams, string zipFileName);
    }
}
