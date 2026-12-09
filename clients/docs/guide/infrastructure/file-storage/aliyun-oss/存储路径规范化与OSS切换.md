---
title: 文件存储路径规范化与 OSS 切换改造指南
order: 2
lastUpdated: true
category: guide/infrastructure/file-storage
---

# 文件存储路径规范化与 OSS 切换改造指南

> **核心目标**: 实现“数据层存相对路径，运行期按 Provider 统一解析”的解耦架构，确保系统在本地存储与阿里云 OSS 之间切换时，URL 展示、数据迁移及安全性保持稳定。

## 1. 核心设计原则 (Axioms)

为了消除环境域名对数据库的污染，系统遵循以下四项原则：

1. **单活 Provider (Single Provider)**: 全局只允许一个活跃存储（Local 或 OSS）。通过依赖注入在容器中统一注入 `IFileStorage`，业务侧无需关心底层实现。
2. **相对路径存储 (Relative Paths Only)**: 数据库仅保存对象键（如 `/upload/2026/10/file.png`），严禁固化域名、协议或桶名称。
3. **运行期动态解析**: 所有对外展示的 URL 均由后端在出库时动态生成（当前为公共读直拼，私有读签名为预留能力）。
4. **入库归一化**: 无论前端回传的是绝对 URL 还是相对路径，后端统一清洗为标准化相对路径入库。

---

## 2. 改造方案详解

### 2.1 存储契约与依赖注入

存储介质由**服务器静态配置**决定，在应用启动时完成 DI 注册，**不来自后台动态配置**：

- **配置入口**: `appsettings.json` 的 `FileServer` 节点（取值 `aliyun-oss` / `localhost`），配合 `Aliyun:Oss` 组（`Endpoint` / `Bucket` / `AccessKeyId` / `AccessKeySecret` / `PublicDomain`）解析。
- **注册逻辑**: 集中在 `Web/Hosting/Composition/Infrastructure/StorageExtensions` 的 `AddStorageModule`——
    - `FileServer=aliyun-oss` 且 OSS 参数齐全 → 注册 `AliyunOssFileStorage`；
    - OSS 参数缺失 → **优雅降级**为 `LocalFileStorage` 并打告警日志（不阻断启动）；
    - `localhost` → 注册 `LocalFileStorage`（根目录为 `wwwroot`）。
- **Provider 切换**: 切换存储方式需重启服务，系统不支持两种存储并存读写。
- **一致性保证**: `GetAsync` 和 `DeleteAsync` 操作永远基于相对路径对象键，与域名解耦。

> 提示：后台「存储设置」（`SysConfig` 中 `Type=Storage`，映射 `StorageConfig`）只管上传目录、大小/类型白名单、水印等业务参数；**存储介质（本地/OSS）不在此处配置**，改了不会生效。

### 2.2 URL 动态解析策略

出库 URL 由 `IFileUrlProvider.ToPublicUrl`（默认实现 `FileUrlProvider`）单点生成，前端零次额外请求：

| 场景 | 后端解析逻辑 | 前端交互 |
| :--- | :--- | :--- |
| **公共读 (OSS)** | `Aliyun:Oss:PublicDomain + "/" + key` | 直接渲染 `fileUrl` |
| **本地存储** | 当前请求基址 `scheme://host/pathbase` + `"/" + key`；无 HttpContext 时回退 `"/" + key` | 直接渲染 `fileUrl` |

- 入参本身已是绝对 URL（`http` / `https` / `blob` / `data`）时原样返回，不重复拼接。
- 对象键归一化由 `PathKeyHelper.ToObjectKey` 完成（剥前导 `/`、绝对 URL 取 `AbsolutePath`）。
- **私有读（签名 URL）为预留能力**：`IFileUrlProvider` 当前只产出公共读 URL，尚未实现短时签名。

### 2.3 富文本资源处理

富文本（图片/视频/链接）是路径污染的高发区，采用「双向重写」机制，实现落在 `Core/Infrastructure/Urls/HtmlUrlRewriteService`（基于 `HtmlAgilityPack`）：

- **出库重写**（`ToPublicUrls`）: 将 `img` / `source` / `video` / `script` / `link` / `a` 标签的 `src` / `href` / `srcset` 中的相对路径替换为可访问的绝对 URL。
- **入库还原**（`ToRelativePaths`）: 将前端提交的绝对 URL 还原为相对路径（`/key`），防止环境信息入库。

---

## 3. 落地实施指南 (SOP)

### 3.1 基础设施层

| 组件 | 位置 | 职责 |
| :--- | :--- | :--- |
| `IFileStorage` | `Core/Infrastructure/Storage/` | 存储读写抽象（`SaveAsync` / `GetAsync` / `DeleteAsync` / `GeneratePostPolicy`） |
| `IFileUrlProvider` | `Core/Infrastructure/Urls/` | 单字段对象键 ➔ 可访问 URL（`ToPublicUrl`） |
| `PathKeyHelper` | `Core/Infrastructure/Urls/` | 绝对 URL / 相对路径 / 对象键归一化（`IsAbsoluteUrl` / `ToObjectKey` / `ToRelativePath` / `GetFileExt`） |
| `IHtmlUrlRewriteService` | `Core/Infrastructure/Urls/` | 富文本出/入库 URL 重写 |
| AutoMapper 解析器 | `Domain/Profiles/Resolvers/` | 通用映射能力（见下） |

**AutoMapper 解析器**（`Domain/Profiles/Resolvers/`，均为泛型 `IMemberValueResolver<TSource, TDestination, ...>`）：

- `UrlFromPathResolver<TSource, TDestination>`: 单字段相对路径 ➔ 绝对 URL。
- `HtmlToPublicUrlResolver<TSource, TDestination>` / `HtmlToPublicUrlStringResolver<...>`: 富文本出库重写。
- `HtmlToRelativePathResolver<TSource, TDestination>` / `HtmlToRelativePathStringResolver<...>`: 富文本入库还原。
- `PathNormalizeResolver<TSource, TDestination>`: 单字段入库归一化保护。

> 现状：这批解析器是**预留的通用能力**，当前 Profile（如 `FileAssetProfile`）尚未接入；出库 URL 目前由服务/控制器直接调用 `_urlProvider.ToPublicUrl(...)` 完成（见 §3.2）。

### 3.2 业务模块适配（当前实现方式）

出库时在服务或控制器直接调用 `_urlProvider.ToPublicUrl(...)`，避免应用层拼接域名：

- `Services/Foundation/Storage/FileService`、`Services/Modules/System/FileAssetService`: 入库保存 `/` + 对象键，出库用 `ToPublicUrl` 还原 URL。
- `Web/Areas/Admin/Controllers/System/UploadController`、`FileAssetController`: 上传/查询返回前调用 `ToPublicUrl(path, HttpContext)`。
- `Services/Modules/Ai/AiService`: 文生图产物保存后回拼公共 URL。

> 说明：早期「以 Learning 模块（`Course.Cover` / `Content.ContentData`）为范例」的示例已随业务域裁剪移除，Neat 底座现无 Learning 域。接入新业务域时参考上述直接调用方式，或按需在 AutoMapper Profile 中启用 §3.1 的解析器。

### 3.3 历史数据迁移

1. **数据修复**: 执行 SQL 脚本，将存量数据中的绝对 URL 统一切割为相对路径（对象键）。
2. **兼容性处理**: 过渡期读取逻辑应能识别绝对路径并自动提取 `AbsolutePath`——由 `PathKeyHelper.ToObjectKey` 兜底（`IsAbsoluteUrl` 命中时取 `Uri.AbsolutePath`）。

---

## 4. 常见问题 (FAQ)

**Q: 为什么不能直接在数据库存绝对 URL？**
A: 绝对 URL 绑定了特定环境的域名。一旦更换 CDN、迁移服务器或桶名称变更，数据库将面临灾难性的全量更新。

**Q: 前端 loadFile 还需要判断 Provider 吗？**
A: 不需要。前端应透明地使用后端返回的 `fileUrl` 字段，展示层不再关心底层存储细节。

---

## 5. 验证规范化是否生效

1. **数据层**: 抽查上传记录，`FilePath` / `Path` 字段应为 `/upload/...` 相对路径，不含 `http://` 域名。
2. **展示层**: 接口返回的 `Url` / `FileUrl` 随环境变化——`FileServer=aliyun-oss` 时为 CDN 域名前缀（`PublicDomain`），`localhost` 时为当前站点基址。
3. **富文本**: 入库后正文 `src` 应为相对路径，出库接口返回时已重写为绝对 URL。
4. **降级**: 故意清空 `Aliyun:Oss` 凭证后重启，日志应出现降级告警且应用仍可启动（回落本地存储）。

## 6. 相关内容

- [文件存储模块开发与使用文档](../文件存储模块开发与使用文档.md)
- [OSS 前端直传功能设计文档](./OSS前端直传功能设计文档.md)
