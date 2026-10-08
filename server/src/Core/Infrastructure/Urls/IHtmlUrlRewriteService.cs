namespace Core.Infrastructure.Urls;

/// <summary>
/// 富文本 URL 重写服务（《07-方案》批 5：由 Core/Helpers/HtmlHelper 归位到 URL 基础设施层，改为注入服务）
/// </summary>
/// <remarks>
/// 原 <c>HtmlHelper</c> 是静态类，被 AutoMapper 的富文本 Resolver 以静态方式调用，属错层（URL 重写是基础设施能力，
/// 依赖 <see cref="IFileUrlProvider"/> 与 <see cref="PathKeyHelper"/>，本就应与其同层）。现改为经 DI 注入。
/// </remarks>
public interface IHtmlUrlRewriteService
{
    /// <summary>
    /// 出库：将 HTML 中的相对路径/对象键改写为可访问 URL（src/href/srcset 均处理）。
    /// </summary>
    string? ToPublicUrls(string? html);

    /// <summary>
    /// 入库：将 HTML 中的绝对 URL 改写为相对路径（/key 形式）。
    /// </summary>
    string? ToRelativePaths(string? html);
}