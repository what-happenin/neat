---
title: 外部接口调用方案 (HTTP Infrastructure)
order: 2
lastUpdated: true
---

# 外部接口调用方案 (HTTP Infrastructure)

## 1. 核心设计理念

本项目采用 **"统一入口 + 强类型参数"** 的轻量级封装方案，旨在解决以下问题：
- **分散的 HttpClient 调用**：避免到处 `new HttpClient` 或使用静态辅助类。
- **不可测试**：静态方法难以 Mock，通过 DI 注入 `HttpClientWrapper` 解决。
- **过度抽象**：拒绝为了模式而模式的 `IHttpClient` 接口，直接使用 `HttpClientWrapper` 作为唯一事实来源。

## 2. 组件架构

所有核心代码位于 `Server/Common/Infrastructure/Http`：

| 组件 | 说明 |
| :--- | :--- |
| **HttpClientWrapper** | **唯一入口**。封装了 `System.Net.Http.HttpClient`，负责发送请求、处理响应、统一日志。 |
| **HttpRequest** | **参数对象**。包含 Method, Url, Body, Headers, Timeout, ResponseMode。 |
| **HttpResponse** | **响应对象**。包含 StatusCode, Content (String), Stream (流)。 |
| **HttpResponseMode** | **枚举**。控制响应读取方式 (`Default` 读取字符串, `Stream` 读取流)。 |

### 依赖注入注册

在 `Server/API/Extensions/HttpExtensions.cs` 中注册：

```csharp
// Program.cs 中调用: builder.Services.AddHttpModule();
public static IServiceCollection AddHttpModule(this IServiceCollection services)
{
    // 注册 Typed Client，生命周期由 HttpClientFactory 管理
    services.AddHttpClient<HttpClientWrapper>();
    return services;
}
```

## 3. 调用示例

### 3.1 基础用法 (GET/POST)

推荐在 Service 构造函数中注入 `HttpClientWrapper`：

```csharp
public class MyService
{
    private readonly HttpClientWrapper _http;

    public MyService(HttpClientWrapper http)
    {
        _http = http;
    }

    public async Task DoSomethingAsync()
    {
        // GET 请求
        var resp = await _http.SendAsync(new HttpRequest
        {
            Method = HttpMethod.Get,
            Url = "https://api.example.com/data"
        });

        // POST 请求 (自动序列化 Body 为 JSON)
        var postResp = await _http.SendAsync(new HttpRequest
        {
            Method = HttpMethod.Post,
            Url = "https://api.example.com/submit",
            Body = new { Id = 1, Name = "Test" }
        });
    }
}
```

### 3.2 替换旧版 RequestHelper (重构指引)

以微信支付服务 (`WeChatExecuteService`) 为例：

**旧代码 (RequestHelper):**
```csharp
// 静态调用，难以测试，依赖隐式
var result = await RequestHelper.PostAsync(url, jsonBody, headers);
```

**新代码 (HttpClientWrapper):**
```csharp
// 1. 构造 HttpRequest 对象
var request = new Common.Infrastructure.Http.HttpRequest
{
    Method = HttpMethod.Post,
    Url = url,
    Body = model, // 直接传对象，无需手动 Json 序列化
    Headers = headers.ToDictionary(kv => kv.Key, kv => kv.Value)
};

// 2. 发送请求
var resp = await _httpClient.SendAsync(request);

// 3. 处理结果
if (resp.StatusCode == System.Net.HttpStatusCode.OK)
{
    var result = JsonHelper.ToJson<WeChatPayNativeResultDto>(resp.Content);
}
```

> **注意**：如果遇到 `HttpRequest` 类名冲突 (与 `Microsoft.AspNetCore.Http.HttpRequest` 冲突)，请使用全限定名 `Common.Infrastructure.Http.HttpRequest`。

## 4. 高级功能与扩展

### 4.1 下载/流式处理 (Stream)

如需下载大文件或处理流，设置 `ResponseMode = HttpResponseMode.Stream`：

```csharp
var resp = await _http.SendAsync(new HttpRequest
{
    Url = "https://example.com/large-file.zip",
    ResponseMode = HttpResponseMode.Stream
});

// 获取流 (注意：调用方负责释放流)
using var stream = resp.Stream;
// ... 处理流
```

### 4.2 日志与 TraceId 注入 (扩展点)

当前 `HttpClientWrapper` 已内置基础日志。如需更复杂的 TraceId 注入，建议在 `HttpExtensions.cs` 中配置 `DelegatingHandler`：

**扩展步骤 (示例):**

1. 定义 Handler:
```csharp
public class TraceIdHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // 注入 TraceId
        request.Headers.Add("X-Trace-Id", Guid.NewGuid().ToString());
        return await base.SendAsync(request, cancellationToken);
    }
}
```

2. 注册 Handler (在 `HttpExtensions.cs`):
```csharp
services.AddTransient<TraceIdHandler>();
services.AddHttpClient<HttpClientWrapper>()
        .AddHttpMessageHandler<TraceIdHandler>(); // 串联 Handler
```

### 4.3 重试机制 (Polly)

建议使用 `Microsoft.Extensions.Http.Polly` 进行稳健的重试配置：

```csharp
// 在 HttpExtensions.cs 中
services.AddHttpClient<HttpClientWrapper>()
        .AddTransientHttpErrorPolicy(p =>
            p.WaitAndRetryAsync(3, _ => TimeSpan.FromMilliseconds(600)));
```

## 5. 常见问题 (FAQ)

**Q: 为什么没有 IHttpClientWrapper 接口？**
A: `HttpClientWrapper` 本身已经足够稳定且轻量，且 `HttpClient` 已经是抽象层。额外定义接口会增加维护成本而无实际收益。单元测试时，可以直接 Mock `HttpClientWrapper` (如果方法是 virtual) 或使用 `MockHttpMessageHandler` 测试底层的 `HttpClient`。

**Q: 如何处理非 200 响应？**
A: `SendAsync` 内部会检查 `IsSuccessStatusCode`。如果失败，会抛出包含状态码和响应内容的 `HttpRequestException`，确保errors被及时捕获。
