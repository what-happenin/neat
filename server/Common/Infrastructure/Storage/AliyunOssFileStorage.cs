using Aliyun.OSS;
using System.IO;
using System.Threading.Tasks;

namespace Common.Infrastructure.Storage
{
    /// <summary>
    /// 阿里云 OSS 存储实现
    /// </summary>
    public class AliyunOssFileStorage : IFileStorage
    {
        private readonly string _endpoint;
        private readonly string _bucket;
        private readonly string _accessKeyId;
        private readonly string _accessKeySecret;
        private readonly string? _publicDomain; // 自定义访问域名（CDN/绑定域名），可空

        public AliyunOssFileStorage(string endpoint, string bucket, string accessKeyId, string accessKeySecret, string? publicDomain = null)
        {
            _endpoint = endpoint.Trim();
            _bucket = bucket.Trim();
            _accessKeyId = accessKeyId.Trim();
            _accessKeySecret = accessKeySecret.Trim();
            _publicDomain = string.IsNullOrWhiteSpace(publicDomain) ? null : publicDomain.Trim().TrimEnd('/');
        }

        private static string NormalizeKey(string key) => key.Trim().TrimStart('/').Replace('\\', '/');

        public async Task<string> SaveAsync(Stream stream, string objectKey, string contentType)
        {
            var client = new OssClient(_endpoint, _accessKeyId, _accessKeySecret);
            var putMeta = new ObjectMetadata();
            if (!string.IsNullOrWhiteSpace(contentType)) putMeta.ContentType = contentType;

            var key = NormalizeKey(objectKey);
            await Task.Run(() => client.PutObject(_bucket, key, stream, putMeta));

            // 统一返回对象键（相对路径），不返回完整URL
            return key;
        }

        public async Task<Stream?> GetAsync(string objectKey)
        {
            var client = new OssClient(_endpoint, _accessKeyId, _accessKeySecret);
            var key = NormalizeKey(objectKey);

            return await Task.Run(() =>
            {
                var result = client.GetObject(_bucket, key);
                var ms = new MemoryStream();
                result.Content.CopyTo(ms);
                ms.Position = 0;
                return (Stream)ms;
            });
        }

        public async Task<bool> DeleteAsync(string objectKey)
        {
            var client = new OssClient(_endpoint, _accessKeyId, _accessKeySecret);
            var key = NormalizeKey(objectKey);
            await Task.Run(() => client.DeleteObject(_bucket, key));
            return true;
        }
    }
}
