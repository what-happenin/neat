---
title: 服务器环境变量配置教程
---

# 服务器环境变量配置教程

> **目标**: 在服务器上创建并配置 `.env` 文件，确保 Neat 项目能安全地读取到密码和密钥。
> **适用对象**: Linux 初学者 / 项目部署人员

---

## 1. 准备工作

确保你已经按照 [迁移指南](./01-migrate-dataorg-to-neat.md) 拉取了代码，现在的当前目录应该是 `~/neat`。

```bash
cd ~/neat
ls -la
```
确认你能看到 `docker-compose.yml` 和 `deploy` 目录。

---

## 2. 创建 .env 文件

我们已经为你准备了一个模板文件 `deploy/example.env`。你需要把它复制到项目根目录，并重命名为 `.env`。

### 2.1 复制模板
执行以下命令：

```bash
cp deploy/example.env .env
```

### 2.2 编辑文件
使用 `vim` 或 `nano` 编辑器打开它。如果你是小白，推荐使用 `nano`，操作更简单。

```bash
nano .env
```

---

## 3. 填写配置信息

打开文件后，你会看到很多 `KEY=VALUE` 的格式。请根据实际情况修改 `VALUE` 部分。

### 3.1 必填项 (必须修改)
找到以下几行，填入你的真实信息：

*   **DB_PASSWORD**: 设置一个复杂的数据库密码。
    ```ini
    DB_PASSWORD=MySuperStrongPwd@2026!
    ```
*   **ALIYUN_ACCESS_KEY_ID**: 填入你的阿里云 Key ID。
    ```ini
    ALIYUN_ACCESS_KEY_ID=LTAIxxxxxxxxxxxx
    ```
*   **ALIYUN_ACCESS_KEY_SECRET**: 填入你的阿里云 Key Secret。
    ```ini
    ALIYUN_ACCESS_KEY_SECRET=yulxxxxxxxxxxxxxxxx
    ```
*   **ALIYUN_BAILIAN_API_KEY**: 填入百炼大模型的 API Key。
    ```ini
    ALIYUN_BAILIAN_API_KEY=sk-xxxxxxxxxxxx
    ```

### 3.2 选填项 (通常保持默认)
*   `DB_PORT=14333`: 如果你想改数据库端口，改这里。
*   `WEB_PORT=18080`: 如果你想改网站访问端口，改这里。

### 3.3 保存退出 (Nano 操作指南)
1.  修改完后，按键盘上的 `Ctrl + O` (保存)。
2.  按 `Enter` (确认文件名)。
3.  按 `Ctrl + X` (退出编辑器)。

---

## 4. 验证配置

配置好之后，我们怎么知道 Docker 有没有读到呢？

我们可以用以下命令测试一下（不会启动服务，只检查配置）：

```bash
docker compose config
```

**观察输出**:
如果你在输出中看到了你刚刚填写的密码（例如 `MSSQL_SA_PASSWORD: MySuperStrongPwd@2026!`），说明配置成功被读取了！

> **注意**: `docker compose config` 会把变量值打印出来，所以这个命令自己看看就好，不要截图发给别人。

---

## 5. 接下来做什么？

环境变量配置好后，你就可以继续执行部署脚本了：

```bash
./deploy/scripts/update_app.sh
```

脚本启动时，Docker 会自动把 `.env` 里的值注入到 `neat-api` 和 `neat-sqlserver` 容器中。
