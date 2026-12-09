---
title: 阿里云 OSS 配置与故障排查
order: 5
lastUpdated: true
category: ops/troubleshooting
---

# 阿里云 OSS 配置与故障排查

> **适用场景**：后端使用 `aliyun-oss` 作为文件存储提供程序（`FileServer: "aliyun-oss"`）。本文说明让「签名直传 + 公共读访问」链路跑通所需的配置，以及最常见的 `AccessDenied` 处置。

## 前置条件

- 阿里云 OSS 控制台操作权限（创建 Bucket、修改读写权限 ACL、阻止公共访问开关）。
- 一台已配置 `Aliyun:Oss` 的 neat 后端（见下文第一节）。

## 1. 核心配置要求

### 1.1 后端配置（FileServer + Aliyun:Oss）

存储介质由服务器静态配置决定（不属于后台动态配置，见 `Domain/Dtos/Config/StorageConfig.cs`），取值为 `server/src/Web/appsettings.json`：

```json
"FileServer": "aliyun-oss",
"Aliyun": {
  "AccessKeyId": "",
  "AccessKeySecret": "",
  "Oss": {
    "Endpoint": "oss-cn-hangzhou.aliyuncs.com",
    "Bucket": "",
    "PublicDomain": ""
  }
}
```

- `FileServer`：`aliyun-oss`（OSS）或 `localhost`（本地存储）；其他值启动时抛异常。
- `Aliyun:Oss:AccessKeyId/Secret` 未配置时自动回退到 `Aliyun:AccessKeyId/Secret`（见 `StorageExtensions.cs`）。
- **降级行为**：`Endpoint`/`Bucket`/`AccessKey` 任一缺失时系统**不会启动失败**，改为静默降级本地存储并输出 `Storage` 告警日志（S-6 优雅降级）——「上传成功但没进 OSS」先查这一段日志。
- `PublicDomain`：自定义访问域名（CDN/绑定域名），可留空。留空时前端访问 URL 由 `FileUrlProvider` 回落为站点主机基址 + 对象键。

### 1.2 Bucket 权限要求（必须满足）

当配置了 `PublicDomain` 时，系统会直接拼接 `公共域名/{objectKey}` 供前端访问，**URL 不带签名**。因此：

1. **读写权限 (ACL)**：必须设置为 **公共读 (Public Read)**。私有 Bucket 下浏览器直接访问会报 `AccessDenied`。
2. **阻止公共访问 (Block Public Access)**：必须 **关闭**。开启后即使 ACL 为公共读也会被强制拦截。

> 上传与访问是分离的：上传走「服务端签名 Policy + 前端直传」，不受 ACL 影响；访问走「公共读 URL」，ACL 只约束这一半。

## 2. 上传链路（签名直传）

- 前端调 `GET /api/admin/system/uploads/oss/policy?fileName=&dirType=` 获取签名（返回 `accessid/host/policy/signature/dir/objectKey/expire/success_action_status`）。Policy 由服务端用 AK/SK 生成（`AliyunOssFileStorage.GeneratePostPolicy`），默认 300 秒过期、单文件上限 1GB。
- 前端把文件直传至返回的 `host`（构造为 `PublicDomain`；未配置时用 `https://{bucket}.{endpoint}`），再调 `POST /api/admin/system/uploads/oss/callback` 完成资产登记。
- 对象键目录前缀固定为 `{dirType}/{yyyyMM}/{dd}/`，文件名由服务端预生成（UUID + 原后缀），不接受前端指定路径。

## 3. 常见报错排查

### 🔴 AccessDenied (EC: 0003-00000001)

**现象**：图片上传成功（后台有权限），但前端访问图片链接时返回 XML 错误：

```xml
<Code>AccessDenied</Code>
<Message>You have no right to access this object because of bucket acl.</Message>
<EC>0003-00000001</EC>
```

**原因**：Bucket 权限为「私有」，或开启了「阻止公共访问」。

**解决方案**：登录 [阿里云 OSS 控制台](https://oss.console.aliyun.com/) 按序操作：

1. 进入对应 Bucket → 权限控制 → 阻止公共访问 → 选择 **关闭** 并保存。
2. 权限控制 → 读写权限 (ACL) → 设置为 **公共读 (Public Read)**。

**若无效**：确认 `FileServer` 与 `Aliyun:Oss` 配置未被环境变量覆盖；`Bucket` 名与代码读取的是同一个。

## 4. 关于私有 Bucket

当前系统设计为「公共读取 + 签名上传」，若必须使用私有 Bucket（如存储敏感证件），需修改后端：在生成访问 URL 时调用 OSS SDK 生成带有效期的 **签名 URL (Signed URL)**。当前 `FileUrlProvider` 只做直链拼接、未实现签名 URL，属待扩展项。

## 5. 验证

- 启动后端，确认无 `Storage` 降级告警日志（有则说明 `Aliyun:Oss` 参数未配齐，见 1.1）。
- 前端上传一张图片，把返回的 URL 贴到浏览器：能直接打开即 Bucket 权限链路正常；报 `AccessDenied` 走第 3 节。
- 内网可访问但公网 404/超时：检查 `PublicDomain` 是否填了可公网访问的域名/CDN，且已绑定 Bucket。

## 相关位置

- 存储实现：`server/src/Core/Infrastructure/Storage/AliyunOssFileStorage.cs`、`LocalFileStorage.cs`
- URL 拼接：`server/src/Core/Infrastructure/Urls/FileUrlProvider.cs`
- DI 注册与降级：`server/src/Web/Hosting/Composition/Infrastructure/StorageExtensions.cs`
- 直传接口：`server/src/Web/Areas/Admin/Controllers/System/UploadController.cs`
- 配置项：`server/src/Core/Options/AliyunOptions.cs`
