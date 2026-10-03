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
3. **运行期动态解析**: 所有对外展示的 URL 均由后端在出库时动态生成，支持公共读直拼与私有读签名。
4. **入库归一化**: 无论前端回传的是绝对 URL 还是相对路径，后端统一清洗为标准化相对路径入库。

---

## 2. 改造方案详解

### 2.1 存储契约与依赖注入
在应用启动阶段，根据 `SysConfig` 配置决定注册哪种 `IFileStorage` 实现。

- **Provider 切换**: 切换存储方式需重启服务或实现配置热加载，系统不支持两种存储并存读写。
- **一致性保证**: `GetAsync` 和 `DeleteAsync` 操作永远基于相对路径，与域名解耦。

### 2.2 URL 动态解析策略
推荐使用后端内联拼接方案，实现零次额外前端请求。

| 场景 | 后端解析逻辑 | 前端交互 |
| :--- | :--- | :--- |
| **公共读 (OSS)** | `OssPublicDomain + path` | 直接渲染 `fileUrl` |
| **本地存储** | `BaseUrl + path` | 直接渲染 `fileUrl` |
| **私有读 (加密)** | 生成短时签名 URL (`fileUrl + expiresAt`) | 使用签名 URL，过期后随列表刷新重取 |

### 2.3 富文本资源处理
富文本（图片/视频/链接）是路径污染的高发区，需采用“双向重写”机制：

- **出库重写**: 将正文中的相对路径 `src="/upload/..."` 替换为可访问的绝对 URL。
- **入库还原**: 将前端提交的绝对 URL 还原为相对路径，防止环境信息入库。

---

## 3. 落地实施指南 (SOP)

### 3.1 基础设施层

1. **IFileUrlProvider**: 实现根据当前 Provider 生成 URL 的单点逻辑。
2. **AutoMapper 解析器**:
    - `UrlFromPathResolver`: 单字段相对路径 ➔ 绝对 URL。
    - `HtmlToPublicUrlResolver`: 富文本出库重写。
    - `PathNormalizeResolver`: 入库归一化保护。

### 3.2 业务模块适配 (以 Learning 模块为例)

- **Course 实体**: 对 `Cover` 字段应用 `UrlFromPathResolver`（出库）及 `PathNormalizeResolver`（入库）。
- **Content 实体**: 对富文本 `ContentData` 应用 `HtmlToPublicUrlResolver`。

### 3.3 历史数据迁移

1. **数据修复**: 执行 SQL 脚本将历史存量数据中的绝对 URL 统一切割为相对路径。
2. **兼容性处理**: 在过渡期，读取逻辑应能识别绝对路径并自动提取 `AbsolutePath` 作为对象键。

---

## 4. 常见问题 (FAQ)

**Q: 为什么不能直接在数据库存绝对 URL？**
A: 绝对 URL 绑定了特定环境的域名。一旦更换 CDN、迁移服务器或桶名称变更，数据库将面临灾难性的全量更新。

**Q: 前端 loadFile 还需要判断 Provider 吗？**
A: 不需要。前端应透明地使用后端返回的 `fileUrl` 字段，展示层不再关心底层存储细节。

---
*最后更新：2026-10-03*
