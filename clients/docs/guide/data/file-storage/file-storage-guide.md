---
title: 文件存储模块开发与使用文档
order: 2
lastUpdated: true
---

# 文件存储模块开发与使用文档

## 1. 概述

本项目已完成文件存储层的重构，移除了对物理路径的直接依赖（`FileHelper`），采用了统一的抽象接口 `IFileStorage` 来管理文件操作。这使得系统能够无缝切换本地存储和云存储（如阿里云 OSS），并符合云原生应用的设计原则。

### 核心组件

*   **IFileStorage**: 文件存储核心接口，定义了 `SaveAsync`（上传）、`GetAsync`（下载流）、`DeleteAsync`（删除）三个原子操作。
*   **IFileUrlProvider**: URL 生成接口，负责将存储层的对象键（ObjectKey）转换为前端可访问的 HTTP URL。
*   **FileUtils**: 纯逻辑工具类，用于文件后缀判断、大小格式化等不涉及 IO 的操作。
*   **LocalFileStorage**: `IFileStorage` 的本地实现，文件存储在 `wwwroot` 下。
*   **AliyunOssFileStorage**: `IFileStorage` 的阿里云 OSS 实现。

---

## 2. 配置说明

在 `appsettings.json` 中配置 `FileServer` 节点来决定使用哪种存储方式。

### 2.1 本地存储 (Localhost)

适用于开发环境或单机部署。

```json
{
  "FileServer": "localhost"
}
```

*   文件默认存储在 Web 项目的 `wwwroot` 目录下。
*   系统启动时会自动注入 `LocalFileStorage`，并将 `wwwroot` 作为根目录。

### 2.2 阿里云 OSS (Aliyun-OSS)

适用于生产环境。

```json
{
  "FileServer": "aliyun-oss",
  "Oss": {
    "Endpoint": "oss-cn-hangzhou.aliyuncs.com",
    "Bucket": "your-bucket-name",
    "AccessKeyId": "your-access-key-id",
    "AccessKeySecret": "your-access-key-secret",
    "PublicDomain": "https://cdn.yourdomain.com" // 可选，配置 CDN 域名
  }
}
```

---

## 3. 开发指南

### 3.1 依赖注入

在 Controller 或 Service 中，通过构造函数注入 `IFileStorage` 和 `IFileUrlProvider`。

```csharp
public class MyService
{
    private readonly IFileStorage _storage;
    private readonly IFileUrlProvider _urlProvider;

    public MyService(IFileStorage storage, IFileUrlProvider urlProvider)
    {
        _storage = storage;
        _urlProvider = urlProvider;
    }
}
```

### 3.2 文件上传 (SaveAsync)

不要再拼接物理路径（如 `Path.Combine(env.WebRootPath, ...)`），而是构建一个相对的 **对象键 (ObjectKey)**。

```csharp
// 1. 生成对象键 (建议使用日期分层)
string fileExt = FileUtils.GetFileExt(file.FileName);
string objectKey = $"upload/{DateTime.Now:yyyyMM}/{Guid.NewGuid()}.{fileExt}";

// 2. 获取文件流
using var stream = file.OpenReadStream();

// 3. 保存 (无需关心是保存到本地磁盘还是云端)
await _storage.SaveAsync(stream, objectKey, file.ContentType);

// 4. 获取访问 URL (存入数据库的是 objectKey，返回给前端的是 URL)
string url = _urlProvider.GetUrl(objectKey);
```

### 3.3 读取文件流 (GetAsync)

如果业务需要读取文件内容（如读取证书、处理图片），请使用 `GetAsync`。

```csharp
// 获取文件流 (可能来自本地磁盘，也可能来自 OSS 网络流)
using var stream = await _storage.GetAsync(objectKey);

if (stream != null)
{
    // 处理流...
}
```

### 3.4 生成访问链接

*   **存库**：数据库中只存储 `objectKey` (如 `upload/2023/1.jpg`)。
*   **出库**：通过 `IFileUrlProvider` 转换为完整 URL。

```csharp
var dto = new FileDto
{
    Url = _urlProvider.GetUrl(entity.FilePath) // 自动处理 CDN 前缀或本地 host
};
```

---

## 4. 常见问题与迁移

### Q1: 原来的 `FileHelper.GetRootPath` 还能用吗？
**不能**。该方法已被移除。任何尝试获取物理绝对路径的操作在云存储模式下都会失败。请改用流式处理 (`GetAsync`)。

### Q2: 微信支付证书怎么处理？
微信支付证书通常需要物理路径或文件流。
*   **推荐**：使用流式加载证书（`X509Certificate2` 支持 byte[] 构造）。
*   **做法**：调用 `_storage.GetAsync(certKey)` 获取流，转换为 `byte[]` 后传给微信 SDK。

### Q3: 如何进行图片处理（缩略图/水印）？
1.  从 `IFileStorage` 获取原图流。
2.  在内存中处理图片（使用 `ImageHelper` / `SkiaSharp`）。
3.  将处理后的流再次 `SaveAsync` 到存储层。

### Q4: 本地开发和生产环境如何切换？
只需修改 `appsettings.json` 中的 `FileServer` 配置，代码无需任何改动。

---

## 5. 最佳实践

1.  **忘记 C 盘/D 盘**：编写代码时，假设文件系统是只读的，或者是远端的。
2.  **流式优先**：尽可能使用 Stream 进行数据传递，避免将大文件全部加载到内存。
3.  **配置注入**：`LocalFileStorage` 的根路径通过构造函数注入，避免在底层类中直接依赖 `IWebHostEnvironment`。
