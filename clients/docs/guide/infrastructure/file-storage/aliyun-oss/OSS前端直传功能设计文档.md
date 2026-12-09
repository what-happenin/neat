---
title: OSS 前端直传功能设计文档
order: 3
lastUpdated: true
---

# OSS 前端直传功能设计文档

## 1. 背景与目标

随着业务发展，大文件（如高清图片、PDF、Excel）上传需求增加。传统的“后端中转上传”（Proxy Upload）模式存在以下瓶颈：

- **带宽消耗**：文件流经服务器，占用服务器上行带宽，易成为并发瓶颈。
- **性能损耗**：大文件占用服务器内存和 CPU 资源。
- **用户体验**：上传速度受限于服务器带宽，而非用户本地网络与 OSS 之间的链路。

本设计旨在引入 **阿里云 OSS 前端直传（Client Direct Upload）** 方案，允许前端直接将文件上传至 OSS，后端仅负责权限分发与元数据管理。

## 2. 总体架构

### 2.1 核心流程 (签名直传 + 回调通知)

采用 **服务端签名直传 (Server-side Signature)** 模式。前端请求后端获取上传策略（Policy）和签名（Signature），利用这些凭证直接上传文件到 OSS。上传成功后，通知后端进行数据归档（登记到 `FileAsset` 表）。

```mermaid
sequenceDiagram
    participant User as 用户/前端
    participant Server as 业务服务器 (API)
    participant OSS as 阿里云 OSS
    participant DB as 数据库

    User->>Server: 1. 请求上传凭证 (文件名/类型)
    Server->>Server: 校验权限
    Server->>Server: 生成 OSS Policy & Signature
    Server-->>User: 返回凭证 (Host, Policy, AccessKeyId, Signature, Dir, ObjectKey)

    User->>OSS: 2. Form表单直传文件 (携带凭证)
    OSS-->>User: 200/204 OK (上传成功)

    User->>Server: 3. 上传完成回调 (携带 ObjectKey, 文件信息)
    Server->>OSS: (可选) HeadObject 校验文件存在性
    Server->>DB: 4. 登记文件资产 (FileAsset)
    Server-->>User: 返回文件详情 (FileDto)
```

### 2.2 适用场景

- **大文件上传**：高清图片、PDF、Excel 等大体积素材（通常 > 10MB）。
- **通用上传**：作为现有 `/api/admin/system/uploads` 代理上传的补充通道，逐步分流大文件。
- **并存关系**：直传与代理上传两套接口并存，由存储介质开关决定直传是否可用（见 §5）。

---

## 3. 接口设计 (API Contract)

### 3.1 获取上传签名 (Pre-sign)

前端在上传前调用此接口获取 OSS 上传所需的参数。

- **Endpoint**: `GET /api/admin/system/uploads/oss/policy`
- **Request**:
    - `fileName` (string, 必须): 原始文件名（用于生成后缀）。
    - `dirType` (string, 可选): 目录类型（默认 `upload`，如 `upload`, `avatar`, `document`），用于区分存储路径。
- **Response**:

  ```json
  {
    "accessid": "LTAI5t7...", // OSS AccessKeyId
    "host": "https://bucket.oss-cn-xxx.aliyuncs.com", // 上传域名
    "policy": "eyJleH...", // Base64 编码的 Policy
    "signature": "QaP1...", // 签名
    "dir": "upload/202405/01/", // 上传目录前缀
    "expire": 1714567890, // 过期时间戳
    "objectKey": "upload/202405/01/uuid.xlsx", // 预生成的完整文件路径 (Key)
    "success_action_status": "204" // 上传成功后 OSS 返回的状态码
  }
  ```

### 3.2 上传完成回调 (Complete Callback)

前端确认 OSS 上传成功后，调用此接口将文件元数据写入业务数据库。

- **Endpoint**: `POST /api/admin/system/uploads/oss/callback`
- **Request**:

  ```json
  {
    "objectKey": "upload/202405/01/uuid.xlsx", // 第一步获取的 Key
    "originalName": "数据报表.xlsx",
    "fileSize": 102400,
    "contentType": "application/vnd.openxmlformats...",
    "sha256": "..." // (可选) 前端计算的 Hash，用于防抖
  }
  ```

- **Response**: 返回与原 `UploadController.UpLoadFile` 一致的 `FileDto` 结构。

---

## 4. 详细设计与实现建议

### 4.1 后端实现 (C#)

#### A. AliyunOssFileStorage 的 Post Policy 生成

`AliyunOssFileStorage` 已基于 `Aliyun.OSS.SDK` 的 `GeneratePostPolicy` 方法实现签名生成（`GeneratePostPolicy(string dir, string fileName, long expireSeconds = 300)`）。

**关键逻辑**:

1. **Policy 约束**:
   - `expiration`: 默认 300 秒（5 分钟）短时效。
   - `content-length-range`: 限制 1B - 1GB。
   - `key`: 以指定前缀（`dir`）开头（`MatchMode.StartWith`），防止用户随意覆盖其他文件。
   - `success_action_status`: 受 SDK 限制，暂**未**写入 Policy 约束（`AddConditionItem` 会强制给常量字段加 `$`，触发 `InvalidPolicyDocument`）；改在返回凭证与前端 FormData 中固定传 `204`，返回字典亦含 `success_action_status`。
2. **路径规范**:
   - 目录为 `{dirType}/{yyyyMM}/{dd}/`，文件名沿用 `FileService` 规则 `{guid}.{ext}`。
   - 与现有 `LocalFileStorage` 逻辑一致，确保数据库仅存相对路径。

#### B. 上传接口归属

直传接口已落在现有 `UploadController` 中（`#region OSS Direct Upload`），新增 `GetPolicy` / `Callback` 两个 Action，复用 `IFileAssetService`，未新建独立 Controller。

#### C. 接口抽象 (避免 OSS 强耦合)

为了兼容未来可能接入的 COS/S3，已在 `IFileStorage` 接口中声明 `GeneratePostPolicy` 方法，由各实现自行落地：`LocalFileStorage` 直接抛出 `NotSupportedException`，仅 `AliyunOssFileStorage` 实现该逻辑。

### 4.2 前端实现 (Vue 3 + Element Plus)

#### A. 封装通用上传组件 `OssUpload`

**当前状态**：直传前端适配器尚未落地。现网通用上传仍是 `clients/admin/src/components/upload/FileUpload.vue`（默认 `action: /api/admin/system/uploads` 的代理上传）。

若启用直传，建议不改动该组件业务逻辑，而是另封装一个支持直传的 Upload 适配器。（原设计参考的 `StepUpload.vue` 已随 Smart Refine 模块一并移除，不再存在。）

**核心逻辑**:

1. **拦截上传 (`before-upload` 或 `http-request`)**:
   - 阻止默认的 Axios POST。
   - 调用 `Pre-sign API` 获取签名。
2. **构造 FormData**:
   - 字段顺序很重要！OSS 要求 `key`, `policy`, `OSSAccessKeyId`, `success_action_status`, `signature` 等必须在 `file` 字段之前。
   - `key`: 使用接口返回的 `objectKey`。
   - `file`: 原始文件对象。
3. **执行上传**:
   - 使用原生 `XMLHttpRequest` 或 `fetch` POST 到 `host`。
4. **回调业务**:
   - 上传成功（状态码 200/204）后，调用 `Complete API`。
   - 触发组件的 `on-success` 事件，传递最终的 FileDto。

### 4.3 数据一致性与安全

1. **并发防抖**:
   - `Complete API` 内部应调用 `IFileAssetService.AddOrGetAsync`。
   - 利用 `(OwnerUserId + Path)` 或 `(OwnerUserId + Sha256)` 进行去重。如果前端未计算 Sha256，则主要依赖 Path 去重。

2. **脏数据处理**:
   - 存在“前端获取签名但未上传”或“上传成功但未回调”的情况。
   - **对策**: 这些是 OSS 上的孤儿文件，不影响业务系统逻辑。可配置 OSS 生命周期规则（Lifecycle），定期清理 `temp/` 目录或未被引用的旧文件（需配合额外的标记机制，暂不建议过度设计，目前定期清理 OSS 即可）。

3. **权限控制**:
   - 签名与回调接口均加 `[Authorize]` + `[PermissionAuthorize(Permissions.System.FileAsset.View)]`，并接入对应限流策略（`UploadPolicy` / `ExternalCallbackPolicy`）。
   - 回调登记链路做扩展名白名单 + 双扩展名归一 + 路径穿越校验（直传只有登记这一道防线，必须在此收口）。
   - 限制 `dir` 前缀，隔离不同用户的上传空间（可选，视业务需求而定）。

---

## 5. 迁移与兼容性

- **平滑过渡**: 系统同时支持 `Proxy Upload`（旧接口 `/api/admin/system/uploads`）和 `Direct Upload`（`/oss/policy` + `/oss/callback`）。
- **存储介质开关**: 由 `appsettings.json` 的 `FileServer` 决定，取值为 `aliyun-oss`（阿里云 OSS，支持直传）或 `localhost`（本地磁盘 `wwwroot/upload`）。该值在启动时读取，后台不支持切换。
    - `FileServer=aliyun-oss` 且 `Aliyun:Oss` 参数完整时，`IFileStorage` 解析为 `AliyunOssFileStorage`，直传接口可用。
    - `FileServer=localhost` 时解析为 `LocalFileStorage`，直传接口返回“不支持直传”提示，前端应回退到代理上传。
    - OSS 参数（Endpoint/Bucket/AccessKey）缺失时自动降级为本地存储并告警，不会阻断启动（详见 `StorageExtensions`）。
- **开发环境**: 本地开发如果没有 OSS，使用 `localhost` 模式即可，代码层通过 `IFileStorage` 接口隔离，不受影响。

## 6. 实现状态与剩余工作

- [x] **后端**: `IFileStorage` 接口新增 `GeneratePostPolicy` 方法定义。
- [x] **后端**: `AliyunOssFileStorage` 实现签名生成逻辑（`LocalFileStorage` 抛 `NotSupportedException`）。
- [x] **后端**: 实现 `GET /api/admin/system/uploads/oss/policy` 与 `POST /api/admin/system/uploads/oss/callback`。
- [ ] **前端**: 封装直传适配器（`OssUpload` 组件或 `useOssUpload` Hook）；现网仍走 `FileUpload.vue` 代理上传。
- [ ] **联调**: 在真实业务模块验证大文件直传流程（Smart Refine 模块已移除，需另选验证场景）。
