---
title: 文件存储层重构与优化方案
order: 1
lastUpdated: true
---

# 文件存储层重构与优化方案

## 1. 现状评估

### 1.1 现有组件分析
*   **Storage 层 (`IFileStorage`)**: 设计良好，符合依赖倒置原则。支持 Local 和 AliyunOSS，实现了存储与业务的解耦。
    *   *优点*: 接口清晰，易于扩展新的存储方式（如 MinIO, AWS S3）。
    *   *不足*: `LocalFileStorage` 路径配置较为硬编码，缺乏灵活性。
*   **Service 层 (`FileService`)**: 承载了核心业务逻辑（上传、裁剪、水印、配置检查）。
    *   *问题*: 存在对旧代码 (`FileHelper`) 的依赖，导致部分功能（如图片裁剪）在 OSS 模式下可能失效（因为它试图直接读取本地物理路径）。
    *   *隐患*: 直接实例化 `HttpClient`，未利用连接池；图片处理逻辑耦合在 Service 中。
*   **URL 层 (`IFileUrlProvider`)**: 负责将存储 Key 转换为可访问 URL。
    *   *评价*: 虽然逻辑简单，但作为独立抽象层非常有必要，是支持 CDN 和不同环境切换的关键。
*   **Helper 层 (`FileHelper`)**: 历史遗留的“大杂烩”类。
    *   *严重问题*: 包含大量直接文件 IO 操作（`SaveFile`, `DeleteFile`），与 `IFileStorage` 职责冲突。且包含静态状态 (`_contentPath`)，不利于测试和云原生部署。

### 1.2 适用性分析 (个人 & 10人团队)
当前架构大体可用，但存在**两套标准**（`IFileStorage` vs `FileHelper`）并存的问题。对于团队开发，这会导致：
1.  **代码风格不统一**: 新人困惑该用哪个保存文件。
2.  **Bug 隐患**: 在本地开发（Local模式）没问题，发布到生产（OSS模式）后，使用了 `FileHelper` 的代码会报错（找不到文件）。

---

## 2. 优化方案设计

### 2.1 核心架构目标
*   **统一入口**: 所有文件 IO **必须** 通过 `IFileStorage`，严禁在业务代码中直接使用 `System.IO` 或 `FileHelper`。
*   **环境无关**: 业务代码（Service/Controller）不应感知文件是存在本地硬盘还是阿里云 OSS。
*   **模块化**: 作为一个独立的 `FileStorageModule`，即插即用。

### 2.2 模块职责划分

| 模块 | 职责 | 优化建议 |
| :--- | :--- | :--- |
| **IFileStorage** | **底层 IO**。只管存(Stream)、取(Stream)、删。不关心 URL，不关心业务校验。 | 保持现状，增加配置灵活性。 |
| **IFileUrlProvider** | **展示逻辑**。只管把 Key 变成 URL。 | 简化逻辑，作为 Storage 的配套设施。 |
| **FileService** | **业务逻辑**。上传校验、图片处理、调用 Storage 落盘。 | **重构重点**。移除对 `FileHelper` 的依赖；使用注入的 `IHttpClientFactory`。 |
| **FileUtils** | **纯工具**。处理文件名、扩展名、MIME转换。 | 替代 `FileHelper`，**移除所有 IO 方法**，只保留纯计算方法。 |

---

## 3. 详细重构步骤

### 3.1 第一步：净化 `FileHelper` (清理遗留)
将 `Server\Common\Helpers\FileHelper.cs` 进行拆分：
1.  **保留**: `GetFileExt`, `GetFileSize` (纯计算逻辑), `GetFileName` 等无状态方法。建议重命名为 `FileUtils` 以示区别。
2.  **废弃/删除**: `SaveFile`, `DeleteFile`, `GetBinaryFile`, `GetWebPath` (涉及物理路径的方法)。
    *   *替代方案*: 凡是用到这些的地方，必须通过注入 `IFileStorage` 来操作。

### 3.2 第二步：修复 `FileService` (业务层)
重点修复 `CropAsync` 方法：
*   **原逻辑**: `FileHelper.GetBinaryFileAsync(fullName)` -> 依赖本地文件系统。
*   **新逻辑**: `_storage.GetAsync(key)` -> 获取流 -> 处理 -> `_storage.SaveAsync(key)`。
*   **优势**: 无论文件在本地还是 OSS，裁剪功能都能正常工作。

同时优化 `RemoteAsync`:
*   使用 `IHttpClientFactory` 或项目已有的 `HttpClientWrapper` 替代 `new HttpClient()`。

### 3.3 第三步：优化 URL 处理
`Common.Infrastructure.Urls` 下的类确实略显冗余。
*   **建议**: 将 `PathKeyHelper` 的逻辑内联到 `FileUrlProvider` 中，或者作为 `FileStorage` 模块的内部 `internal` 工具类，不对外暴露。
*   保持 `IFileUrlProvider` 接口，它对于前端展示至关重要。

### 3.4 第四步：统一注册 (DI)
在 `Extensions` 中提供一个标准的注册方法，方便复用：

```csharp
// 伪代码示例
public static void AddFileStorage(this IServiceCollection services, IConfiguration config)
{
    var provider = config["FileServer"] ?? "Local";

    // 注册 URL 提供者
    services.AddScoped<IFileUrlProvider, FileUrlProvider>();

    // 注册存储实现
    if (provider == "AliyunOss")
    {
        services.AddScoped<IFileStorage, AliyunOssFileStorage>();
    }
    else
    {
        services.AddScoped<IFileStorage, LocalFileStorage>();
    }
}
```

---

## 4. 针对现有代码的具体修改建议

### 4.1 `FileHelper.cs` 清理
建议将该类精简为纯静态工具类，**移除**所有依赖 `_contentPath` 和 `System.IO` 的方法。

```csharp
public static class FileUtils
{
    // 只保留这些纯逻辑方法
    public static string GetFileExt(string fileName) { ... }
    public static string ByteConvertStorage(long size) { ... }
    // 移除 GetWebPath, SaveFile, DeleteFile 等
}
```

### 4.2 `FileService.CropAsync` 重构
```csharp
public async Task<FileDto> CropAsync(string fileUri, ...)
{
    // 1. 解析 key
    string key = PathKeyHelper.ToObjectKey(fileUri);

    // 2. 从存储层获取流 (兼容 Local 和 OSS)
    using var originalStream = await _storage.GetAsync(key);
    if (originalStream == null) throw new Exception("原文件不存在");

    // 3. 转为 byte[] 进行图片处理
    byte[] originalBytes = await originalStream.ToByteArrayAsync(); // 需扩展方法

    // 4. 处理图片 (ImageHelper)
    byte[] croppedBytes = ImageHelper.MakeThumbnail(originalBytes, ...);

    // 5. 保存回存储层
    // ...
}
```

---

## 5. 总结
这套方案的核心价值在于 **"收口"** —— 将所有文件操作收口到 `IFileStorage`。

*   对于**个人开发**：`LocalFileStorage` 依然简单好用，调试方便。
*   对于**团队/生产**：统一的接口保证了代码质量，避免了有人写死路径导致部署失败。切换 OSS 只需要改一行配置。

这套架构（Interface + Provider实现 + Service业务包装）是标准的、可复用的企业级方案，完全可以沉淀到您的通用类库中。
