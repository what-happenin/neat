---
title: 多语言国际化集成方案
---

# 多语言国际化集成方案

## 1. 概述

本方案旨在以最小的侵入性实现前后端多语言能力。核心原则是：**后端负责 API 消息翻译，前端负责 UI 界面翻译**。

### 1.1 核心策略
*   **后端 (.NET Core)**:
    *   不使用复杂的 Database 存储，初期使用 JSON 文件。
    *   通过 `Accept-Language` Header 识别用户语言。
    *   封装轻量级 `ITextProvider` 服务，提供统一的文案获取接口。
*   **前端 (Vue 3)**:
    *   使用 `vue-i18n` (v9) 进行 UI 国际化。
    *   使用 JSON 文件管理前端文案。
    *   Axios 拦截器自动注入 `Accept-Language`。

## 2. 后端集成 (Server)

### 2.1 目录结构

建议在 `Server/Common/Infrastructure` 下新增 `Localization` 模块，并按语言分目录管理模块化资源文件。

```
Server/Common/Infrastructure/
└── Localization/
    ├── Abstractions/
    │   ├── ILanguageContext.cs       # 获取当前语言上下文
    │   └── ITextProvider.cs          # 文案获取接口
    ├── Implementations/
    │   ├── HttpLanguageContext.cs    # 基于 HTTP Header 的实现
    │   └── JsonTextProvider.cs       # 基于 JSON 文件的实现
    └── Resources/
        ├── zh-CN/                    # 中文资源目录
        │   ├── Common.json           # 通用资源
        │   ├── Testing.json          # 题库/考试模块
        │   └── Learning.json         # 课程/学习模块
        └── en-US/                    # 英文资源目录
            ├── Common.json
            └── ...
```

### 2.2 核心代码实现

#### 2.2.1 定义接口

```csharp
// Server/Common/Infrastructure/Localization/Abstractions/ILanguageContext.cs
public interface ILanguageContext
{
    string CurrentLanguage { get; }
}

// Server/Common/Infrastructure/Localization/Abstractions/ITextProvider.cs
public interface ITextProvider
{
    string Get(string key);
    string Get(string key, params object[] args);
}
```

#### 2.2.2 实现语言上下文

```csharp
// Server/Common/Infrastructure/Localization/Implementations/HttpLanguageContext.cs
using Microsoft.AspNetCore.Http;
using Server.Common.Infrastructure.Localization.Abstractions;

public class HttpLanguageContext : ILanguageContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpLanguageContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string CurrentLanguage
    {
        get
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return "zh-CN";

            // 获取 Header 中的 Accept-Language
            var acceptLanguage = context.Request.Headers["Accept-Language"].ToString();
            
            // 简单处理：取第一个语言，例如 "zh-CN,zh;q=0.9" -> "zh-CN"
            var lang = acceptLanguage.Split(',').FirstOrDefault()?.Trim();
            
            // 默认回退到 zh-CN
            return string.IsNullOrEmpty(lang) ? "zh-CN" : lang;
        }
    }
}
```

#### 2.2.3 实现 JSON 文案提供者

```csharp
// Server/Common/Infrastructure/Localization/Implementations/JsonTextProvider.cs
using Newtonsoft.Json;
using System.Collections.Concurrent;
using Server.Common.Infrastructure.Localization.Abstractions;

public class JsonTextProvider : ITextProvider
{
    private readonly ILanguageContext _languageContext;
    private readonly string _resourcePath;
    // 缓存: Language -> (Key -> Value)
    private static readonly ConcurrentDictionary<string, Dictionary<string, string>> _cache = new();

    public JsonTextProvider(ILanguageContext languageContext, string rootPath)
    {
        _languageContext = languageContext;
        _resourcePath = Path.Combine(rootPath, "Common", "Infrastructure", "Localization", "Resources");
    }

    public string Get(string key)
    {
        var lang = _languageContext.CurrentLanguage;
        var dict = GetLanguageDictionary(lang);
        
        if (dict != null && dict.TryGetValue(key, out var value))
        {
            return value;
        }
        
        // 如果找不到，尝试 fallback 到 zh-CN
        if (lang != "zh-CN")
        {
            var fallbackDict = GetLanguageDictionary("zh-CN");
            if (fallbackDict != null && fallbackDict.TryGetValue(key, out var fallbackValue))
            {
                return fallbackValue;
            }
        }

        return key; // 找不到返回 key 本身
    }

    public string Get(string key, params object[] args)
    {
        var format = Get(key);
        try
        {
            return string.Format(format, args);
        }
        catch
        {
            return format;
        }
    }

    private Dictionary<string, string>? GetLanguageDictionary(string lang)
    {
        return _cache.GetOrAdd(lang, l =>
        {
            var combinedDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var langDir = Path.Combine(_resourcePath, l);
            
            if (Directory.Exists(langDir))
            {
                var files = Directory.GetFiles(langDir, "*.json", SearchOption.TopDirectoryOnly);
                foreach (var file in files)
                {
                    try 
                    {
                        var json = File.ReadAllText(file);
                        var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
                        if (dict != null)
                        {
                            foreach (var kvp in dict)
                            {
                                // 后加载的覆盖前面的
                                combinedDict[kvp.Key] = kvp.Value;
                            }
                        }
                    }
                    catch { /* 忽略格式errors */ }
                }
            }
            return combinedDict;
        });
    }
}
```

#### 2.2.4 资源文件示例

**Server/Common/Infrastructure/Localization/Resources/zh-CN/Testing.json**
```json
{
  "Testing.QuestionBank.NotFound": "题库[{0}]不存在或已删除",
  "Testing.Question.Import.Success": "导入成功，共 {0} 条"
}
```

### 2.3 注册服务 (Server/API/Extensions/LocalizationExtensions.cs)

```csharp
public static class LocalizationExtensions
{
    public static IServiceCollection AddCustomLocalization(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ILanguageContext, HttpLanguageContext>();
        services.AddSingleton<ITextProvider>(sp => 
        {
            var env = sp.GetRequiredService<IWebHostEnvironment>();
            // 注意：这里需要 resolve scoped service inside singleton，通常不推荐。
            // 优化方案：TextProvider 注册为 Scoped，或者 Context 传参。
            // 为简化，建议 TextProvider 改为 Scoped。
            return new JsonTextProvider(
                sp.GetRequiredService<ILanguageContext>(), 
                env.ContentRootPath
            );
        });
        // 修正：ITextProvider 依赖 ILanguageContext (Scoped)，所以它也应该是 Scoped
        services.AddScoped<ITextProvider>(sp => 
        {
             // 假设资源文件在 API 项目运行目录下，或者通过配置指定
             var env = sp.GetRequiredService<IWebHostEnvironment>();
             // 注意路径可能需要根据实际部署调整，建议指向 Server/Common 下
             // 这里假设开发环境，实际部署请复制资源文件到 publish 目录
             return new JsonTextProvider(
                 sp.GetRequiredService<ILanguageContext>(), 
                 Path.Combine(env.ContentRootPath, "..") // 指向 Server 根目录，根据实际情况调整
             );
        });

        return services;
    }
}
```

### 2.4 在 Controller 中使用

```csharp
public class AuthController : ControllerBase
{
    private readonly ITextProvider _text;

    public AuthController(ITextProvider text)
    {
        _text = text;
    }

    [HttpPost("login")]
    public IActionResult Login()
    {
        // ... 逻辑 ...
        return BadRequest(_text.Get("Error.InvalidPassword"));
    }
}
```

### 2.5 DTO 表单验证多语言 (推荐 FluentValidation)

对于 `QuestionBankReqDto` 等请求对象的校验，推荐使用 **FluentValidation** 替代原生 DataAnnotations，因为后者难以动态集成自定义的 `ITextProvider`。

**1. 安装依赖**
```bash
dotnet add package FluentValidation.AspNetCore
```

**2. 定义验证器**
```csharp
public class QuestionBankReqDtoValidator : AbstractValidator<QuestionBankReqDto>
{
    public QuestionBankReqDtoValidator(ITextProvider text)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(text.Get("Testing.QuestionBank.NameRequired"))
            .MaximumLength(200).WithMessage(text.Get("Common.MaxLength", 200));
    }
}
```

**3. 注册**
```csharp
// Program.cs
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<QuestionBankReqDtoValidator>();
```

---



## 4. 开发流程规范

1.  **新增功能时**:
    *   前端 UI 上的文字，直接提取到 `src/locales/zh-CN.js`，取个语义化的 Key（如 `user.add_btn`）。
    *   后端 API 返回的errors/提示，提取到 `Server/.../Resources/zh-CN.json`，Key 建议格式 `模块.场景`（如 `User.NameRequired`）。
2.  **翻译**:
    *   定期将中文 JSON/JS 文件交给翻译人员或使用翻译工具生成 `en-US` 版本。
3.  **Key 命名建议**:
    *   前端：`module.field` (例如 `role.name`, `role.description`)
    *   后端：`Module.ErrorType` (例如 `Auth.TokenExpired`, `Order.PaymentFailed`)

## 5. 总结

本方案未引入繁重的数据库配置管理，利用 JSON 文件的便携性，非常适合代码仓库管理和多人协作。
*   **扩展性**: 未来如果需要数据库管理，只需重写 `ITextProvider` 和 `vue-i18n` 的加载逻辑即可。
*   **复用性**: `Localization` 模块和前端 `locales` 目录均可直接复制到其他项目使用。
