using Microsoft.AspNetCore.Http;

namespace Common.Infrastructure.Urls
{
    /// <summary>
    /// 将对象键/相对路径转换为可访问的公开URL的提供者。
    /// 约定：数据层统一存相对路径（如 /upload/yyyyMM/dd/xxx.ext 或 upload/yyyyMM/dd/xxx.ext）。
    /// </summary>
    public interface IFileUrlProvider
    {
        /// <summary>
        /// 将相对路径（或对象键）转换为可访问的URL。
        /// - 若为绝对URL（http/https/blob/data），原样返回
        /// - 若配置了OSS且有PublicDomain，返回 PublicDomain + "/" + key
        /// - 否则返回 "/" + key
        /// </summary>
        string? ToPublicUrl(string? pathOrKey, HttpContext? httpContext = null);
    }
}

