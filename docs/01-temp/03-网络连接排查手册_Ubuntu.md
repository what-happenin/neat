# Ubuntu 服务器网络连接排查手册

> **背景**: Ubuntu 服务器 (`192.168.25.81`) 无法请求 Windows 开发机 (`192.168.25.80`) 的接口 `http://192.168.25.80:8887/api-open/organization.ashx`。
> **目标**: 排查网络连通性、端口开放情况及防火墙拦截。

请登录 **Ubuntu 服务器 (192.168.25.81)**，按顺序执行以下命令。

---

## 第一步：基础连通性检查 (Ping)

检查两台机器物理网络是否互通。

```bash
# 1. Ping 目标机器 (按 Ctrl+C 停止)
ping 192.168.25.80

# 预期结果：
# 64 bytes from 192.168.25.80: icmp_seq=1 ttl=128 time=0.xxx ms
# 如果显示 "Destination Host Unreachable" 或一直卡住，说明物理网络不通。
```

---

## 第二步：端口连通性检查 (Telnet/Netcat)

检查目标机器的 `8887` 端口是否对 Ubuntu 开放。

**方法 A: 使用 telnet (推荐)**
```bash
# 检查 8887 端口
telnet 192.168.25.80 8887

# 预期结果：
# Connected to 192.168.25.80.
# Escape character is '^]'.
# (看到 Connected 说明端口是通的，按 Ctrl+] 然后输入 quit 退出)

# 失败结果：
# Trying 192.168.25.80...
# (一直卡在这里或提示 Connection refused / timeout，说明端口被 Windows 防火墙拦截)
```

**方法 B: 使用 nc (如果没装 telnet)**
```bash
nc -zv 192.168.25.80 8887

# 预期结果：
# Connection to 192.168.25.80 8887 port [tcp/*] succeeded!
```

---

## 第三步：接口请求测试 (Curl)

模拟实际的 HTTP 请求，查看具体报错。

```bash
# -v 显示详细通信过程
curl -v http://192.168.25.80:8887/api-open/organization.ashx

# 常见错误分析：
# 1. "Failed to connect to ... Connection timed out": 防火墙拦截 (最常见)
# 2. "Connection refused": 目标机器上服务没启动，或者绑定的不是 0.0.0.0 (而是 localhost)
# 3. HTTP 404/500: 网络通了，是接口逻辑问题
```

---

## 第四步：检查自身环境 (Proxy/DNS)

有时候是因为 Ubuntu 配置了代理导致请求发不出去。

```bash
# 检查是否开启了代理环境变量
env | grep -i proxy

# 如果有输出 http_proxy 或 https_proxy，尝试临时取消代理再测：
# unset http_proxy
# unset https_proxy
# curl -v http://192.168.25.80:8887/...
```

---

## 解决方案：如果是端口不通 (常见)

如果 `ping` 通但 `telnet` 不通，99% 是 **Windows 开发机 (192.168.25.80)** 的防火墙拦截了入站连接。

**请在 Windows 机器上执行以下操作：**

1.  **临时测试**: 关闭 Windows 防火墙 (不推荐长期)。
2.  **推荐做法**: 添加入站规则。
    *   打开「高级安全 Windows Defender 防火墙」。
    *   点击「入站规则」 -> 「新建规则」。
    *   选择「端口」 -> 「TCP」 -> 特定本地端口输入 `8887`。
    *   选择「允许连接」 -> 下一步直到完成。

3.  **检查服务绑定**:
    *   确保你的 .NET 程序配置的是 `http://*:8887` 或 `http://0.0.0.0:8887`，而不是 `http://localhost:8887`。
    *   Windows 命令行检查: `netstat -ano | findstr 8887`
    *   如果是 `127.0.0.1:8887`，外网是访问不了的；必须是 `0.0.0.0:8887` (即 `0.0.0.0` 或 `*`)。
