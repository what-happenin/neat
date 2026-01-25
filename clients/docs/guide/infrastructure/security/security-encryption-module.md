---
title: 安全加密模块开发文档
order: 1
lastUpdated: true
---

# 安全加密模块开发文档

## 1. 概述

为了提高代码的可测试性、可维护性以及安全性，本项目已全面移除过时的静态安全帮助类（如 `MD5Helper`, `SHA256WithRSA`, `AEADAES256GCM` 等）。所有安全相关的操作（哈希、加密、签名）现在均通过 **依赖注入 (Dependency Injection)** 的方式使用统一的基础设施服务接口。

## 2. 核心服务接口

我们在 `Common.Infrastructure.Security` 命名空间下提供了以下核心接口：

### 2.1 哈希服务 (`IMd5HashingService`)

用于生成 MD5 哈希值（如密码加密、缓存 Key 生成等）。

*   **接口定义**: `Common.Infrastructure.Security.Hash.IMd5HashingService`
*   **常用方法**:
    *   `string Hash32(string input)`: 生成 32 位 MD5 哈希字符串。

### 2.2 加密服务 (`IEncryptionService`)

用于数据的对称/非对称加密和解密（如微信支付证书解密）。

*   **接口定义**: `Common.Infrastructure.Security.Crypto.IEncryptionService`
*   **常用方法**:
    *   `string Decrypt(string nonce, string ciphertext, string associatedData, string key)`: AEAD_AES_256_GCM 解密（常用于微信支付）。

### 2.3 签名服务 (`ISignatureService`)

用于生成和验证数字签名（如支付宝支付签名验证）。

*   **接口定义**: `Common.Infrastructure.Security.Crypto.ISignatureService`
*   **常用方法**:
    *   `string Sign(string data, string privateKey)`: 使用私钥生成签名。
    *   `bool Verify(string data, string sign, string publicKey)`: 使用公钥验证签名。

## 3. 使用指南

### 3.1 基本原则

1.  **禁止使用静态帮助类**: 不要再创建或使用 `MD5Helper` 等静态类。
2.  **使用依赖注入**: 在 Service 或 Controller 的构造函数中注入所需的接口。
3.  **接口优先**: 始终面向接口编程，不要直接依赖具体的实现类（如 `Sha256WithRsaSignatureService`）。

### 3.2 代码示例

#### 场景一：生成 MD5 缓存 Key (在 Controller 中)

```csharp
using Common.Infrastructure.Security.Hash; // 引用命名空间

public class VerifyCodeController : ControllerBase
{
    private readonly IMd5HashingService _md5HashingService; // 定义字段

    // 构造函数注入
    public VerifyCodeController(IMd5HashingService md5HashingService)
    {
        _md5HashingService = md5HashingService;
    }

    public void SomeMethod()
    {
        // 使用服务
        string cacheKey = _md5HashingService.Hash32("some-data");
    }
}
```

#### 场景二：支付宝签名验证 (在 Service 中)

```csharp
using Common.Infrastructure.Security.Crypto; // 引用命名空间

public class AlipayNotifyService : IAlipayNotifyService
{
    private readonly ISignatureService _signatureService; // 定义字段

    // 构造函数注入
    public AlipayNotifyService(ISignatureService signatureService)
    {
        _signatureService = signatureService;
    }

    public void VerifyCallback(Dictionary<string, string> params)
    {
        // ... 获取 content, sign, publicKey ...

        // 使用服务验证签名
        bool isValid = _signatureService.Verify(content, sign, publicKey);

        if (!isValid)
        {
            throw new Exception("签名验证失败");
        }
    }
}
```

## 4. 常见问题 (FAQ)

**Q: 为什么找不到 `MD5Helper` 了？**
A: 该类已被移除。请在构造函数中注入 `IMd5HashingService` 并使用其 `Hash32` 方法替代。

**Q: 微信支付解密现在怎么做？**
A: 注入 `IEncryptionService`，使用 `Decrypt` 方法。无需再关心底层的 `AEAD_AES_256_GCM` 实现细节。

**Q: 新增了加密算法怎么办？**
A: 请在 `Common.Infrastructure.Security` 下扩展相应的接口实现，并在 DI 容器中注册，尽量避免修改现有代码。

## 5. 维护与贡献

*   所有安全相关的实现代码位于 `server/Common/Infrastructure/Security/` 目录下。
*   修改安全逻辑时，请务必运行相关单元测试，确保不破坏现有功能。
