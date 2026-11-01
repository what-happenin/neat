using HtmlAgilityPack;

namespace Core.Infrastructure.Urls;

/// <summary>
/// 富文本 URL 重写服务实现（HtmlAgilityPack 实现）
/// </summary>
/// <remarks>
/// 出库（入库反）：
/// - ToPublicUrls：相对路径/对象键 → 可访问 URL（依赖 <see cref="IFileUrlProvider.ToPublicUrl"/>）。
/// - ToRelativePaths：绝对 URL → 相对路径（/key）。
/// </remarks>
public class HtmlUrlRewriteService(IFileUrlProvider fileUrlProvider) : IHtmlUrlRewriteService
{
    private static readonly string[] TargetTags = ["img", "source", "video", "script", "link", "a"];
    private static readonly string[] TargetAttrs = ["src", "href"];
    private readonly IFileUrlProvider _fileUrlProvider = fileUrlProvider;

    /// <inheritdoc />
    public string? ToPublicUrls(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return html;
        }

        var doc = Load(html);
        foreach (var node in doc.DocumentNode.Descendants().Where(static n => TargetTags.Contains(n.Name, StringComparer.OrdinalIgnoreCase)))
        {
            foreach (var attrName in TargetAttrs)
            {
                var attr = node.Attributes[attrName];
                if (attr == null)
                {
                    continue;
                }

                var val = attr.Value?.Trim();
                if (string.IsNullOrEmpty(val) || PathKeyHelper.IsAbsoluteUrl(val))
                {
                    continue;
                }

                var publicUrl = _fileUrlProvider.ToPublicUrl(val);
                if (!string.IsNullOrWhiteSpace(publicUrl))
                {
                    attr.Value = publicUrl;
                }
            }

            var srcset = node.Attributes["srcset"];
            if (srcset != null && !string.IsNullOrWhiteSpace(srcset.Value))
            {
                srcset.Value = RewriteSrcSet(srcset.Value, url =>
                    PathKeyHelper.IsAbsoluteUrl(url) ? url : (_fileUrlProvider.ToPublicUrl(url) ?? url));
            }
        }
        return doc.DocumentNode.OuterHtml;
    }

    /// <inheritdoc />
    public string? ToRelativePaths(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return html;
        }

        var doc = Load(html);
        foreach (var node in doc.DocumentNode.Descendants().Where(static n => TargetTags.Contains(n.Name, StringComparer.OrdinalIgnoreCase)))
        {
            foreach (var attrName in TargetAttrs)
            {
                var attr = node.Attributes[attrName];
                if (attr == null)
                {
                    continue;
                }

                var val = attr.Value?.Trim();
                if (string.IsNullOrEmpty(val))
                {
                    continue;
                }

                attr.Value = PathKeyHelper.ToRelativePath(val)!;
            }

            var srcset = node.Attributes["srcset"];
            if (srcset != null && !string.IsNullOrWhiteSpace(srcset.Value))
            {
                srcset.Value = RewriteSrcSet(srcset.Value, PathKeyHelper.ToRelativePath);
            }
        }
        return doc.DocumentNode.OuterHtml;
    }

    /// <summary>
    /// 解析 HTML 并容错修正嵌套标签。
    /// </summary>
    private static HtmlDocument Load(string html)
    {
        var doc = new HtmlDocument();
        doc.OptionFixNestedTags = true;
        doc.LoadHtml(html);
        return doc;
    }

    /// <summary>
    /// 解析并重写 srcset，支持 "a.jpg 1x, b.jpg 2x" 等形式。
    /// </summary>
    private static string RewriteSrcSet(string srcset, Func<string, string?> rewriter)
    {
        var parts = srcset.Split(',')
                          .Select(static p => p.Trim())
                          .Where(static p => !string.IsNullOrWhiteSpace(p))
                          .Select(p =>
                          {
                              var seg = p.Split([' '], StringSplitOptions.RemoveEmptyEntries);
                              if (seg.Length == 0)
                              {
                                  return p; // 容错
                              }

                              var url = seg[0];
                              var rest = seg.Length > 1 ? string.Join(' ', seg.Skip(1)) : string.Empty;
                              var newUrl = PathKeyHelper.IsAbsoluteUrl(url) ? url : (rewriter(url) ?? url);
                              return string.IsNullOrEmpty(rest) ? newUrl : $"{newUrl} {rest}";
                          });
        return string.Join(", ", parts);
    }
}
