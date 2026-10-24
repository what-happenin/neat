using AutoMapper;
using Core.Infrastructure.Urls;

namespace Domain.Profiles.Resolvers
{
    /// <summary>
    /// 将富文本中的相对路径（src/href/srcset）重写为可访问URL（经 IHtmlUrlRewriteService 处理，HtmlAgilityPack 实现）。
    /// </summary>
    public class HtmlToPublicUrlResolver<TSource, TDestination> : IMemberValueResolver<TSource, TDestination, string?, string?>
    {
        private readonly IHtmlUrlRewriteService _html;
        public HtmlToPublicUrlResolver(IHtmlUrlRewriteService html) { _html = html; }

        public string? Resolve(TSource source, TDestination destination, string? sourceMember, string? destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(sourceMember))
            {
                return destMember;
            }
            return _html.ToPublicUrls(sourceMember);
        }
    }

    /// <summary>
    /// 将富文本中的相对路径（src/href/srcset）重写为可访问URL，针对非空字符串目标属性。
    /// </summary>
    public class HtmlToPublicUrlStringResolver<TSource, TDestination> : IMemberValueResolver<TSource, TDestination, string?, string>
    {
        private readonly IHtmlUrlRewriteService _html;
        public HtmlToPublicUrlStringResolver(IHtmlUrlRewriteService html) { _html = html; }

        public string Resolve(TSource source, TDestination destination, string? sourceMember, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(sourceMember))
            {
                return destMember ?? string.Empty;
            }
            return _html.ToPublicUrls(sourceMember) ?? string.Empty;
        }
    }

    /// <summary>
    /// 将富文本中的绝对URL重写为相对路径（对象键）（经 IHtmlUrlRewriteService 处理，HtmlAgilityPack 实现）。
    /// </summary>
    public class HtmlToRelativePathResolver<TSource, TDestination> : IMemberValueResolver<TSource, TDestination, string?, string?>
    {
        private readonly IHtmlUrlRewriteService _html;
        public HtmlToRelativePathResolver(IHtmlUrlRewriteService html) { _html = html; }

        public string? Resolve(TSource source, TDestination destination, string? sourceMember, string? destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(sourceMember))
            {
                return destMember;
            }
            return _html.ToRelativePaths(sourceMember);
        }
    }

    /// <summary>
    /// 将富文本中的绝对URL重写为相对路径（对象键），针对非空字符串目标属性。
    /// </summary>
    public class HtmlToRelativePathStringResolver<TSource, TDestination> : IMemberValueResolver<TSource, TDestination, string?, string>
    {
        private readonly IHtmlUrlRewriteService _html;
        public HtmlToRelativePathStringResolver(IHtmlUrlRewriteService html) { _html = html; }

        public string Resolve(TSource source, TDestination destination, string? sourceMember, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(sourceMember))
            {
                return destMember ?? string.Empty;
            }
            return _html.ToRelativePaths(sourceMember) ?? string.Empty;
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