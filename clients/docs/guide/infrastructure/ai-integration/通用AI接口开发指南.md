---
title: 通用 AI 接口开发指南
order: 2
lastUpdated: true
tags: [AI, IChatClient, IImageGenerator, 百炼, 动态配置]
summary: "基于 Microsoft.Extensions.AI 官方抽象的 AI 能力开发指南：对话走 IChatClient、文生图走 IImageGenerator，Provider 仅需换端点密钥；模型选择为数据库动态配置（ChatSettings/VisionSettings/ImageSettings）。"
---

# 通用 AI 接口开发指南

## 1. 简介

AI 模块基于 **.NET 官方 `Microsoft.Extensions.AI` 抽象**构建：对话走 `IChatClient`、文生图走 `IImageGenerator`，业务层只依赖官方契约，不感知底层供应商。

**设计目标**：屏蔽底层模型供应商（阿里云百炼、Azure OpenAI、本地 Ollama 等 OpenAI 兼容服务）的差异，**换 Provider 只改端点与密钥，业务代码零改动**。

目前已接 Provider：

- **阿里云百炼（Bailian / DashScope）**：`Core.Infrastructure.AI.Bailian` 下适配——对话走 OpenAI 兼容端点（`compatible-mode/v1`），文生图走 `BailianImageGenerator`（任务式实现）。

> API Key、BaseUrl 等基础设施密钥保留在 `appsettings.json`（`Aliyun:Bailian` 或兼容旧名 `Bailian` 段）；模型选择属运营配置，存 Config 表（`AiConfig`），后台改、保存即生效。

## 2. 核心抽象

### 2.1 对话：IChatClient（官方 Microsoft.Extensions.AI）

```csharp
// Microsoft.Extensions.AI 已注入单例，业务层直接注入使用
public interface IChatClient
{
    Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
        ChatOptions? options = null, CancellationToken ct = default);

    IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken ct = default);
}
```

- 具体模型名每次请求由 `ChatOptions.ModelId` 覆盖（服务端 `AiService` 已处理，业务无需关心）。
- SDK 构造时用的占位模型（`unused`）**从不真正生效**，仅满足 SDK 形状限制。

### 2.2 文生图：IImageGenerator（官方实验性契约）

```csharp
// Microsoft.Extensions.AI 实验性契约（已确认使用），注入后调用
public interface IImageGenerator
{
    Task<GeneratedImageContent> GenerateImagesAsync(string prompt,
        ImageGenerationOptions? options = null, CancellationToken ct = default);
}
```

> `Core.Infrastructure.AI.Bailian.BailianImageGenerator` 为百炼任务式实现（DashScope 无 OpenAI images 同步端点，需自研适配轮询），已注册为 `IImageGenerator` 作用域实现。

### 2.3 数据模型（业务侧 DTO，Domain.Dtos.Ai）

| DTO | 用途 | 关键字段 |
| :-- | :-- | :-- |
| `AiChatRequestDto` | 对话请求 | `Model`（缺省用服务端默认）、`Messages`（历史列表） |
| `AiChatMessageDto` | 单条消息 | `Role`（system/user/assistant，缺省 user）、`Content` |
| `AiChatResponseDto` | 对话响应（非流式） | `Content`、`Reasoning`（思考过程，可空）、`Model` |
| `AiChatStreamEventDto` | 流式事件（SSE） | `Type`（reasoning/content/done/error）、`Delta`、`Model`、`ElapsedMs` |
| `AiImageRequestDto` | 文生图请求 | `Prompt`（必填）、`Size`（可选） |
| `AiImageResponseDto` | 文生图响应 | `Urls`（站内转存地址列表） |

## 3. 使用方式

### 3.1 依赖注入

- 注册入口：`AddAiModule`（`Web/Hosting/Composition/Infrastructure/AiExtensions.cs`）。
- 业务层直接注入 `IChatClient` / `IImageGenerator` 或 `IAiService`：

```csharp
public class MyService(IAiService aiService)
{
    // 统一走 AiService，参数校验与 DTO 映射已封好
    var response = await aiService.ChatAsync(new AiChatRequestDto
    {
        Messages = [new() { Role = "user", Content = "你好" }]
    }, ct);
}
```

### 3.2 对话调用（非流式 / 流式）

非流式（完整结果再处理，如数据分析、总结）：

```csharp
var response = await aiService.ChatAsync(new AiChatRequestDto
{
    Model = "qwen3.8-max", // 可选，缺省取 ChatSettings.DefaultModel
    Messages =
    [
        new() { Role = "system", Content = "你是一个助手。" },
        new() { Role = "user", Content = "你好，请自我介绍。" }
    ]
}, ct);
Console.WriteLine(response.Content);
```

流式（实时反馈，如聊天机器人；事件含思考增量）：

```csharp
await foreach (var evt in aiService.ChatStreamAsync(new AiChatRequestDto
{
    Messages = [new() { Role = "user", Content = "写一篇关于 AI 的长文。" }]
}, ct))
{
    if (evt.Type == "content")
    {
        // evt.Delta 为正文增量
        await SendToClientAsync(evt.Delta);
    }
}
```

### 3.3 模型选择（动态配置）

`AiConfig`（Config 表 `Type='Ai'`）管理三组模型 + 白名单严格校验：

| 配置 | 默认模型（缺省值） | 说明 |
| :-- | :-- | :-- |
| `ChatSettings` | `qwen3.8-flash` | 文本对话 |
| `VisionSettings` | `qwen-vl-max` | 视觉理解（图片/视频/OCR） |
| `ImageSettings` | `qwen-image-2.1-pro` | 文生图 |
| `StrictModelCheck` | `false` | true 时请求级 model 不在白名单直接 400 |

- 优先级：请求级 `Model` > 组内 `DefaultModel`。
- 在后台「系统设置 → AI 设置」调整，保存后立即生效（`IConfigService` 热生效）。

## 4. 扩展指南（新增 Provider / 改端点）

### 4.1 切换或新增 OpenAI 兼容 Provider（最常见）

改 `appsettings.json` 的 `Aliyun:Bailian`（或 `Bailian`）段即可，业务代码零改动：

```json
{
  "Bailian": {
    "BaseUrl": "https://dashscope.aliyuncs.com",  // 指向兼容服务的根地址
    "ApiKey": "sk-xxxxx"
  }
}
```

> `AiExtensions` 会自动拼 `compatible-mode/v1` 端点；若 BaseUrl 已含 compatible-mode 则原样使用。自建网关/代理换成内部地址即可。

### 4.2 接入非 OpenAI 兼容的对话供应商（业务层无感）

仅需在 `AddAiModule` 中为 `IChatClient` 换一个适配器（如官方 CommunityToolkit 或自研适配），其余（`AiService`、DTO、前端）零改动。

### 4.3 接入新文生图供应商

实现 `IImageGenerator`（参考 `BailianImageGenerator` 的任务式轮询），替换 DI 注册。

## 5. 目录结构

```text
server/src/Core/Infrastructure/AI/
└── Bailian/
    ├── BailianOptions.cs          # BaseUrl / ApiKey 配置（appsettings Bailian 段）
    └── BailianImageGenerator.cs   # 文生图任务式实现

server/src/Services/Modules/Ai/AiService.cs          # IAiService 实现（校验 + DTO 映射）
server/src/Web/Hosting/Composition/Infrastructure/AiExtensions.cs  # 注册入口 AddAiModule
```

## 6. 关键点

- **优雅降级**：ApiKey 未配置时业务层直接抛可读 400（`S-6`），避免底层 SDK 抛 500。
- **文生图转存**：供应商临时地址会转存到站内存储，避免 URL 过期后历史图片失效。
- **视觉模型**：走 Chat Completions 多模态（归入 `VisionSettings`），与纯文本聊天分开配置。
