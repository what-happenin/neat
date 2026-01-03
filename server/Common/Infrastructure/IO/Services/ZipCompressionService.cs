using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using Common.Infrastructure.IO.Abstractions;

namespace Common.Infrastructure.IO.Services
{
    /// <summary>
    /// ZIP 压缩服务，使用 .NET 内置的 System.IO.Compression 实现。
    /// </summary>
    public class ZipCompressionService : ICompressionService
    {
        /// <summary>
        /// 从物理文件路径压缩多个文件到 ZIP 字节数组。
        /// </summary>
        /// <param name="files">要压缩的文件的完整路径集合。</param>
        /// <param name="zipFileName">此参数主要用于上下文，最终生成的 byte[] 不包含文件名信息。</param>
        /// <returns>包含 ZIP 压缩数据的字节数组。</returns>
        public async Task<byte[]> CompressAsync(IEnumerable<string> files, string zipFileName)
        {
            // 使用 MemoryStream 在内存中直接生成 ZIP 文件，避免磁盘 I/O。
            await using var memoryStream = new MemoryStream();

            // 创建一个 ZipArchive 来写入压缩数据。
            // ZipArchiveMode.Create: 创建新的存档。
            // leaveOpen: true: 存档关闭后，保持 MemoryStream 打开，以便我们能读取其内容。
            using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
            {
                foreach (var file in files)
                {
                    // 确保物理文件存在，避免因文件不存在而抛出异常。
                    if (File.Exists(file))
                    {
                        // 从文件创建压缩条目，并使用原始文件名作为条目名。
                        archive.CreateEntryFromFile(file, Path.GetFileName(file));
                    }
                }
            }

            // 此时 ZipArchive 已经被释放，所有压缩数据都已写入 MemoryStream。
            // 返回内存流中的数据。
            return memoryStream.ToArray();
        }

        /// <summary>
        /// 从内存中的流压缩多个文件到 ZIP 字节数组。
        /// </summary>
        /// <param name="streams">要压缩的流的字典，Key 是希望在 ZIP 中看到的文件名，Value 是文件内容的流。</param>
        /// <param name="zipFileName">此参数主要用于上下文，最终生成的 byte[] 不包含文件名信息。</param>
        /// <returns>包含 ZIP 压缩数据的字节数组。</returns>
        public async Task<byte[]> CompressStreamAsync(IDictionary<string, Stream> streams, string zipFileName)
        {
            await using var memoryStream = new MemoryStream();
            using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
            {
                foreach (var (fileName, stream) in streams)
                {
                    // 确保流有效且有内容。
                    if (stream != null && stream.Length > 0)
                    {
                        // 在 ZIP 存档中创建一个新的条目。
                        var entry = archive.CreateEntry(fileName);

                        // 打开条目的流以进行写入。
                        await using var entryStream = entry.Open();

                        // 将输入流的位置重置到开头，以确保从头开始复制。
                        stream.Position = 0;

                        // 将文件内容流异步复制到 ZIP 条目流中。
                        await stream.CopyToAsync(entryStream);
                    }
                }
            }

            return memoryStream.ToArray();
        }
    }
}
