---
title: 技术设施层构建与分层方案
order: 999
lastUpdated: true
---

# 技术设施层构建与分层方案

## 背景与目标

- 现有 `Common/Helpers` 下包含大量通用工具与部分带外部依赖、具状态的“设施型”能力（如文件存储、加密、第三方集成）。
- 已将邮件与短信能力沉降到 `Common/Infrastructure/Email` 与 `Common/Infrastructure/Sms`，形成面向接口、可替换的供应商实现。
- 目标是明确“纯工具类”与“设施服务”边界，提出迁移与组织建议，便于 5–10 人团队在多个项目中复用、替换与测试。

## 分层原则

- 工具类（Helpers）：
    - 纯函数、无外部资源依赖、无生命周期管理、可直接调用。
    - 面向开发便利，不强制通过 DI，调用成本低。
- 设施服务（Infrastructure）：
    - 依赖外部资源或需要策略/供应商选择、生命周期管理、可测试性要求高。
    - 面向系统能力抽象，必须通过接口 + DI 管理，支持替换与扩展。

## 迁移建议（Helpers → Infrastructure）

- 安全加密相关（面向系统安全策略，统一封装）
    - `Server/Common/Helpers/SHA256WithRSA.cs`：
        - 当前提供字符串签名与验签（`Sign`/`Verify`），以及基于现有 `RSA` 对象的重载（`Sign`/`Verify`）。参考 `Server/Common/Helpers/SHA256WithRSA.cs:14-31`、`Server/Common/Helpers/SHA256WithRSA.cs:36-58`、`Server/Common/Helpers/SHA256WithRSA.cs:63-76`、`Server/Common/Helpers/SHA256WithRSA.cs:81-99`。
        - 建议迁移到 `Common/Infrastructure/Security/Crypto`，并通过接口（如 `ISignatureService`）统一暴露，便于将来替换算法或密钥来源（如 HSM、KMS）。
    - `Server/Common/Helpers/MD5Helper.cs`：
        - 提供 16/32/64 位 MD5 与 `Compute` 方法，参考 `Server/Common/Helpers/MD5Helper.cs:16-26`、`Server/Common/Helpers/MD5Helper.cs:33-56`、`Server/Common/Helpers/MD5Helper.cs:63-74`、`Server/Common/Helpers/MD5Helper.cs:79-88`。
        - MD5 不适合安全场景（仅适合校验），建议迁移到 `Common/Infrastructure/Security/Hashing` 并标注用途（“非安全散列，仅校验”），安全散列统一通过 `Crypto` 模块提供。
    - `Server/Common/Helpers/AEADAES256GCM.cs`（如存在 AEAD/GCM 实现）：
        - 属于强安全算法，建议与 RSA/Hash 一并迁入 `Security/Crypto`，接口化管理。

- 文件读写与存储（面向资源管理与可替换能力）
    - `Server/Common/Helpers/FileHelper.cs`：
        - 当前同时承担“路径解析 + 原始 IO + 上传/合并/删除”等角色，且混用静态状态（`Initialize` 设置 `_contentPath`）与实例构造，参考：
            - `GetWebPath` 使用站点路径常量：`Server/Common/Helpers/FileHelper.cs:52-55`
            - 原始 IO：`SaveFile`、`GetBinaryFile`、`ConvertStreamToByteBuffer` 等，参考 `Server/Common/Helpers/FileHelper.cs:119-138`、`Server/Common/Helpers/FileHelper.cs:62-85`、`Server/Common/Helpers/FileHelper.cs:92-112`
            - 上传/分片合并与删除：`DeleteUpFile`/`MergeChunks`，参考 `Server/Common/Helpers/FileHelper.cs:167-188`、`Server/Common/Helpers/FileHelper.cs:398-414`
        - 建议拆分与迁移：
            - 路径解析：抽取为 `Common/Infrastructure/Urls/PathKeyHelper` 或 `FileUrlProvider` 的能力（已有 `FileUrlProvider`），避免业务直接拼路径。
            - 存储操作：统一走 `Common/Infrastructure/Storage/IFileStorage`（已有 `LocalFileStorage` 与 OSS 实现），将上传/删除/合并等操作转为存储接口方法，不再直接使用 `FileHelper` 进行 IO。
            - 纯粹工具（如 `GetFileExt`/`ByteConvertStorage`）保留在 Helpers，并逐步废弃 `GetWebPath` 这类与宿主路径强绑定的方法。
        - 过渡策略：保留 `FileHelper` 作为薄适配层，内部委派到 `IFileStorage`，对旧代码提供兼容；新代码禁止直接进行文件系统 IO。

- 第三方平台集成（供应商适配）
    - `Server/Common/Helpers/WeChatHelper.cs`：
        - 建议迁移到 `Common/Infrastructure/External/WeChat`（或 `Integrations/WeChat`），抽象接口并实现具体 SDK/HTTP 适配，遵循与 Email/SMS 一致的模式。

- 内存缓存（与系统缓存策略一致化）
    - `Server/Common/Helpers/MemoryHelper.cs`：
        - 建议背后统一对接 `Common/Infrastructure/Cache/ICacheService`，并通过 `IDistributedCache`（或 MemoryCache）实现，支持替换与集中治理 TTL/命名空间；现有直接调用场景可通过轻量适配层过渡。

## 保留为工具类（继续在 Helpers 使用）

- 纯字符串/数据处理：
    - `HtmlHelper.cs`、`JsonHelper.cs`、`UtilConvert.cs`、`UtilHelper.cs`、`TreeHelper.cs`、`PaginationList.cs`
- 轻量图像/验证码生成（不依赖外部资源）：
    - `ImageHelper.cs`（若仅本地处理）、`QRCodeHelper.cs`、`VerifyCodeHelper.cs`
    - 如后续需要使用 GPU/外部服务或引入重型依赖，再沉降到 `Infrastructure/IO/Services`。
- 请求与响应：
    - `ResponseMessage.cs`、`ResponseException.cs` 可保留在 Common 层（或单独 `Common/Abstractions`），用于统一errors输出。
- 常量与配置键：
    - `AppKeys.cs` 保持在 Common 层，或迁至 `Common/Constants`。

## 安全建议与调整

- 统一安全入口：
    - 在 `Common/Infrastructure/Security` 下建立 `Crypto`（签名/散列/对称加密）、`Encrypt`（接口定义已存在）两个维度，面向接口暴露。
- 算法治理：
    - MD5 标注“非安全散列”，禁止用于密码/令牌；密码散列使用 `ASP.NET Core Identity` 提供的 `PasswordHasher` 或 `PBKDF2/Argon2`。
    - RSA/AEAD 配置与密钥来源通过配置或安全服务注入，避免硬编码与日志泄露。
- 日志与异常：
    - 对外部服务errors统一包装上下文但避免泄露敏感信息（参考 Email/SMS 的异常包装）。

## 采用路径与兼容策略

- 分阶段迁移：
    - 第一步：为 `FileHelper`、`MemoryHelper` 增加“适配委派”到基础设施接口的实现，不破坏旧代码。
    - 第二步：在新功能中强制通过接口使用（`IFileStorage`、`ICacheService`、`ISignatureService` 等）。
    - 第三步：对旧入口标注 `[Obsolete]`，在两到三个迭代后移除。
- 测试与注入：
    - 为基础设施服务提供独立单元测试与集成测试；在 `Program.cs` 通过扩展方法集中注册，遵循 `EmailServiceExtensions`/`SmsServiceExtensions` 的模式。

## 目录与命名建议

- `Common/Infrastructure/Security/Crypto`
    - `ISignatureService`、`IHashService`、`ISymmetricCryptoService`
    - `RsaSignatureService`、`AesGcmCryptoService`、`Md5HashService`（标注仅校验）
- `Common/Infrastructure/Storage`
    - 已有：`IFileStorage`、`LocalFileStorage`、`AliyunOssFileStorage`
    - 增强：上传/分片合并/删除的统一接口
- `Common/Infrastructure/External/WeChat`
    - 抽象接口 + 实现，避免直接在业务层依赖具体 SDK
- `Common/Infrastructure/Cache`
    - 已有：`ICacheService`；实现 Memory/Distributed 两种

## 结论

- 原则上：涉及外部资源、供应商适配、生命周期管理或安全策略的能力，统一沉降到 `Infrastructure`，通过接口 + DI 管理；纯计算型、无依赖的工具保留在 `Helpers`。
- 优先迁移项：`SHA256WithRSA.cs`、`MD5Helper.cs`、`AEADAES256GCM.cs`、`FileHelper.cs`（按“路径解析/IO/存储接口”拆分）、`WeChatHelper.cs`、`MemoryHelper.cs`。
- 保留项：`HtmlHelper.cs`、`JsonHelper.cs`、`TreeHelper.cs`、`Util*`、`QRCodeHelper.cs`、`VerifyCodeHelper.cs`、`Response*`、`AppKeys.cs`。
