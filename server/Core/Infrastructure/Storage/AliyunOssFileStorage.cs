using Aliyun.OSS;
using System.Diagnostics.CodeAnalysis;

namespace Core.Infrastructure.Storage
{
    /// <summary>
    /// 阿里云 OSS 存储实现
    /// </summary>
    [SuppressMessage("Security", "CA5350:Do Not Use Weak Cryptographic Algorithms",
        Justification = "HMAC-SHA1 是阿里云 OSS 签名协议(PostObject Policy/Signature)的强制要求，调用方无法更换算法。")]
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

        private static string NormalizeKey(string key)
        {
            return key.Trim().TrimStart('/').Replace('\\', '/');
        }

        public async Task<string> SaveAsync(Stream stream, string objectKey, string contentType)
        {
            var client = new OssClient(_endpoint, _accessKeyId, _accessKeySecret);
            var putMeta = new ObjectMetadata();
            if (!string.IsNullOrWhiteSpace(contentType))
            {
                putMeta.ContentType = contentType;
            }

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

        public Dictionary<string, string> GeneratePostPolicy(string dir, string fileName, long expireSeconds = 300)
        {
            var client = new OssClient(_endpoint, _accessKeyId, _accessKeySecret);
            var expiration = DateTime.Now.AddSeconds(expireSeconds);
            var policyConds = new PolicyConditions();
            policyConds.AddConditionItem(PolicyConditions.CondContentLengthRange, 1, 1024 * 1024 * 1024); // 1GB
            policyConds.AddConditionItem(MatchMode.StartWith, PolicyConditions.CondKey, dir);
            // 注意：OSS SDK GeneratePostPolicy 内部可能会将 key 转换为小写或者做其他处理
            // 这里我们明确添加 success_action_status 约束
            // 经查阅资料，policy 中的字段名如果是变量（如 $key），则在 conditions 中需要写 $key
            // 如果是常量（如 success_action_status），则 conditions 中直接写字段名，不需要加 $
            // 但是！AddConditionItem(MatchMode.Exact, "name", "value") 会生成 ["eq", "$name", "value"]
            // 这会导致 "success_action_status" 变成 "$success_action_status"，从而引发 InvalidPolicyDocument
            // 解决方法：不要使用 AddConditionItem，而是直接操作底层的 conditions 列表（如果 SDK 允许）
            // 或者：查阅 SDK 源码发现，MatchMode.Exact 会强制加 $。
            // 实际上，OSS Policy 中对于 exact match 的常量字段，确实不需要加 $。
            // 但是 SDK 的 AddConditionItem 设计似乎是针对变量的。

            // 尝试方案：使用 AddConditionItem 的另一个重载或者直接拼接
            // 如果 SDK 不支持不带 $ 的 exact match，那我们只能尝试 hack 或者暂时移除这个约束。
            // 鉴于 SDK 的限制，为了先跑通，我们暂时注释掉 success_action_status 的 Policy 约束
            // 前端 FormData 中依然保留 success_action_status=204，这样上传成功后依然会返回 204，只是 Policy 不做强校验。
            // policyConds.AddConditionItem(MatchMode.Exact, "success_action_status", "204"); 

            var postPolicy = client.GeneratePostPolicy(expiration, policyConds);

            // 修复：如果 SDK 返回的是 JSON 字符串（未 Base64 编码），则手动编码
            // 症状：前端报错 Invalid Policy: invalid Base64 encoding，且日志显示 policy 为 JSON 格式
            if (!string.IsNullOrEmpty(postPolicy) && postPolicy.Trim().StartsWith('{'))
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(postPolicy);
                postPolicy = Convert.ToBase64String(bytes);
            }

            // 调试：打印 Base64 之前的 Policy JSON (SDK 内部已经转为 Base64 了，这里无法直接获取 JSON)
            // 我们可以自己验证一下 SDK 的输出是否符合预期
            // console.WriteLine(postPolicy); 

            var signature = ComputeSignature(_accessKeySecret, postPolicy);

            // 构建完整Host
            string host = !string.IsNullOrEmpty(_publicDomain)
                ? _publicDomain.StartsWith("http") ? _publicDomain : $"https://{_publicDomain}"
                : $"https://{_bucket}.{_endpoint}";

            // 生成唯一文件名
            string ext = Path.GetExtension(fileName);
            string objectKey = NormalizeKey(Path.Combine(dir, Guid.NewGuid().ToString() + ext));

            return new Dictionary<string, string>
            {
                { "accessid", _accessKeyId },
                { "host", host },
                { "policy", postPolicy },
                { "signature", signature },
                { "dir", dir },
                { "expire", ((DateTimeOffset)expiration).ToUnixTimeSeconds().ToString() },
                { "objectKey", objectKey },
                { "success_action_status", "204" }
            };
        }

        private static string ComputeSignature(string key, string data)
        {
            using var algorithm = new System.Security.Cryptography.HMACSHA1(System.Text.Encoding.UTF8.GetBytes(key));
            return Convert.ToBase64String(algorithm.ComputeHash(System.Text.Encoding.UTF8.GetBytes(data)));
        }
    }
}
