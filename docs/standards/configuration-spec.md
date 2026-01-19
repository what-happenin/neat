---
title: 配置管理规范
order: 40
lastUpdated: true
---

# 配置管理规范

> **摘要**: 本文档详细说明了 Neat 项目的配置管理策略，重点解释了环境变量、`appsettings.json` 的层级关系，以及如何处理敏感信息（密码、密钥）。

---

## 1. 配置加载优先级 (Configuration Hierarchy)

Neat 项目基于 .NET Core，遵循标准的配置加载顺序。配置项会按照以下顺序加载，**后加载的会覆盖先加载的**：

1.  `appsettings.json` (基础配置，包含默认值)
2.  `appsettings.{Environment}.json` (环境特定配置，如 `Development` 或 `Production`)
3.  **环境变量 (Environment Variables)** (优先级最高，推荐用于生产环境)

### 1.1 最佳实践
*   **开发环境 (Local)**: 使用 `appsettings.Development.json` 或 "User Secrets" (用户机密) 存储本地开发所需的连接字符串。
*   **生产环境 (Production)**: **绝对不要** 修改 `appsettings.json` 来存储生产密码。必须使用 **环境变量** (`.env` 文件 + Docker Compose) 来注入配置。

---

## 2. 敏感信息管理 (Security)

为了防止代码库泄露敏感信息（如数据库密码、阿里云 AccessKey），请严格遵守以下规则：

### 2.1 禁止提交的文件
以下文件包含敏感信息或本地特定配置，已被添加到 `.gitignore`，**严禁提交到 Git 仓库**：
*   `.env` (Docker 部署用的环境变量文件)
*   `appsettings.Local.json` (如果你创建了这个文件用于本地测试)
*   `**/UserSecrets/**` (VS 的用户机密文件)

### 2.2 敏感字段处理
在 `appsettings.json` 中，所有敏感字段（如密码、Key）应设为空字符串 `""` 或占位符。

**errors示例 (❌ Don't do this)**:
```json
"AccessKeyId": "LTAI5t8P4avuqzyGWnaJATLX"  // 严禁硬编码真实 Key！
```

**正确示例 (✅ Do this)**:
```json
"AccessKeyId": ""  // 留空，由环境变量注入
```

---

## 3. Docker 部署配置详解

我们使用 `docker-compose.yml` 配合 `.env` 文件来管理生产环境配置。

### 3.1 `docker-compose.yml` 中的变量语法
在 `docker-compose.yml` 中，你经常看到这样的写法：

```yaml
environment:
  - Aliyun__AccessKeyId=${ALIYUN_ACCESS_KEY_ID:-}
```

*   **`${VARIABLE}`**: 读取宿主机的环境变量（通常来自 `.env` 文件）。
*   **`:-`**: 默认值语法。如果变量未设置，则使用后面的值（这里是空）。
*   **`Aliyun__AccessKeyId`**: 这是 .NET 的配置层级写法，对应 `appsettings.json` 中的 `Aliyun:AccessKeyId`。双下划线 `__` 代表层级嵌套。

### 3.2 为什么用 `.env` 文件？
*   **安全性**: `.env` 文件不进代码库，只有拥有服务器权限的人能看到。
*   **集中管理**: 所有密码、端口、密钥都在一个文件里修改，不需要去改复杂的 yaml 或 json 代码。
*   **灵活性**: 可以在不修改代码的情况下，随时切换数据库地址或更换 OSS 账号。

---

## 4. 常见配置项清单

以下是项目中关键的配置项及其对应的环境变量名（在 `deploy/.env.example` 中已列出）：

| 配置项 (.NET) | 环境变量名 (.env) | 说明 |
| :--- | :--- | :--- |
| `ConnectionStrings:WriteConnection` | (组合生成) | 数据库连接字符串，由 `DB_PASSWORD` 等组合而成 |
| `Aliyun:AccessKeyId` | `ALIYUN_ACCESS_KEY_ID` | 阿里云访问 Key ID |
| `Aliyun:AccessKeySecret` | `ALIYUN_ACCESS_KEY_SECRET` | 阿里云 Key Secret |
| `Aliyun:Oss:Bucket` | `ALIYUN_OSS_BUCKET` | 对象存储桶名称 |
| `Aliyun:Bailian:ApiKey` | `ALIYUN_BAILIAN_API_KEY` | 百炼大模型 Key |
