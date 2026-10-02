using HtmlAgilityPack;
using Core.Infrastructure.Urls;

namespace Core.Helpers
{
    /// <summary>
    /// 富文本 URL 重写工具（HtmlAgilityPack 实现）
    /// - 出库：相对路径/对象键 → 可访问URL
    /// - 入库：绝对URL → 相对路径（/key）
    /// 说明：使用纯函数静态方法，便于在 AutoMapper Resolver 或服务层复用。
    /// </summary>
    public static partial class HtmlHelper
    {
        private static readonly string[] TargetTags = new[] { "img", "source", "video", "script", "link", "a" };
        private static readonly string[] TargetAttrs = new[] { "src", "href" };

        /// <summary>
        /// 去除富文本中的HTML标签
        /// </summary>
        /// <param name="html">HTML字符串</param>
        /// <param name="length">截取长度</param>
        public static string ReplaceHtmlTag(string html, int length = 0)
        {
            string strText = MyRegex().Replace(html, "");
            strText = HtmlEntityRegex().Replace(strText, "");

            if (length > 0 && strText.Length > length)
            {
                return strText.Substring(0, length);
            }

            return strText;
        }

        /// <summary>
        /// 截取字符长度
        /// </summary>
        /// <param name="inputString">字符串</param>
        /// <param name="len">截取长度</param>
        public static string CutString(string? inputString, int length)
        {
            if (inputString == null)
            {
                return string.Empty;
            }

            inputString = ReplaceHtmlTag(inputString);
            string newString = inputString.Length <= length
                ? inputString
                : inputString.Length > 3 ? inputString.Substring(0, length - 3) + "..." : inputString.Substring(0, length);
            return newString;
        }

        /// <summary>
        /// 出库：将 HTML 中的相对路径改写为可访问URL（使用 toPublicUrl 规则）。
        /// </summary>
        public static string RewriteHtmlToPublicUrls(string? html, Func<string, string?> toPublicUrl, bool handleSrcset = true)
        {
            if (string.IsNullOrWhiteSpace(html))
            {
                return html ?? string.Empty;
            }

            var doc = new HtmlDocument();
            doc.OptionFixNestedTags = true;
            doc.LoadHtml(html);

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

                    var publicUrl = toPublicUrl(val);
                    if (!string.IsNullOrWhiteSpace(publicUrl))
                    {
                        attr.Value = publicUrl;
                    }
                }
                if (handleSrcset)
                {
                    var srcset = node.Attributes["srcset"];
                    if (srcset != null && !string.IsNullOrWhiteSpace(srcset.Value))
                    {
                        srcset.Value = RewriteSrcSet(srcset.Value, toPublicUrl);
                    }
                }
            }
            return doc.DocumentNode.OuterHtml;
        }

        /// <summary>
        /// 入库：将 HTML 中的绝对URL改写为相对路径（/key）。
        /// </summary>
        public static string RewriteHtmlToRelativePaths(string? html, Func<string, string> toRelativePath, bool handleSrcset = true)
        {
            if (string.IsNullOrWhiteSpace(html))
            {
                return html ?? string.Empty;
            }

            var doc = new HtmlDocument();
            doc.OptionFixNestedTags = true;
            doc.LoadHtml(html);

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
                    if (string.IsNullOrWhiteSpace(val))
                    {
                        continue;
                    }
                    // 绝对URL或相对路径均做一次归一化（保证 /key 形式）
                    attr.Value = toRelativePath(val);
                }
                if (handleSrcset)
                {
                    var srcset = node.Attributes["srcset"];
                    if (srcset != null && !string.IsNullOrWhiteSpace(srcset.Value))
                    {
                        srcset.Value = RewriteSrcSet(srcset.Value, toRelativePath);
                    }
                }
            }
            return doc.DocumentNode.OuterHtml;
        }

        // 解析并重写 srcset，支持 "a.jpg 1x, b.jpg 2x" 等形式
        private static string RewriteSrcSet(string srcset, Func<string, string?> rewriter)
        {
            var parts = srcset.Split(',')
                              .Select(p => p.Trim())
                              .Where(p => !string.IsNullOrWhiteSpace(p))
                              .Select(p =>
                              {
                                  var seg = p.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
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

        [System.Text.RegularExpressions.GeneratedRegex("<[^>]+>")]
        private static partial System.Text.RegularExpressions.Regex MyRegex();

        [System.Text.RegularExpressions.GeneratedRegex("&[^;]+;")]
        private static partial System.Text.RegularExpressions.Regex HtmlEntityRegex();
    }
}
