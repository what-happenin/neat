---
title: 通用 AI 接口开发指南
order: 2
lastUpdated: true
---

# 通用 AI 接口开发指南

## 1. 简介

本模块提供了一套通用的 AI 模型调用接口 (`IChatClient`)，旨在屏蔽底层模型供应商（如阿里云百炼、OpenAI、Azure 等）的差异，使业务层专注于 Prompt 构建和结果处理。

目前已实现的 Provider：

- **BailianClient**: 适配阿里云百炼平台（支持 Qwen 系列模型）。

## 2. 核心接口

所有 AI 交互均通过 `Common.Infrastructure.AI.Abstractions.Chat` 命名空间下的接口进行。

### 2.1 IChatClient

```csharp
public interface IChatClient
{
    // 非流式调用（等待完整响应）
    Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken ct = default);

    // 流式调用（逐字返回）
    IAsyncEnumerable<string> ChatStreamAsync(ChatRequest request, CancellationToken ct = default);
}
```

### 2.2 数据模型

- **ChatRequest**: 请求参数
    - `Model`: 模型名称（如 "qwen-max", "gpt-4"）
    - `Messages`: 消息列表（Role: system/user/assistant）
    - `Stream`: 是否流式（主要用于透传标识，具体行为由调用的方法决定）
    - `Options`: 扩展参数

- **ChatResponse**: 响应结果
    - `Choices`: 生成结果列表（通常取第一个）
    - `Id`: 请求 ID

## 3. 使用方式

### 3.1 依赖注入

在 `AiExtensions.cs` 中已注册了服务映射。直接在 Service 中注入 `IChatClient` 即可。

```csharp
public class MyService
{
    private readonly IChatClient _chatClient;

    public MyService(IChatClient chatClient)
    {
        _chatClient = chatClient;
    }
}
```

### 3.2 非流式调用示例

适用于需要完整结果后再处理的场景（如数据分析、总结）。

```csharp
var request = new ChatRequest
{
    Model = "qwen-max", // 指定模型
    Messages = new List<ChatMessage>
    {
        new() { Role = "system", Content = "你是一个助手。" },
        new() { Role = "user", Content = "你好，请自我介绍。" }
    }
};

var response = await _chatClient.ChatAsync(request);
var content = response.Choices?.FirstOrDefault()?.Message?.Content;
Console.WriteLine(content);
```

### 3.3 流式调用示例

适用于需要实时反馈的场景（如聊天机器人、长文本生成）。

```csharp
var request = new ChatRequest
{
    Model = "qwen-max",
    Messages = new List<ChatMessage>
    {
        new() { Role = "user", Content = "写一篇关于 AI 的长文。" }
    }
};

await foreach (var chunk in _chatClient.ChatStreamAsync(request))
{
    // chunk 为模型返回的文本片段
    await _realtimeService.SendToClientAsync(chunk);
}
```

## 4. 扩展指南

如果需要接入新的 AI 平台（如 DeepSeek）：

1. 在 `Common.Infrastructure.AI` 下创建新目录（如 `DeepSeek`）。
2. 创建 `DeepSeekClient` 类，实现 `IChatClient` 接口。
3. 实现 `ChatAsync` 和 `ChatStreamAsync` 方法，完成 DTO 转换。
4. 在 `AiExtensions.cs` 中根据配置注册对应的实现类。

## 5. 目录结构

```
Common/Infrastructure/AI/
├── Abstractions/
│   └── Chat/           # 通用聊天接口定义 (IChatClient, DTOs)
└── Bailian/            # 阿里云百炼实现 (BailianClient)
```
