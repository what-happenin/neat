using AutoMapper;
using Core.Helpers;
using Core.Infrastructure.Urls;

namespace Domain.Profiles.Resolvers
{
    /// <summary>
    /// 将富文本中的相对路径（src/href/srcset）重写为可访问URL（HtmlAgilityPack 实现）。
    /// </summary>
    public class HtmlToPublicUrlResolver<TSource, TDestination> : IMemberValueResolver<TSource, TDestination, string?, string?>
    {
        private readonly IFileUrlProvider _provider;
        public HtmlToPublicUrlResolver(IFileUrlProvider provider) { _provider = provider; }

        public string? Resolve(TSource source, TDestination destination, string? sourceMember, string? destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(sourceMember))
            {
                return destMember;
            }
            // 借助 HtmlAgilityPack 进行DOM解析与改写（更稳健，覆盖引号/无引号/srcset等场景）
            return HtmlHelper.RewriteHtmlToPublicUrls(sourceMember, url => _provider.ToPublicUrl(url) ?? url, handleSrcset: true);
        }
    }

    /// <summary>
    /// 将富文本中的相对路径（src/href/srcset）重写为可访问URL，针对非空字符串目标属性。
    /// </summary>
    public class HtmlToPublicUrlStringResolver<TSource, TDestination> : IMemberValueResolver<TSource, TDestination, string?, string>
    {
        private readonly IFileUrlProvider _provider;
        public HtmlToPublicUrlStringResolver(IFileUrlProvider provider) { _provider = provider; }

        public string Resolve(TSource source, TDestination destination, string? sourceMember, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(sourceMember))
            {
                return destMember ?? string.Empty;
            }
            // 借助 HtmlAgilityPack 进行DOM解析与改写
            var result = HtmlHelper.RewriteHtmlToPublicUrls(sourceMember, url => _provider.ToPublicUrl(url) ?? url, handleSrcset: true);
            return result ?? string.Empty;
        }
    }

    /// <summary>
    /// 将富文本中的绝对URL重写为相对路径（对象键）（HtmlAgilityPack 实现）。
    /// </summary>
    public class HtmlToRelativePathResolver<TSource, TDestination> : IMemberValueResolver<TSource, TDestination, string?, string?>
    {
        public string? Resolve(TSource source, TDestination destination, string? sourceMember, string? destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(sourceMember))
            {
                return destMember;
            }
            // 将绝对URL与相对路径统一归一化为 "/key" 形式
            return HtmlHelper.RewriteHtmlToRelativePaths(sourceMember, PathKeyHelper.ToRelativePath, handleSrcset: true);
        }
    }

    /// <summary>
    /// 将富文本中的绝对URL重写为相对路径（对象键），针对非空字符串目标属性。
    /// </summary>
    public class HtmlToRelativePathStringResolver<TSource, TDestination> : IMemberValueResolver<TSource, TDestination, string?, string>
    {
        public string Resolve(TSource source, TDestination destination, string? sourceMember, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(sourceMember))
            {
                return destMember ?? string.Empty;
            }
            // 将绝对URL与相对路径统一归一化为 "/key" 形式
            var result = HtmlHelper.RewriteHtmlToRelativePaths(sourceMember, PathKeyHelper.ToRelativePath, handleSrcset: true);
            return result ?? string.Empty;
        }
    }

    /// <summary>
    /// 将单个路径字段（可能为绝对URL或相对路径）归一化为相对路径（/key），用于入库前保护。
    /// </summary>
    public class PathNormalizeResolver<TSource, TDestination> : IMemberValueResolver<TSource, TDestination, string?, string?>
    {
        public string? Resolve(TSource source, TDestination destination, string? sourceMember, string? destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(sourceMember))
            {
                return destMember;
            }

            return PathKeyHelper.ToRelativePath(sourceMember);
        }
    }
}
