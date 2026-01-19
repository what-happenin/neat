---
title: OSS 前端直传功能设计文档
---

# OSS 前端直传功能设计文档

## 1. 背景与目标
随着业务发展，大文件（如高清图片、PDF、Excel）上传requirements增加。传统的“后端中转上传”（Proxy Upload）模式存在以下瓶颈：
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
- **智能精炼 (Smart Refine)**：上传 Excel/PDF 源文件（通常 > 10MB）。
- **稿件管理**：上传高清图片/视频素材。
- **通用上传**：逐步替代现有的 `/api/system/uploads` 代理上传。

---

## 3. 接口设计 (API Contract)

### 3.1 获取上传签名 (Pre-sign)
前端在上传前调用此接口获取 OSS 上传所需的参数。

- **Endpoint**: `GET /api/system/uploads/oss/policy`
- **Request**:
  - `fileName` (string, 必须): 原始文件名（用于生成后缀）。
  - `dirType` (string, 可选): 目录类型（如 `avatar`, `document`, `smart-refine`），用于区分存储路径。
- **Response**:
  ```json
  {
    "accessid": "LTAI5t7...",        // OSS AccessKeyId
    "host": "https://bucket.oss-cn-xxx.aliyuncs.com", // 上传域名
    "policy": "eyJleH...",           // Base64 编码的 Policy
    "signature": "QaP1...",          // 签名
    "dir": "upload/202405/01/",      // 上传目录前缀
    "expire": 1714567890,            // 过期时间戳
    "objectKey": "upload/202405/01/uuid.xlsx" // 预生成的完整文件路径 (Key)
  }
  ```

### 3.2 上传完成回调 (Complete Callback)
前端确认 OSS 上传成功后，调用此接口将文件元数据写入业务数据库。

- **Endpoint**: `POST /api/system/uploads/oss/callback`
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

#### A. 扩展 AliyunOssFileStorage
需要在 `AliyunOssFileStorage.cs` 中增加生成 Post Policy 的能力。
*利用 Aliyun.OSS.SDK 的 `GeneratePostPolicy` 方法。*

**关键逻辑**:
1. **Policy 约束**:
   - `expiration`: 设置短时效（如 5分钟）。
   - `content-length-range`: 限制文件大小（如 1B - 1GB）。
   - `key`: 必须以指定前缀（`dir`）开头，防止用户随意覆盖其他文件。
   - `success_action_status`: 强制设置为 `204`，避免前端混淆成功判断 (e.g., `["eq", "$success_action_status", "204"]`)。
2. **路径规范**:
   - 沿用 `FileService` 的命名规则：`{prefix}/{yyyyMM}/{dd}/{guid}.{ext}`。
   - 保持与现有 `LocalFileStorage` 逻辑一致，确保数据库仅存相对路径。

#### B. 新增 UploadOssController 或 扩展 UploadController
建议在 `UploadController` 中新增 Action，复用 `IFileAssetService`。

#### C. 接口抽象 (避免 OSS 强耦合)
为了兼容未来可能接入的 COS/S3，建议采用以下方式之一扩展接口：
- **方案**: 在 `IFileStorage` 中增加 `GeneratePostPolicy` 方法，并提供默认实现（抛出 `NotSupportedException`）。这样 LocalStorage 不需要改动，仅 OSS 实现该逻辑。

### 4.2 前端实现 (Vue 3 + Element Plus)

#### A. 封装通用上传组件 `OssUpload`
不建议直接修改 `StepUpload.vue` 的业务逻辑，而是封装一个支持直传的 Upload 适配器。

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
   - 签名接口需加 `[Authorize]`，确保只有登录用户能获取上传凭证。
   - 限制 `dir` 前缀，隔离不同用户的上传空间（可选，视业务requirements而定）。

---

## 5. 迁移与兼容性

- **平滑过渡**: 系统同时支持 `Proxy Upload`（旧接口）和 `Direct Upload`（新接口）。
- **配置开关**: 在 `appsettings.json` 中配置 `UploadMode: "Local" | "OssProxy" | "OssDirect"`。
  - 若配置为 `Local`，前端组件回退到普通上传。
  - 若配置为 `OssDirect`，前端组件启用直传逻辑。
- **开发环境**: 本地开发如果没有 OSS，可继续使用 Local 模式，代码层通过 `IFileStorage` 接口隔离，不受影响。

## 6. 任务分解 (TODO)

- [ ] **后端**: 在 `IFileStorage` 接口增加 `GeneratePostPolicy` 方法定义（或新建扩展接口）。
- [ ] **后端**: 在 `AliyunOssFileStorage` 中实现签名生成逻辑。
- [ ] **后端**: 实现 `GET /policy` 和 `POST /callback` 接口。
- [ ] **前端**: 封装 `useOssUpload` Hook 或 `OssUploader` 组件。
- [ ] **联调**: 在 Smart Refine 模块验证大文件上传流程。
