---
title: 阿里云 OSS 配置与故障排查指南
order: 5
lastUpdated: true
---

# 阿里云 OSS 配置与故障排查指南

> **适用场景**: 后端使用 `aliyun-oss` 作为文件存储提供程序 (`FileServer: "aliyun-oss"`)。

## 1. 核心配置要求

当在 `appsettings.json` 中配置了 `PublicDomain` (自定义域名或 OSS 默认域名) 时，系统会直接拼接 URL 供前端访问。

**因此，必须满足以下 OSS Bucket 权限要求：**

1.  **读写权限 (ACL)**: 必须设置为 **公共读 (Public Read)**。
    *   *原因*: 系统生成的 URL 不带签名（Signature），如果 Bucket 是私有的，浏览器直接访问会报 `AccessDenied`。
2.  **阻止公共访问 (Block Public Access)**: 必须 **关闭**。
    *   *原因*: 如果开启此功能，即使 ACL 设置为公共读也会被强制拦截。

---

## 2. 常见报错排查

### 🔴 errors：AccessDenied (EC: 0003-00000001)

**现象**:
*   图片上传成功（后台有权限）。
*   但前端访问图片链接时显示 XML errors信息：
    ```xml
    <Code>AccessDenied</Code>
    <Message>You have no right to access this object because of bucket acl.</Message>
    <EC>0003-00000001</EC>
    ```

**原因**:
Bucket 的权限设置为了“私有”，或者开启了“阻止公共访问”。

**解决方案**:

请登录 [阿里云 OSS 控制台](https://oss.console.aliyun.com/)，按以下步骤操作：

#### 第一步：关闭“阻止公共访问”
1.  进入对应的 Bucket (例如 `neat-storage-dev`)。
2.  点击左侧菜单 **权限控制** -> **阻止公共访问**。
3.  点击 **阻止公共访问配置** 区域的“编辑”或“修改配置”。
4.  选择 **关闭** (或者取消勾选所有拦截选项)。
5.  保存并确认。

#### 第二步：设置 ACL 为“公共读”
1.  点击左侧菜单 **权限控制** -> **读写权限 (ACL)**。
2.  点击 **设置**。
3.  选择 **公共读** (Public Read)。
    *   *注意*: 不要选择“公共读写”，那样不安全。
4.  保存。

---

## 3. 为什么不能用私有 Bucket？

目前的系统设计采用 **公共读取 + 签名上传** 的策略：

*   **上传**: 使用 AK/SK 在服务端生成带签名的 Policy，前端直传，保证了上传的安全性。
*   **下载/访问**: 依赖 CDN 或 OSS 的公共读权限，以获得最佳的访问速度和缓存支持。

如果必须使用 **私有 Bucket** (例如存储敏感证件)，则需要修改后端代码，在生成 URL 时调用 OSS SDK 生成带有效期的 **签名 URL (Signed URL)**。目前的 `FileUrlProvider` 暂未实现此逻辑。
