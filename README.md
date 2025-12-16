# EDUA 教学助手

## 项目简介

**EDUA 教学助手** 是一个面向教师的教学全流程辅助工具，涵盖**教学、出题、测评**三大核心功能。帮助教师高效完成课程设计、试卷出题、学生评测等日常教学工作。

### 核心特性

- 📚 **教学管理**：课程创建、教学资源管理、班级管理
- ✏️ **智能出题**：题库管理、试卷生成、自动组卷
- 📊 **测评系统**：在线考试、自动阅卷、成绩分析
- 🎯 **数据驱动**：学生学情分析、教学效果评估

---

## 项目结构

```text
.
├─ Admin/                 # 后台管理（Vue 3）
├─ Server/                # 后端 .NET 解决方案与项目
│  ├─ API/                # ASP.NET Core Web API
│  │  ├─ Controllers/     # Apply, Article, Learning, Manager, Member, OAuth, Order, Payment, System, Testing
│  │  ├─ Filters/         # 全局异常/请求/授权过滤器
│  │  ├─ Handler/         # 权限处理器
│  │  └─ wwwroot/         # 静态资源与 swagger 定制
│  ├─ Common/             # 公共工具库
│  ├─ DBFactory/          # EF Core 上下文/迁移/数据种子
│  ├─ IServices/          # 领域接口
│  ├─ Model/              # 实体/DTO/Profiles
│  └─ Services/           # 领域服务实现
└─ Web/                   # 教师端（Nuxt 3 SSR）
```

---

## 技术栈

| 层级 | 技术 | 版本 |
|------|------|------|
| 后端 | .NET Core | 8.0 |
| 后端框架 | ASP.NET Core + EF Core | 最新 |
| 前端（管理） | Vue | 3.0 |
| 前端（用户端） | Nuxt | 3.0 |
| 数据库 | SQL Server / MySQL | 2012+ / 8.0+ |
| 缓存 | Redis（可选） | 最新 |

---

## 快速开始

### 前置要求

- **后端开发**：Visual Studio 2022 + .NET 8.0 SDK
- **前端开发**：Node.js LTS + HBuilderX（或 VS Code）
- **数据库**：SQL Server 2012+ 或 MySQL 8.0+

### 后端启动

1. 打开 `EDUA.Core/EDUA.Core.sln`
2. 修改 `EDUA.Core.API/appsettings.json` 中的数据库连接字符串
3. 打开**程序包管理器控制台**，执行数据库迁移：

   ```powershell
   Add-Migration InitDatabase
   Update-Database
   ```

4. 启动 `EDUA.Core.API` 项目（默认运行在 `http://localhost:5200`）

### 前端启动

#### 管理后台（EDUA.Admin）

```bash
cd EDUA.Admin
npm install
npm run dev
```

#### 教师端（EDUA.Web）

```bash
cd EDUA.Web
npm install
npm run dev
```

---

## 项目发布

### 后端发布

在 Visual Studio 2022 中右键点击 `EDUA.Core.API` → **发布**，编译后的文件可部署到 IIS 或 Linux 服务器。

### 前端发布

```bash
# 管理后台
npm run build  # 生成 dist 目录

# 教师端
npm run build  # 生成 .output 目录
```

---

## 开发规范

- 后端：遵循 RESTful API 设计、仓储模式、依赖注入
- 前端：Vue 3 Composition API、Pinia 状态管理
- 数据库：Code First 模式、EF Core 迁移管理
- 命名：统一使用 EDUA 品牌标识

---

## 部署指南

- **Windows IIS**：安装 ASP.NET Core 运行时 8.0，配置 CORS 与数据库连接
- **Linux**：使用 systemd 或 pm2 管理服务，Nginx 反向代理
- **Docker**：支持容器化部署（Dockerfile 已配置）

详见 `docs/` 目录下的部署文档。

---

## 文档与支持

- 📖 [开发文档](./docs)
- 🐛 [问题反馈](./docs/issues)
- 📞 技术支持：待定

---

## 许可证

MIT License

---

**EDUA 教学助手** © 2024 | 面向教师的教学全流程辅助工具
