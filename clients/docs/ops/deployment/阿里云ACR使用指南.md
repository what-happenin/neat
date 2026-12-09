---
title: 阿里云 ACR 使用指南
order: 40
lastUpdated: true
---

# 阿里云 ACR 使用指南

> **适用对象**: Neat 项目开发人员
> **说明**: 本项目使用阿里云 ACR 个人版实例托管镜像（实例与命名空间已就绪，可直接使用）。

---

## 1. 项目专属配置信息

本项目已在阿里云申请了 ACR 个人版实例，请团队成员记录以下关键信息：

* **实例公网地址**: `crpi-y2fn54z88gndsflb.cn-hangzhou.personal.cr.aliyuncs.com`
* **命名空间 (Namespace)**: `neat-team`
* **所在地域**: 华东1（杭州）

### 常用镜像地址示例

| 服务 | 完整镜像地址 |
| :--- | :--- |
| **Gateway** | `crpi-y2fn54z88gndsflb.cn-hangzhou.personal.cr.aliyuncs.com/neat-team/neat-gateway` |
| **API** | `crpi-y2fn54z88gndsflb.cn-hangzhou.personal.cr.aliyuncs.com/neat-team/neat-api` |

---

## 2. 开发者快速上手 (日常操作)

### 2.1 登录仓库

在推送或拉取镜像前，必须先在本地或服务器执行登录。

```bash
# 替换 <您的阿里云账号全名> (通常是邮箱或手机号)
docker login --username=<652971723@163.com> crpi-y2fn54z88gndsflb.cn-hangzhou.personal.cr.aliyuncs.com
```

> **提示**: 密码是您开通 ACR 服务时单独设置的**独立密码**（非阿里云登录密码）。如果忘记，请去控制台“访问凭证”处重置。

### 2.2 推送镜像 (Push)

假设你本地已经构建好了 `neat-gateway` 镜像：

```bash
# 1. 打标签 (Tag)
docker tag neat-gateway crpi-y2fn54z88gndsflb.cn-hangzhou.personal.cr.aliyuncs.com/neat-team/neat-gateway:v1.0.0

# 2. 推送 (Push)
docker push crpi-y2fn54z88gndsflb.cn-hangzhou.personal.cr.aliyuncs.com/neat-team/neat-gateway:v1.0.0
```

### 2.3 拉取镜像 (Pull)

在部署服务器上：

```bash
docker pull crpi-y2fn54z88gndsflb.cn-hangzhou.personal.cr.aliyuncs.com/neat-team/neat-gateway:v1.0.0
```

---

## 3. 阿里云 ACR 后台操作指南 (首次配置必读)

如果你需要重新创建一个新的仓库，或者忘记密码，请参考以下详细步骤。

### 3.1 创建个人版实例

1. 登录 [阿里云容器镜像服务控制台](https://cr.console.aliyun.com/)。
2. 在顶部导航栏选择地域（本项目为 **华东1（杭州）**）。
3. 点击左侧菜单 **实例列表**。
4. 在“个人版”区域，点击 **创建个人版实例**。
5. 同意协议并确认，等待约 1 分钟即可创建成功。

### 3.2 设置 Docker 登录密码
>
> ⚠️ **注意**: 这个密码是专门用于 `docker login` 的，与你的阿里云账号密码不同！

1. 在 **实例列表** 点击刚创建的实例卡片进入详情页。
2. 点击左侧菜单 **访问凭证**。
3. 点击页面右上角的 **设置固定密码**。
4. 输入并确认密码（建议保存到密码管理器）。

### 3.3 创建命名空间 (Namespace)

命名空间用于隔离不同的团队或项目（类似 GitHub 的用户名/组织名）。

1. 在实例详情页，点击左侧菜单 **仓库管理** -> **命名空间**。
2. 点击 **创建命名空间**。
3. 输入名称（例如 `neat-team`），建议设为私有。
    * *私有*: 必须登录才能拉取。
    * *公有*: 任何人都可以拉取（慎用）。

### 3.4 创建镜像仓库 (Repository)

每个应用服务对应一个仓库（如 `neat-api`）。

1. 点击左侧菜单 **仓库管理** -> **镜像仓库**。
2. 点击 **创建镜像仓库**。
3. 填写基本信息：
    * **命名空间**: 选择刚才创建的（如 `neat-team`）。
    * **仓库名称**: 输入服务名（如 `neat-api`）。
    * **摘要**: 选填（如“.NET Core 后端 API”）。
4. 点击 **下一步**，设置代码源：
    * **选择 "本地仓库"** (推荐初学者): 表示你自己手动 `docker push`，不绑定 GitHub/云效。
    * *如果未来想用云效自动构建，随时可以回来修改配置绑定代码源。*
5. 点击 **创建镜像仓库** 完成。

---

## 4. 关于第三方基础镜像 (SQL Server, Nginx)

**Q: 我需要把 SQL Server 或 Nginx 也推送到我的阿里云 ACR 吗？**

**A: 通常不需要，除非网络环境极差。**

### 4.1 推荐做法 (直接拉取)

对于官方公共镜像，建议直接在服务器上拉取，不要占用私有仓库空间：

```bash
# 直接从 Docker Hub 或 Microsoft MCR 拉取（版本对齐项目 Dockerfile 的 nginx:1.25-alpine）
docker pull nginx:1.25-alpine
docker pull mcr.microsoft.com/mssql/server:2019-CU32-GDR5-ubuntu-20.04
```

### 4.2 特殊情况 (需要加速/备份)

如果你的生产服务器无法访问 Docker Hub，或者下载速度极慢（KB/s 级别），你可以利用 ACR 作为“中转站”：

**操作流程 (搬运工模式):**

1. **本地拉取**: 在你自己电脑（网络较好）上拉取官方镜像。

    ```bash
    docker pull nginx:1.25-alpine
    ```

2. **重新打标**: 将其标记为你的 ACR 镜像。

    ```bash
    # 格式: docker tag <原名> <ACR地址>/<命名空间>/<新名字>:<版本>
    docker tag nginx:1.25-alpine crpi-y2fn54z88gndsflb.cn-hangzhou.personal.cr.aliyuncs.com/neat-team/nginx:1.25-alpine
    ```

3. **推送到 ACR**:

    ```bash
    docker push crpi-y2fn54z88gndsflb.cn-hangzhou.personal.cr.aliyuncs.com/neat-team/nginx:1.25-alpine
    ```

4. **服务器拉取**: 在服务器上从你的 ACR 拉取，速度会非常快（走阿里云内网或国内 CDN）。

    ```bash
    docker pull crpi-y2fn54z88gndsflb.cn-hangzhou.personal.cr.aliyuncs.com/neat-team/nginx:1.25-alpine
    ```

---

## 5. 常见问题解答 (FAQ)

### Q1: 当前设置的是“本地仓库”，以后能换成“云效 Codeup”吗？

**A: 可以，完全没问题。**
现在的“本地仓库”设置只是说“我不依赖阿里云构建”，并不影响你以后随时开启自动构建功能。进入具体仓库页 -> **构建** -> **代码变更** 即可重新绑定。

### Q2: 专有网络 (VPC) 地址是什么？

如果在阿里云 ECS 服务器上（且与 ACR 在同一区域），可以使用 **VPC 内网地址** 拉取，速度更快且不消耗公网流量：

* **VPC 地址**: `crpi-y2fn54z88gndsflb-vpc.cn-hangzhou.personal.cr.aliyuncs.com`
