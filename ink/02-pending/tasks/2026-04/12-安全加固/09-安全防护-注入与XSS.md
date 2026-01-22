# 安全防护：注入与 XSS 防御重构方案

## 1. 现状分析

### 1.1 SQL 注入 (SQL Injection)
- **现状**: 项目完全基于 `EF Core` 进行数据访问，代码中大量使用 LINQ (`Where`, `FirstOrDefault`)。
- **审计结果**: 未发现使用 `FromSqlRaw`, `ExecuteSqlRaw` 等执行原生非参数化 SQL 的情况。
- **评估**: **安全**。EF Core 默认对参数进行参数化处理，天然免疫 SQL 注入。

### 1.2 跨站脚本攻击 (XSS)
- **现状**:
    - 输入端：未发现统一的 HTML 净化机制。`FileService` 仅做了扩展名检查。
    - 输出端：API 直接返回 JSON 数据。如果前端使用 Vue 的 `v-html` 渲染富文本内容（如文章详情、题目描述），且后端未清洗，存在存储型 XSS 风险。
    - `HtmlHelper.cs` 提供了 `ReplaceHtmlTag` (暴力去除标签) 和 URL 重写，但不是专业的 XSS 清洗器。
- **评估**: **高风险**。对于富文本场景（如 `Article.Content`），如果攻击者提交包含 `<script>` 的恶意代码，管理员或其他用户浏览时将被执行。

## 2. 重构设计

### 2.1 引入 HTML Sanitizer
使用业界标准的 .NET 库 `HtmlSanitizer` (NuGet: `Ganss.Xss`) 来清洗富文本输入。不要自己写正则替换，非常容易被绕过。

**安装**:
```bash
dotnet add package HtmlSanitizer
```

**工具类封装**:
```csharp
public static class XssHelper
{
    private static readonly HtmlSanitizer _sanitizer;

    static XssHelper()
    {
        _sanitizer = new HtmlSanitizer();
        // 配置允许的标签和属性（白名单模式）
        _sanitizer.AllowedTags.Add("img");
        _sanitizer.AllowedAttributes.Add("src");
        _sanitizer.AllowedAttributes.Add("style"); // 视情况开启
        // 禁止危险标签
        _sanitizer.RemovingTag += (s, e) => {
            if (e.Tag.TagName == "script" || e.Tag.TagName == "iframe") 
                Console.WriteLine($"Blocked tag: {e.Tag.TagName}");
        };
    }

    public static string Sanitize(string html)
    {
        if (string.IsNullOrWhiteSpace(html)) return html;
        return _sanitizer.Sanitize(html);
    }
}
```

### 2.2 入库前清洗 (Input Sanitization)
在 `Service` 层或 `AutoMapper` 映射阶段进行清洗。

**方案 A: AutoMapper Resolver (推荐)**
修改 `HtmlUrlRewriteResolvers.cs` 或新建 `XssSanitizeResolver`，在 DTO -> Entity 映射时自动清洗。

```csharp
public class XssSanitizeResolver : IMemberValueResolver<object, object, string, string>
{
    public string Resolve(object source, object destination, string sourceMember, string destMember, ResolutionContext context)
    {
        return XssHelper.Sanitize(sourceMember);
    }
}

// Profile 配置
CreateMap<ArticleCreateDto, Article>()
    .ForMember(d => d.Content, opt => opt.MapFrom(new XssSanitizeResolver(), s => s.Content));
```

### 2.3 安全响应头 (Security Headers)
配置中间件添加 HTTP 安全头，指导浏览器阻断潜在攻击。

**在 `Program.cs` 中添加**:
```csharp
app.Use(async (context, next) =>
{
    // 禁止 MIME 类型嗅探
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    // 防点击劫持
    context.Response.Headers.Append("X-Frame-Options", "DENY");
    // XSS 过滤器 (旧浏览器支持)
    context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
    // CSP 内容安全策略 (按需配置，严格限制脚本来源)
    // context.Response.Headers.Append("Content-Security-Policy", "default-src 'self'; script-src 'self' 'unsafe-inline' https://trusted.cdn.com;");
    
    await next();
});
```

## 3. 实施建议

1.  **保持 EF Core 纯洁性**: 团队开发规范中明确禁止使用 `FromSqlRaw` 拼接字符串。如果必须写复杂 SQL，必须使用参数化查询 (`{0}`, `{1}`).
2.  **富文本专项治理**: 找出系统中所有涉及富文本的字段（文章内容、题目题干、备注等），统一加上 `XssHelper.Sanitize`。
3.  **前端配合**: 前端尽量减少使用 `v-html`。必须使用时，确保该数据来源是可信的（即已经过后端清洗）。

## 4. 收益评估
- **合规性**: 满足等保（MLPS）关于输入验证和代码安全的要求。
- **用户保护**: 防止用户被恶意脚本窃取 Cookie 或重定向。
- **鲁棒性**: 即使前端验证被绕过，后端依然能保证入库数据的安全性。
